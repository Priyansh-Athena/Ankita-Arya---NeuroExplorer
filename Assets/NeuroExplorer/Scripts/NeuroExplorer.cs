using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace NeuroExplorer
{
    public sealed partial class NeuroExplorer : MonoBehaviour
    {
        sealed class Region
        {
            public Renderer renderer;
            public Material material;
            public Vector3 center;
            public Transform anchor;
            public bool left, circuit, nigra, putamen;
            public string label;
        }
        readonly List<Region> regions = new List<Region>();
        readonly List<Material> materials = new List<Material>();
        readonly List<LineRenderer> paths = new List<LineRenderer>();
        readonly List<Transform> signals = new List<Transform>();
        readonly List<Vector3[]> curves = new List<Vector3[]>();
        readonly List<Label> circuitLabels = new List<Label>();
        readonly List<Region> labeledRegions = new List<Region>();
        readonly int[,] choices = new int[9,3];
        ModuleLesson Current => ModuleCatalog.All[module];
        string[] stages => Current.Stages;
        string[] descriptions => Current.Descriptions;
        Camera viewer;
        Transform model;
        SynapseView synapse;
        ConditionIllustrations illustrations;
        PanelSettings settings;
        VisualElement root, centerPanel, viewport, lesson, hotspot, orbitControls;
        Label stageTitle, stageSubtitle, timeLabel, selectionName, selectionDescription, hotspotText, modelCredit, panelTitle, stageEyebrow;
        Button playButton, compareButton, autoRotateButton;
        Slider timeline;
        readonly List<Button> viewButtons = new List<Button>();
        readonly List<Button> tabButtons = new List<Button>();
        readonly List<Button> navigation = new List<Button>();
        readonly List<Label> sceneLabels = new List<Label>();
        float yaw = -30, pitch = 12, distance = 5.8f, clock, phase;
        int view, tab, question, module, lastStage = -1;
        int exampleIndex, inheritanceDraws;
        bool inheritedExpansion;
        bool playing, reducedMotion, comparison, motionPlaying = true;
        bool orbitGesture, orbitWithLeft, dragMoved, autoRotate;
        Vector2 dragStart, previousPointer;
        Region selected;
        Vector3 circuitCenter;
        const float Duration = 36;
        static readonly Color Cortex = new Color(.69f, .48f, .43f);
        static readonly Color Amber = new Color(1f, .64f, .25f);
        static readonly Color Teal = new Color(.25f, .83f, .74f);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Launch()
        {
            if (FindAnyObjectByType<NeuroExplorer>() == null)
                new GameObject("NeuroExplorer application").AddComponent<NeuroExplorer>();
        }

        void Awake()
        {
            for (int m=0;m<9;m++) for(int q=0;q<3;q++) choices[m,q]=-1;
            var backdrop = new GameObject("Atlas backdrop").AddComponent<Camera>();
            backdropCamera=backdrop;
            backdrop.transform.SetParent(transform);
            backdrop.clearFlags = CameraClearFlags.SolidColor;
            backdrop.backgroundColor = new Color(.035f, .073f, .10f);
            backdrop.cullingMask = 0; backdrop.depth = 99;
            backdrop.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>().renderShadows = false;
            viewer = new GameObject("Atlas camera").AddComponent<Camera>();
            viewer.transform.SetParent(transform);
            viewer.clearFlags = CameraClearFlags.SolidColor;
            viewer.backgroundColor = new Color(.035f, .073f, .10f);
            viewer.depth = 100; viewer.cullingMask = 1 << 30;
            viewer.enabled = false;
            viewer.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>().renderShadows = false;
            viewer.nearClipPlane = .05f; viewer.farClipPlane = 30; viewer.fieldOfView = 36;
            var prefab = Resources.Load<GameObject>("Anatomy/HraBrain");
            if (prefab == null) { Debug.LogError("Missing HRA brain FBX. Wait for asset import to finish."); enabled = false; return; }
            model = Instantiate(prefab, transform).transform;
            model.name = "HRA - Allen anatomical brain";
            foreach (var renderer in model.GetComponentsInChildren<MeshRenderer>())
            {
                string id = renderer.name;
                var item = new Region {
                    renderer = renderer, left = id.EndsWith("_L"),
                    nigra = id.Contains("substantia_nigra"), putamen = id.Contains("putamen"),
                    label = AtlasNames.Display(id), anchor = renderer.transform.Cast<Transform>().FirstOrDefault(t=>t.name.StartsWith("Anchor_"))
                };
                item.circuit = item.nigra || item.putamen || id.Contains("caudate");
                item.center = model.InverseTransformPoint(renderer.bounds.center);
                item.material = Surface(item.nigra ? Amber : item.circuit ? Teal : Cortex);
                renderer.sharedMaterial = item.material;
                renderer.gameObject.layer = 30;
                var collider = renderer.gameObject.AddComponent<MeshCollider>();
                collider.sharedMesh = renderer.GetComponent<MeshFilter>().sharedMesh;
                regions.Add(item);
            }
            var circuitBounds = regions.First(r => r.circuit).renderer.bounds;
            foreach (var r in regions.Where(r => r.circuit)) circuitBounds.Encapsulate(r.renderer.bounds);
            circuitCenter = model.InverseTransformPoint(circuitBounds.center);
            BuildPathways(); synapse = new SynapseView(transform, Surface);
            illustrations = new ConditionIllustrations(transform, Surface);
            BuildInterface(); OpenModule(0); SetDayTheme(PlayerPrefs.GetInt("NeuroExplorer.DayMode",0)==1,false);
        }

        Material Surface(Color color)
        {
            var shader = Resources.Load<Shader>("Anatomy/AtlasSurface");
            var material = new Material(shader); material.SetColor("_Color", color);
            materials.Add(material); return material;
        }

        void BuildPathways()
        {
            foreach (bool left in new[] { true, false })
            {
                var origin = regions.First(r => r.nigra && r.left == left).center;
                foreach (var target in regions.Where(r => (r.putamen && !r.renderer.name.Contains("posteroventral") || r.renderer.name.Contains("head_of_caudate")) && r.left == left))
                {
                    Vector3 end = target.center;
                    Vector3 control = Vector3.Lerp(origin, end, .5f) + new Vector3(left ? -.2f : .2f, 0, -.15f);
                    var points = new Vector3[49];
                    for (int i = 0; i < points.Length; i++)
                    {
                        float t = i / 48f;
                        points[i] = (1-t)*(1-t)*origin + 2*(1-t)*t*control + t*t*end;
                    }
                    curves.Add(points);
                    var obj = new GameObject("Illustrative nigrostriatal connection");
                    obj.layer = 30; obj.transform.SetParent(model, false);
                    var line = obj.AddComponent<LineRenderer>(); line.useWorldSpace = false;
                    line.positionCount = points.Length; line.SetPositions(points); line.widthMultiplier = .018f;
                    line.generateLightingData = true;
                    line.sharedMaterial = Surface(new Color(.35f, .75f, .66f)); paths.Add(line);
                    for (int i = 0; i < 12; i++)
                    {
                        var marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        marker.name = "Illustrative signal"; marker.layer = 30;
                        marker.transform.SetParent(model, false); marker.transform.localScale = Vector3.one * .027f;
                        marker.GetComponent<Renderer>().sharedMaterial = Surface(new Color(.58f, 1f, .85f));
                        Destroy(marker.GetComponent<Collider>()); signals.Add(marker.transform);
                    }
                }
            }
        }

        void Update()
        {
            if (root == null || viewport.resolvedStyle.width < 1 || viewport.resolvedStyle.height < 1) return;
            Rect bounds = viewport.worldBound;
            float panelWidth = root.resolvedStyle.width, panelHeight = root.resolvedStyle.height;
            if (!(panelWidth > 1 && panelHeight > 1 && bounds.width > 1 && bounds.height > 1)) return;
            viewer.rect = new Rect(bounds.x / panelWidth, (panelHeight - bounds.yMax) / panelHeight, bounds.width / panelWidth, bounds.height / panelHeight);
            viewer.enabled = true;
            if (autoRotate && !reducedMotion) yaw += Time.deltaTime * 18;
            bool atlasVisible = Current.Psychiatric ? view == 0 : view < 3;
            model.rotation = Quaternion.Euler(pitch, yaw, 0); model.gameObject.SetActive(atlasVisible);
            bool closeAnatomy = view == 2 && !Current.Psychiatric;
            Vector3 focus = closeAnatomy ? model.TransformPoint(circuitCenter) : new Vector3(0, .08f, 0);
            viewer.transform.position = focus + Vector3.back * distance * (closeAnatomy ? .55f : 1);
            viewer.transform.LookAt(focus);
            synapse.root.gameObject.SetActive(module == 0 && view == 3);
            synapse.root.rotation = Quaternion.Euler(pitch * .3f, yaw * .2f, 0);
            if (playing && !reducedMotion)
            {
                clock = Mathf.Min(Duration, clock + Time.deltaTime); timeline.SetValueWithoutNotify(clock);
                if (clock >= Duration) { playing = false; playButton.text = "Replay lesson"; }
                ApplySequence();
            }
            if (!reducedMotion && motionPlaying) phase += Time.deltaTime * .32f;
            synapse.Animate(phase, comparison);
            illustrations.Update(module, !atlasVisible && module > 0, phase, comparison, exampleIndex, Quaternion.Euler(pitch*.3f,yaw*.2f,0));
            bool pathway = view == 2 && module == 0;
            for (int i = 0; i < paths.Count; i++) paths[i].gameObject.SetActive(pathway);
            for (int i = 0; i < signals.Count; i++)
            {
                signals[i].gameObject.SetActive(pathway && (!comparison || i % 3 == 0));
                var points = curves[i / 12];
                float t = Mathf.Repeat(phase + (i % 12) / 12f, 1) * (points.Length - 1);
                int j = Mathf.Min((int)t, points.Length - 2);
                signals[i].localPosition = Vector3.Lerp(points[j], points[j+1], t-j);
            }
            Physics.SyncTransforms();
            HandleInput();
            callouts.Layout(viewer);
            timeLabel.text = Mathf.FloorToInt(clock).ToString("00") + " / 36 s";
        }

        void HandleInput()
        {
            var mouse = Mouse.current;
            if (mouse != null)
            {
                Vector2 position = mouse.position.ReadValue(); Rect pixels = viewer.pixelRect;
                Vector2 panelPointer = new Vector2(position.x / Screen.width * root.resolvedStyle.width,
                    (1 - position.y / Screen.height) * root.resolvedStyle.height);
                bool overControls = canvasToolbar.worldBound.Contains(panelPointer) || callouts.ContainsControl(panelPointer);
                if (!orbitGesture && !overControls && pixels.Contains(position) && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame))
                {
                    orbitGesture = true;
                    orbitWithLeft = mouse.leftButton.wasPressedThisFrame;
                    dragStart = previousPointer = position;
                    dragMoved = false;
                    SetAutoRotate(false);
                }
                if (orbitGesture)
                {
                    bool held = orbitWithLeft ? mouse.leftButton.isPressed : mouse.rightButton.isPressed;
                    if ((position - dragStart).sqrMagnitude > 16) dragMoved = true;
                    if (held && dragMoved)
                    {
                        Vector2 delta = position - previousPointer;
                        yaw += delta.x * .25f;
                        pitch = Mathf.Clamp(pitch - delta.y * .25f, -75, 75);
                    }
                    previousPointer = position;
                    if (!held)
                    {
                        // A click selects on release; dragging never changes the selected structure.
                        if (orbitWithLeft && !dragMoved && model.gameObject.activeSelf && pixels.Contains(position) &&
                            Physics.Raycast(viewer.ScreenPointToRay(position), out var hit, 30, 1 << 30))
                            Select(regions.FirstOrDefault(r => r.renderer.transform == hit.transform));
                        orbitGesture = false;
                    }
                }
                if (pixels.Contains(position)) distance = Mathf.Clamp(distance - mouse.scroll.ReadValue().y * .003f, 3.8f, 10);
            }
            var keyboard = Keyboard.current; if (keyboard == null) return;
            if (keyboard.leftArrowKey.isPressed) yaw -= Time.deltaTime * 50;
            if (keyboard.rightArrowKey.isPressed) yaw += Time.deltaTime * 50;
            if (keyboard.upArrowKey.isPressed) pitch = Mathf.Clamp(pitch - Time.deltaTime * 50, -75, 75);
            if (keyboard.downArrowKey.isPressed) pitch = Mathf.Clamp(pitch + Time.deltaTime * 50, -75, 75);
        }

        void SetAutoRotate(bool value)
        {
            autoRotate = value;
            autoRotateButton.text = value ? "Stop rotation" : "Auto rotate";
            autoRotateButton.EnableInClassList("active", value);
        }

        void OnApplicationFocus(bool focused)
        { if (!focused) orbitGesture = false; }

        void ApplySequence()
        {
            int stage = Mathf.Min(3, (int)(clock / 9)); comparison = stage == 3;
            if (stage == lastStage) return;
            lastStage = stage; exampleIndex = stage; SetView(stage);
            stageSubtitle.text = descriptions[stage]; ShowLesson();
        }

        void SetView(int value)
        {
            view = value;
            foreach (var item in regions)
            {
                bool visible = value == 0 || !Current.Psychiatric && (value == 1 && !item.left || value == 2 && IsFocus(item));
                item.renderer.enabled = visible; item.renderer.GetComponent<Collider>().enabled = visible;
            }
            for (int i = 0; i < viewButtons.Count; i++) viewButtons[i].EnableInClassList("active", i == value);
            bool atlasVisible = Current.Psychiatric ? value == 0 : value < 3;
            model.gameObject.SetActive(atlasVisible);
            synapse.root.gameObject.SetActive(module==0&&value==3);
            illustrations.Update(module,!atlasVisible&&module>0,phase,comparison,exampleIndex,Quaternion.Euler(pitch*.3f,yaw*.2f,0));
            if (!atlasVisible)
            {
                selectionName.text = Current.Heading;
                selectionDescription.text = Current.Psychiatric ? "FICTIONAL EXAMPLE / Objects organize an explanation; they do not reproduce symptoms." : "EDUCATIONAL DIAGRAM / Sizes, geometry, and timing are simplified.";
                modelCredit.text = "Original explanatory 3D illustration\nNo diagnostic scale, measured disease rate, or treatment-response prediction.";
            }
            else
            {
                Select(selected==null || !selected.renderer.enabled ? DefaultVisibleRegion() : selected);
                modelCredit.text = "HRA / Allen Human Reference Atlas · CC BY 4.0\nAtlas anatomy; pathways and signaling are educational overlays.";
            }
            compareButton.text = Current.Compare[comparison ? 1 : 0];
            compareButton.EnableInClassList("active", comparison);
            stageSubtitle.text = value == 0 ? (Current.Psychiatric ? "Reference anatomy for orientation. No symptom-to-region mapping or diagnostic highlight is implied." : "A segmented human brain atlas. Rotate to explore; select a structure to inspect it.") : atlasVisible && value == 1 ? "Left-sided structures hidden to reveal the internal anatomy of the right hemisphere." : descriptions[Mathf.Clamp(value,0,3)];
            viewBadge.text = atlasVisible ? (value==1?"RIGHT HEMISPHERE":"REFERENCE ATLAS · BOTH SIDES") : "ILLUSTRATIVE MODEL";
            UpdateLegend(atlasVisible);
            RefreshCallouts();
        }

        void Select(Region region)
        {
            if (region == null) return;
            if (selected != null) selected.material.SetFloat("_Glow", 0);
            selected = region; selected.material.SetFloat("_Glow", .8f);
            selectionName.text = Pretty(region.label);
            selectionDescription.text = Current.Psychiatric ? "REFERENCE ANATOMY / This structure is not a diagnostic marker for this condition." : module == 0 && region.nigra ? "MIDBRAIN / Contains dopamine-producing neurons involved in regulating movement." : IsFocus(region) ? Current.Views[2] + " / An anatomical landmark in a wider system." : "REFERENCE ANATOMY / Select the focused view to explore this lesson's landmarks.";
            hotspotText.text = Pretty(region.label);
            RefreshCallouts();
        }

        bool IsFocus(Region region)
        {
            string id = region.renderer.name;
            switch(module)
            {
                case 0: return region.circuit;
                case 1: return id.Contains("parahippocampal") || id.Contains("entorhinal");
                case 2: return id.Contains("precentral_gyrus");
                case 3: return region.putamen || id.Contains("caudate");
                default: return false;
            }
        }

        void OpenModule(int index)
        {
            if (selected != null) selected.material.SetFloat("_Glow",0);
            module = index; view = 0; tab = 0; question = 0; exampleIndex = 0;
            clock = 0; lastStage = -1; phase = 0; comparison = false; playing = false; motionPlaying = true;
            orbitGesture = false; SetAutoRotate(false);
            yaw = -30; pitch = 12; distance = 5.8f;
            playButton.text = "Play guided lesson"; timeline.SetValueWithoutNotify(0);
            stageTitle.text = Current.Title; panelTitle.text = Current.Heading;
            stageEyebrow.text = (module+1).ToString("00") + (Current.Psychiatric ? " / UNDERSTANDING & SUPPORT" : " / ANATOMY & MECHANISM");
            tabButtons[1].text = Current.Psychiatric ? "Understanding" : "Biology";
            for(int i=0;i<navigation.Count;i++)navigation[i].EnableInClassList("active",i==module);
            for(int i=0;i<viewButtons.Count;i++)viewButtons[i].text = Current.Views[i];
            foreach(var item in regions)
            {
                Color color=RegionColor(item);
                item.material.SetColor("_Color",color);
            }
            selected=DefaultVisibleRegion();
            hotspot.style.display=DisplayStyle.None;
            var focusRegions=regions.Where(IsFocus).ToList();
            if(focusRegions.Count>0)
            {
                var bounds=new Bounds(focusRegions[0].center,Vector3.zero);
                foreach(var r in focusRegions)bounds.Encapsulate(r.center);
                circuitCenter=bounds.center;
            }
            if(selected==null)
            {
                selectionName.text="Reference anatomy";
                selectionDescription.text="No diagnostic brain-region highlight is used for this mental-health lesson.";
            }
            SetView(0); ShowLesson();
        }

        static string Pretty(string text)
        { return text; }

        T Add<T>(VisualElement parent, string className) where T : VisualElement, new()
        {
            var element = new T();
            foreach (string name in className.Split(' ')) if (name.Length > 0) element.AddToClassList(name);
            parent.Add(element); return element;
        }
        Label Text(VisualElement parent, string text, string className)
        { var label = Add<Label>(parent, className); label.text = text; return label; }
        Button Button(VisualElement parent, string text, string className, System.Action action)
        { var button = Add<Button>(parent, className); button.text = text; button.clicked += action; return button; }

        void BuildInterface()
        {
            settings = ScriptableObject.CreateInstance<PanelSettings>();
            settings.themeStyleSheet = Resources.Load<ThemeStyleSheet>("ExplorerTheme");
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize; settings.referenceResolution = new Vector2Int(1600, 900);
            settings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight; settings.match = .5f;
            var document = gameObject.AddComponent<UIDocument>(); document.panelSettings = settings;
            root = document.rootVisualElement; root.AddToClassList("app");
            root.style.position = Position.Absolute;
            root.style.left = 0; root.style.right = 0; root.style.top = 0; root.style.bottom = 0;
            root.style.unityFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            root.styleSheets.Add(Resources.Load<StyleSheet>("Explorer"));
            var header = Add<VisualElement>(root, "header");
            Text(header,"ne","brand-mark");
            Text(header, "NEURO", "brand"); Text(header, "EXPLORER", "brand brand-accent");
            Add<VisualElement>(header, "divider"); Text(header, "Discover the science behind everyday life", "muted");
            Add<VisualElement>(header, "spacer"); Text(header, "EDUCATIONAL PROTOTYPE", "badge");
            var themes=Add<VisualElement>(header,"theme-switch");
            dayButton=Button(themes,"Day","theme-button",()=>SetDayTheme(true,true));
            nightButton=Button(themes,"Night","theme-button",()=>SetDayTheme(false,true));
            var main = Add<VisualElement>(root, "main"); var sidebar = Add<VisualElement>(main, "sidebar");
            Text(sidebar, "NEURODEGENERATION", "eyebrow");
            for (int i = 0; i < LessonContent.Modules.Length; i++)
            {
                int index = i;
                if (i == 4) Text(sidebar, "MENTAL HEALTH", "eyebrow section-gap");
                var nav = Button(sidebar, (i+1).ToString("00")+"   "+LessonContent.Modules[i], "nav", () => OpenModule(index));
                if(i==0)nav.AddToClassList("active"); navigation.Add(nav);
            }
            Add<VisualElement>(sidebar, "spacer"); Text(sidebar, "09 INTERACTIVE LESSONS\n\nExplore at your own pace.", "muted");
            centerPanel = Add<VisualElement>(main, "stage"); centerPanel.pickingMode = PickingMode.Ignore;
            stageEyebrow = Text(centerPanel, "01   /   ANATOMY & MOVEMENT", "eyebrow");
            stageTitle = Text(centerPanel, "Parkinson's disease", "stage-title");
            stageSubtitle = Text(centerPanel, "Explore the anatomy of movement.", "stage-subtitle");
            var viewbar = Add<VisualElement>(centerPanel, "viewbar"); string[] labels = { "Whole brain", "Hemisphere", "Pathway", "Synapse" };
            for (int i = 0; i < labels.Length; i++) { int index = i; viewButtons.Add(Button(viewbar, labels[i], "chip", () => {
                playing = false; motionPlaying = true; playButton.text = "Play guided lesson";
                comparison=index==3;exampleIndex=index;lastStage=index;clock=index*9;timeline.SetValueWithoutNotify(clock);
                SetView(index);ShowLesson();
            })); }
            viewport = Add<VisualElement>(centerPanel, "stage-space"); viewport.pickingMode = PickingMode.Ignore;
            canvasToolbar=Add<VisualElement>(viewport,"canvas-toolbar");
            viewBadge=Text(canvasToolbar,"REFERENCE ATLAS","view-badge");
            Add<VisualElement>(canvasToolbar,"spacer");
            labelsButton=Button(canvasToolbar,"Labels on","chip",()=>{
                SetLabelsVisible(!showLabels);
            });
            orbitControls = Add<VisualElement>(canvasToolbar, "orbit-controls");
            Button(orbitControls, "Left", "chip", () => { SetAutoRotate(false); yaw -= 20; });
            Button(orbitControls, "Right", "chip", () => { SetAutoRotate(false); yaw += 20; });
            Button(orbitControls, "Up", "chip", () => { SetAutoRotate(false); pitch = Mathf.Clamp(pitch - 15, -75, 75); });
            Button(orbitControls, "Down", "chip", () => { SetAutoRotate(false); pitch = Mathf.Clamp(pitch + 15, -75, 75); });
            autoRotateButton = Button(orbitControls, "Auto rotate", "chip", () => SetAutoRotate(!autoRotate));
            modelCredit = Text(centerPanel, "HRA / Allen Human Reference Atlas · CC BY 4.0\nAtlas anatomy; pathways and signaling are educational overlays.", "model-credit");
            var selection = Add<VisualElement>(centerPanel, "selection");selectionCard=selection;
            Text(selection,"SELECTED STRUCTURE / MODEL CONTEXT","selection-kicker");
            selectionName = Text(selection, "Select a brain structure", "selection-name"); selectionDescription = Text(selection, "", "selection-desc");
            var transport = Add<VisualElement>(centerPanel, "transport");
            playButton = Button(transport, "Play guided lesson", "play", () => {
                if (clock >= Duration) { clock = 0; lastStage = -1; }
                playing = !playing; motionPlaying = playing; playButton.text = playing ? "Pause lesson" : "Resume lesson"; ApplySequence();
            });
            timeLabel = Text(transport, "00 / 36 s", "time"); timeline = Add<Slider>(transport, "timeline"); timeline.lowValue = 0; timeline.highValue = Duration;
            timeline.RegisterValueChangedCallback(e => { clock = e.newValue; ApplySequence(); });
            var footer = Add<VisualElement>(centerPanel, "footer-controls");
            Text(footer, "DRAG: ROTATE · CLICK: SELECT · SCROLL: ZOOM", "model-credit"); Add<VisualElement>(footer, "spacer");
            Button(footer, "Reset", "chip", () => { SetAutoRotate(false); yaw = -30; pitch = 12; distance = 5.8f; });
            compareButton = Button(footer, "Signals: reference", "chip", () => {
                comparison = !comparison; playing = false; playButton.text = "Resume lesson";
                SetView(module == 0 ? (view == 3 ? 3 : 2) : 3);
            });
            var toggle = Add<Toggle>(footer, "toggle"); toggle.text = "Reduced motion"; toggle.RegisterValueChangedCallback(e => reducedMotion = e.newValue);
            hotspot = Add<VisualElement>(viewport, "hotspot"); hotspot.pickingMode = PickingMode.Ignore;
            hotspotText = Text(hotspot, "", ""); hotspotText.pickingMode = PickingMode.Ignore;
            hotspot.style.display=DisplayStyle.None;
            callouts=new AtlasCallouts();viewport.Add(callouts);canvasToolbar.BringToFront();
            legend=Add<VisualElement>(viewport,"canvas-legend");legend.pickingMode=PickingMode.Ignore;
            var panel = Add<VisualElement>(main, "panel");
            Text(panel, "THE LESSON", "eyebrow"); panelTitle = Text(panel, "Inside the movement circuit", "panel-title"); Text(panel, "Explore the explanation. Connect it to daily life.", "muted");
            var tabs = Add<VisualElement>(panel, "tabs"); string[] titles = { "Guided", "Biology", "Daily life", "Care", "Quiz", "Sources" };
            for (int i = 0; i < titles.Length; i++) { int index = i; tabButtons.Add(Button(tabs, titles[i], "tab", () => { tab = index; ShowLesson(); })); }
            lesson = Add<ScrollView>(panel, "lesson");
            Text(panel, "General education · Clinical review pending\nNot for diagnosis or treatment decisions.", "bottom-note"); ShowLesson();
        }

        void ShowLesson()
        {
            if (lesson == null) return; lesson.Clear();
            for (int i = 0; i < tabButtons.Count; i++) tabButtons[i].EnableInClassList("active", i == tab);
            if (tab == 0)
            {
                Text(lesson, stages[Mathf.Max(0, lastStage)], "lesson-title"); Text(lesson, descriptions[Mathf.Max(0, lastStage)], "copy");
                for (int i = 0; i < stages.Length; i++)
                {
                    int index = i; var step = Add<VisualElement>(lesson, "step"); step.EnableInClassList("active",i==Mathf.Max(0,lastStage)); Text(step, "0" + (i + 1), "step-number");
                    Button(step, stages[i], "step-copy", () => { clock = index * 9; timeline.SetValueWithoutNotify(clock); ApplySequence(); });
                }
                if(Current.Examples!=null)
                {
                    Callout(Current.Examples[exampleIndex].ToUpperInvariant(),Current.ExampleNotes[exampleIndex]);
                    Text(lesson,"CHOOSE AN EXAMPLE","eyebrow");
                    for(int i=0;i<Current.Examples.Length;i++)
                    {
                        int index=i;
                        Button(lesson,Current.Examples[i],"link",()=>{
                            playing=false; motionPlaying=true; playButton.text="Resume lesson";
                            exampleIndex=index; lastStage=index; clock=index*9; timeline.SetValueWithoutNotify(clock);
                            comparison=index==3; SetView(index==3?3:2); ShowLesson();
                        });
                    }
                }
                if(module==3)
                {
                    Button(lesson,"Draw one inheritance example (50% chance)","link",()=>{
                        inheritedExpansion=Random.value<.5f; inheritanceDraws++; comparison=inheritedExpansion;
                        playing=false; playButton.text="Resume lesson"; SetView(3); ShowLesson();
                    });
                    if(inheritanceDraws>0)Callout("INDEPENDENT CHANCE / EXAMPLE " + inheritanceDraws,
                        inheritedExpansion?"This illustrative child inherited the expanded copy. The next draw still has a 50% chance.":"This illustrative child did not inherit the expanded copy. The next draw still has a 50% chance.");
                }
                Callout("WHAT TO LOOK FOR",Current.Focus);
                Callout("MODEL LIMITS",Current.Caveat);
            }
            else if (tab < 4)
            {
                Text(lesson, tab == 1 ? Current.Heading : tab == 2 ? "Everyday life" : "Care & support", "lesson-title");
                Text(lesson, tab==1?Current.Biology:tab==2?Current.DailyLife:Current.Care, "copy");
                if (tab == 1)
                {
                    Button(lesson,Current.Psychiatric?"Explore the conceptual scene":"Locate the lesson's anatomical landmarks","link",()=>SetView(2));
                    Button(lesson,Current.Views[3],"link",()=>SetView(3));
                    Callout("MODEL LIMITS",Current.Caveat);
                }
            }
            else if (tab == 4) DrawQuiz();
            else
            {
                Text(lesson, "Sources & model credits", "lesson-title");
                Text(lesson, "Anatomy: HuBMAP Human Reference Atlas, brain-female v1.3. Based on Allen Human Reference Atlas – 3D, 2020, and Visible Human data. Atlas structures are mirrored and fitted to the reference body.\n\nModified here: mesh reduction, recentering, FBX conversion, and recoloring. No claim of patient-specific anatomy.", "copy");
                Button(lesson, "NIH 3D · Model & attribution", "link", () => Application.OpenURL("https://3d.nih.gov/entries/3DPX-020959"));
                Button(lesson, "CC BY 4.0 · Asset license", "link", () => Application.OpenURL("https://creativecommons.org/licenses/by/4.0/"));
                Button(lesson,Current.SourceName,"link",()=>Application.OpenURL(Current.SourceUrl));
                Text(lesson,"Content checked against linked public sources: 28 October 2026. Clinical and lived-experience review are still pending.","copy");
                Callout("SIMPLIFICATIONS",Current.Caveat);
            }
        }
        void Callout(string title, string copy)
        { var card = Add<VisualElement>(lesson, "callout"); Text(card, title, "callout-title"); Text(card, copy, "callout-copy"); }
        void DrawQuiz()
        {
            var item=Current.Quiz[question];
            Text(lesson, "Check your understanding", "lesson-title"); Text(lesson, "QUESTION " + (question + 1) + " / 3", "eyebrow"); Text(lesson,item.Prompt, "copy");
            for (int i = 0; i < 3; i++)
            {
                int index = i; var answer = Button(lesson,item.Options[i], "answer", () => { choices[module,question] = index; ShowLesson(); });
                if (choices[module,question] == i) answer.AddToClassList(i == item.Correct ? "correct" : "wrong");
            }
            if (choices[module,question] < 0) return;
            Callout(choices[module,question] == item.Correct ? "CORRECT" : "TRY AGAIN",item.Explanation);
            Button(lesson, question < 2 ? "Next question →" : "Review questions", "link", () => { question = (question + 1) % 3; ShowLesson(); });
        }
        void OnDestroy()
        { if (synapse != null) synapse.Dispose(); if(illustrations!=null)illustrations.Dispose(); foreach (var material in materials) Destroy(material); if (settings != null) Destroy(settings); }
    }
}

