namespace NeuroExplorer
{
    public sealed class ReviewQuestion
    {
        public string Prompt, Explanation;
        public string[] Options;
        public int Correct;
        public ReviewQuestion(string prompt, string[] options, int correct, string explanation)
        { Prompt = prompt; Options = options; Correct = correct; Explanation = explanation; }
    }

    public sealed class ModuleLesson
    {
        public string Title, Heading, Focus, Caveat, Biology, DailyLife, Care, SourceName, SourceUrl;
        public string[] Stages, Descriptions, Views, Compare, Examples, ExampleNotes;
        public ReviewQuestion[] Quiz;
        public bool Psychiatric;
    }

    public static class ModuleCatalog
    {
        static ReviewQuestion Q(string question, string correct, string other, string last, string why)
        { return new ReviewQuestion(question, new[] { correct, other, last }, 0, why); }
        public static readonly ModuleLesson[] All = Create();
        static ModuleLesson[] Create()
        {
            var lessons = new[] {
                new ModuleLesson {
                    Title = "Parkinson's disease", Heading = "Inside the movement circuit",
                    Focus = "Amber: substantia nigra. Teal: putamen and caudate. Isolate these structures and follow the illustrative dopamine connections.",
                    Caveat = "Atlas anatomy is real reference geometry. Pathway curves, particles, and the synapse are illustrations, not measured tracts or dopamine concentrations.",
                    Stages = new[] { "Locate the movement circuit", "Reveal deeper structures", "Follow dopamine connections", "Explore a synapse" },
                    Descriptions = new[] { "Rotate the segmented atlas and select a structure.", "Hide left-sided structures to reveal the right interior.", "Dopamine from the substantia nigra helps regulate movement circuits involving the striatum.", "Explore release and receptor interaction in an enlarged teaching illustration. Compare the marker patterns." },
                    Biology = LessonContent.Copy[1], DailyLife = LessonContent.Copy[2], Care = LessonContent.Copy[3],
                    SourceName = "NINDS · Parkinson's disease", SourceUrl = "https://www.ninds.nih.gov/health-information/disorders/parkinsons-disease",
                    Views = new[] { "Whole brain", "Hemisphere", "Pathway", "Synapse" }, Compare = new[] { "Signals: reference", "Signals: reduced" },
                    Quiz = new[] {
                        Q("Which messenger is central to this pathway?", "Dopamine", "Insulin", "Hemoglobin", LessonContent.Feedback[0]),
                        Q("Which statement is accurate?", "Symptoms vary and can affect sleep and mood", "Everyone has a tremor", "Only movement is affected", LessonContent.Feedback[1]),
                        Q("What can care help with?", "Symptoms and daily functioning", "A guaranteed cure", "Replacing all specialist assessment", LessonContent.Feedback[2]) }
                },
                new ModuleLesson {
                    Title = "Alzheimer's disease", Heading = "Memory, neurons & proteins",
                    Focus = "Explore medial temporal landmarks, then inspect extracellular amyloid and an intracellular tau illustration. These features are not the whole disease process.",
                    Caveat = "The atlas has parahippocampal surfaces but no separately named hippocampus mesh. It is not an Alzheimer's patient scan. Protein shapes and sizes are schematic; no atrophy rate is simulated.",
                    Stages = new[] { "Explore memory-related anatomy", "Reveal medial temporal landmarks", "Isolate the available landmarks", "Inspect plaques and tangles" },
                    Descriptions = new[] { "Memory involves distributed systems, including the hippocampus and nearby medial temporal structures.", "A hemisphere view helps locate the available parahippocampal atlas surfaces.", "These surfaces are landmarks near memory systems; they do not represent the entire hippocampus.", "Amber clusters illustrate extracellular amyloid; purple threads illustrate intracellular tau. Teal cargo markers compare reference and disrupted transport, with arbitrary timing." },
                    Biology = "Alzheimer's involves disrupted communication, neuronal injury, and several interacting processes. Amyloid-beta can form plaques outside neurons; abnormal tau can form tangles inside them. Inflammation and other changes also matter.\n\nThe reference atlas is unchanged. The protein close-up is an original schematic, not a scan or a model that predicts memory performance.",
                    DailyLife = "Forming new memories, finding words, navigating, and managing familiar tasks can become harder. The pattern changes over time and differs between people.\n\nA shared calendar, familiar routines, clear cues, and patient communication may help. Ask what support is welcome and protect the person's autonomy.",
                    Care = "Assessment helps identify the cause of cognitive changes and plan care. Management may include medicines, practical adaptations, and support for the person and those who care for them. Some treatments are available only for selected people and need specialist assessment.\n\nThis lesson does not recommend a medicine or predict treatment benefit.",
                    SourceName = "NIH · Alzheimer's disease", SourceUrl = "https://health.nih.gov/health-topics-a-z/alzheimers-disease",
                    Views = new[] { "Whole brain", "Hemisphere", "Memory landmarks", "Protein close-up" }, Compare = new[] { "Protein features: off", "Protein features: on" },
                    Quiz = new[] {
                        Q("Where do amyloid plaques form?", "Outside neurons", "Only inside the nucleus", "Inside muscle fibers", "Amyloid plaques are extracellular; tau tangles are intracellular. Both drawings here are schematic."),
                        Q("Does this atlas show a patient's Alzheimer's scan?", "No, it is reference anatomy", "Yes, it diagnoses a stage", "Yes, it predicts memory loss", "Reference geometry locates anatomy; it cannot diagnose or measure an individual's disease."),
                        Q("Which support can help daily life?", "Clear cues and familiar routines", "Testing memory repeatedly to prove errors", "Removing every independent activity", "Support should be adapted to the person's needs and preferences.") }
                },
                new ModuleLesson {
                    Title = "Amyotrophic lateral sclerosis", Heading = "From motor neuron to muscle",
                    Focus = "Locate the precentral gyrus, then trace a simplified upper motor neuron → lower motor neuron → muscle chain. Compare connected and reduced motor-unit input.",
                    Caveat = "Only the brain surfaces are atlas meshes. The cord relay, neurons, muscle fibers, signal timing, and contraction amplitudes are original diagrams, not a calibrated physiological model.",
                    Stages = new[] { "Locate voluntary movement cortex", "Reveal the motor region", "Isolate a cortical landmark", "Trace motor-unit input" },
                    Descriptions = new[] { "Motor neurons link movement control in the brain to the muscles.", "The precentral gyrus is a landmark for primary motor cortex.", "ALS affects upper and lower motor neurons; the cortical highlight shows only one part of this system.", "Follow the two-neuron chain and muscle fibers. Compare fewer functioning inputs without treating the animation as a disease stage." },
                    Biology = "ALS damages motor neurons in the brain and spinal cord. Upper motor neurons communicate with lower motor neurons, whose axons activate muscle fibers. Loss of these connections causes weakness and muscle wasting.\n\nThe illustration deliberately separates the two neuron levels and their connections. It omits many real circuits and cellular mechanisms.",
                    DailyLife = "Weakness can affect walking, hand use, speech, swallowing, and breathing. Some people also develop changes in thinking or behavior. Needs and progression vary.\n\nCommunication devices, mobility aids, and changes to everyday tasks can support participation and independence.",
                    Care = "Multidisciplinary care can address communication, movement, nutrition, and breathing, alongside medicines and other options chosen with specialists.\n\nThe comparison reduces illustrated motor-unit input; it does not estimate strength, breathing ability, survival, or treatment response.",
                    SourceName = "NINDS · ALS research overview", SourceUrl = "https://www.ninds.nih.gov/current-research/focus-disorders/focus-amyotrophic-lateral-sclerosis",
                    Views = new[] { "Whole brain", "Hemisphere", "Motor cortex", "Motor unit" }, Compare = new[] { "Motor input: reference", "Motor input: reduced" },
                    Quiz = new[] {
                        Q("Which cells are central to ALS?", "Motor neurons", "Only red blood cells", "Only skin cells", "ALS affects upper and lower motor neurons, disrupting muscle activation."),
                        Q("What does this animation predict?", "No individual clinical outcome", "An exact strength score", "A treatment dose", "The simplified model demonstrates a connection, not a validated clinical measurement."),
                        Q("Which support may be useful?", "Communication and mobility aids", "Assuming everyone's needs match", "Avoiding respiratory assessment", "Care should adapt as communication, movement, swallowing, or breathing needs change.") }
                },
                new ModuleLesson {
                    Title = "Huntington's disease", Heading = "Genes, striatum & movement",
                    Focus = "Explore the caudate and putamen, then compare a reference and expanded repeat illustration. Use the inheritance example to understand independent chances.",
                    Caveat = "The DNA is a symbolic repeat illustration, not a molecular reconstruction or repeat-count test. The atlas is not a patient scan; chance examples cannot predict an individual's outcome.",
                    Stages = new[] { "Explore movement-related anatomy", "Reveal deeper structures", "Locate caudate and putamen", "Explore the inherited change" },
                    Descriptions = new[] { "Huntington's can affect movement, thinking, and emotions.", "The striatum includes the caudate and putamen within wider circuits.", "These are relevant anatomical structures, not the only brain areas affected.", "Huntington's involves an expanded CAG repeat in HTT. The repeated shapes are symbolic, with no diagnostic count." },
                    Biology = "An expanded CAG repeat in the HTT gene leads to an altered huntingtin protein. Neuronal dysfunction and loss affect multiple systems, including the striatum.\n\nWhen a parent has one disease-causing expanded copy, each biological child has a 50% chance of inheriting that copy. Each inheritance event is independent. Genetic counseling is important when considering testing.",
                    DailyLife = "Involuntary movements, coordination difficulties, slower thinking, and changes in mood or behavior can affect routines and relationships. A person's experience is broader than visible movements.\n\nClear steps, extra time, accessible environments, and respectful communication can help.",
                    Care = "Specialist care may include medicines for symptoms, rehabilitation, mental health care, and support with speech, swallowing, nutrition, and daily activities. Genetic counseling helps people understand testing choices.\n\nThe inheritance exercise illustrates chance under one stated parental genotype; it is not a risk assessment for a family.",
                    SourceName = "NIH GARD · Huntington disease", SourceUrl = "https://rarediseases.info.nih.gov/diseases/6677/huntington-disease",
                    Views = new[] { "Whole brain", "Hemisphere", "Striatum", "HTT illustration" }, Compare = new[] { "Repeat: reference", "Repeat: expanded" },
                    Quiz = new[] {
                        Q("Which gene is involved?", "HTT", "The insulin gene alone", "No inherited change", "Huntington's involves an expanded CAG repeat in HTT."),
                        Q("One parent has one expanded copy. What is the chance per child?", "50%, independently for each child", "Exactly one of every two siblings must inherit it", "The first child's result determines the next", "A 50% independent chance does not impose a fixed pattern across siblings."),
                        Q("What is an appropriate step before predictive testing?", "Genetic counseling", "Using the illustration to diagnose", "Counting shapes in this scene", "The illustration is not a genetic test; counseling supports informed choices.") }
                },
                Psych("Schizophrenia", "Symptoms & daily-life support",
                    new[] { "Understand different symptoms", "Explore a planning task", "Compare symptom domains", "Consider practical support" },
                    new[] { "Psychotic, negative, and cognitive symptoms can affect life in different ways.", "A desk and schedule provide a neutral context for discussing task planning.", "Choose a symptom domain. These are explanations, not induced hallucinations or a diagnostic test.", "Compare an unstructured task with clear steps and supportive communication. Responses vary." },
                    "Schizophrenia involves interacting genetic, developmental, and environmental factors. Psychotic symptoms can include hallucinations and delusions. Negative symptoms can include reduced motivation or expression; cognitive difficulties can affect attention and planning. A single chemical or brain region does not explain it.",
                    "A meeting, study session, or appointment can be harder to organize. Ask about the person's needs and avoid assuming that reduced expression means lack of interest. Schizophrenia is distinct from dissociative identity disorder.",
                    "Care can include antipsychotic medicines, psychological therapies, family education, rehabilitation, and support with work or study. Treatment is individualized. The task scene illustrates support, not a guaranteed response.",
                    "https://www.nimh.nih.gov/health/publications/schizophrenia",
                    new[] { "Psychotic symptoms", "Negative symptoms", "Cognitive symptoms", "Supportive planning" },
                    new[] { Q("Which statement is accurate?", "Symptoms may be psychotic, negative, or cognitive", "It is the same as DID", "It always means violence", "Symptoms vary; the diagnosis does not define a person's character or imply violence."), Q("What does the desk scene demonstrate?", "A context for discussing support", "A simulation of another person's mind", "A diagnostic test", "The scene explains task demands; it does not reproduce lived experience."), Q("What can help with planning?", "Clear steps and agreed support", "Blame", "Assuming a person cannot participate", "Respectful, individualized support can help participation.") }),
                Psych("Depression", "Energy, interest & routine",
                    new[] { "Understand more than sadness", "Explore a daily task", "Identify interacting difficulties", "Plan manageable support" },
                    new[] { "Depression can affect interest, energy, sleep, and thinking, as well as mood.", "A simple daily task provides a context for discussing initiation and concentration.", "Choose an example difficulty. The task blocks are a metaphor, not a measure of neurotransmitters.", "Break a task into agreed small steps and consider professional support. This is not an instant cure." },
                    "Depression involves biological, psychological, and environmental factors. Persistent low mood or loss of interest can occur with changes in sleep, appetite, energy, and concentration. It is not simply a single chemical deficiency.",
                    "Starting a meal, replying to a message, or attending a class may require much more effort. Visible inactivity does not tell you how much effort someone is making. The three task blocks represent example demands, not a symptom score.",
                    "Psychotherapy, medicines, or other treatments may help depending on assessment and preferences. Practical support can reduce demands while a person receives care. Offering a small achievable step is not a replacement for treatment.",
                    "https://www.nimh.nih.gov/health/publications/depression",
                    new[] { "Low energy", "Loss of interest", "Concentration", "Small steps & support" },
                    new[] { Q("Depression can involve which changes?", "Interest, energy, sleep, and concentration", "Only a bad mood", "A lack of effort by definition", "Depression can affect several aspects of daily functioning."), Q("What do the task blocks measure?", "Nothing clinically; they are a metaphor", "A serotonin level", "A diagnostic severity score", "The illustration explains task demands without measuring an individual's biology."), Q("How should support be offered?", "Collaboratively, alongside appropriate care", "As proof that treatment is unnecessary", "By insisting someone simply try harder", "Support should match the person's needs and preferences.") }),
                Psych("Generalized anxiety disorder", "Worry & the avoidance cycle",
                    new[] { "Understand persistent worry", "Explore an uncertain situation", "Follow a worry-avoidance cycle", "Consider a supported response" },
                    new[] { "This module focuses on generalized anxiety disorder, one of several anxiety disorders.", "An upcoming appointment is a neutral example of uncertainty, not an actual threat.", "Worry can prompt avoidance that brings short relief while leaving the underlying difficulty unresolved.", "A supported approach and professional treatment may help. The diagram is a conceptual cycle, not a body measurement." },
                    "GAD involves excessive, difficult-to-control worry across different areas of life. Restlessness, tension, sleep problems, and difficulty concentrating can occur. Psychological and biological factors interact; a single threat center is not a complete explanation.",
                    "Preparing for a routine appointment may become difficult when worry takes over. Avoidance can bring temporary relief, but can also maintain difficulties. This is one conceptual example, not a description of every anxiety disorder.",
                    "Treatments can include cognitive behavioral therapy and medicines selected with a clinician. Agreed practical support may help someone approach a task. This lesson does not prescribe exposure, breathing targets, or a medication.",
                    "https://www.nimh.nih.gov/health/publications/generalized-anxiety-disorder-gad",
                    new[] { "Uncertainty", "Persistent worry", "Avoidance & brief relief", "Supported approach" },
                    new[] { Q("Which condition is the focus here?", "Generalized anxiety disorder", "Every anxiety disorder as one condition", "A heart diagnosis", "The module focuses on GAD; other anxiety disorders have different patterns."), Q("Why can avoidance become unhelpful?", "Brief relief may maintain the cycle", "It always solves the underlying problem", "It proves danger is present", "Avoidance can reduce distress briefly while leaving longer-term difficulties unresolved."), Q("Is the animated cycle a clinical measurement?", "No, it is conceptual", "Yes, it measures heart risk", "Yes, it diagnoses GAD", "Assessment requires more than a conceptual illustration.") }),
                Psych("Bipolar disorder", "Episodes across time",
                    new[] { "Understand episodic changes", "Explore an example timeline", "Compare episode features", "Plan support & follow-up" },
                    new[] { "Bipolar disorder can involve episodes of depression and mania or hypomania, with periods of stability.", "The timeline shows selected example states, not a required order or duration.", "Choose a state to discuss changes in energy, sleep, activity, and mood. Mixed features can also occur.", "Care plans and recognition of changes can help. The timeline is not a self-diagnosis tool." },
                    "Mania can involve unusually increased energy or activity, elevated or irritable mood, and a reduced need for sleep. Depression has a different cluster of symptoms. Hypomania is distinct from mania; diagnosis depends on a full history and assessment. Biology, environment, and routines interact.",
                    "Episodes can affect judgment, work, relationships, sleep, and daily routines. Some people have periods of stability between episodes. The displayed states do not imply rapid daily switching or that everyone's episodes alternate.",
                    "Care commonly involves medicines, psychotherapy, regular follow-up, and an individualized plan for changes in sleep or mood. Treatment choices need professional assessment. The support toggle changes the plan illustration, not an episode or its biology.",
                    "https://www.nimh.nih.gov/health/publications/bipolar-disorder",
                    new[] { "A period of stability", "Mania / hypomania", "Depressive episode", "Care plan" },
                    new[] { Q("What can change during an episode?", "Energy, sleep, activity, and mood", "Only momentary happiness", "Nothing beyond ordinary preference", "Episodes involve sustained changes and need clinical assessment."), Q("Does the example show a mandatory episode order?", "No, order and duration vary", "Yes, everyone follows it", "Yes, it predicts tomorrow", "The timeline is illustrative and includes no calibrated time axis."), Q("What is a useful support?", "An individualized care and follow-up plan", "Changing medicines from this animation", "Treating the timeline as a diagnostic score", "Care planning requires a clinician and the person's history and preferences.") }),
                Psych("Dissociative identity disorder", "Memory continuity & support",
                    new[] { "Understand dissociation", "Explore a memory timeline", "Discuss discontinuities", "Offer present-focused support" },
                    new[] { "DID can involve identity disruption and memory gaps beyond ordinary forgetting.", "The cards represent everyday events in a fictional example, not separate people in a brain.", "A gap marks unavailable recall in the example. It is not proof of a diagnosis or a simulation of lived experience.", "Present-focused, respectful support and specialist care matter. Do not force recall or infer a trauma from this scene." },
                    "DID is a dissociative disorder, distinct from schizophrenia. Identity disruption and gaps in recall can occur. A diagnosis needs careful assessment; a memory gap by itself has many possible explanations. No single brain region or visual pattern establishes DID.",
                    "Uncertainty about an everyday event can be distressing. In the fictional timeline, one event card is unavailable. Its absence illustrates a concept; it does not prescribe a person's identities, history, or symptoms.",
                    "Talking therapies and specialist support can help people manage dissociation and associated difficulties. A shared record or calm orientation may support daily life when wanted. The lesson does not attempt to recover memories, provoke switching, or deliver therapy.",
                    "https://www.nhs.uk/mental-health/conditions/dissociative-disorders/",
                    new[] { "Everyday events", "A gap in recall", "Context & uncertainty", "Present-focused support" },
                    new[] { Q("DID is distinct from which condition?", "Schizophrenia", "A dissociative disorder category", "Its current name", "DID and schizophrenia are different diagnoses."), Q("Does one memory gap diagnose DID?", "No, careful assessment is needed", "Yes, always", "Only if a card is missing here", "Memory difficulties have many possible explanations."), Q("What is an appropriate approach?", "Respectful support without forcing recall", "Trying to provoke identity changes", "Treating the scene as recovered evidence", "This scene is fictional education, not a method to recover memories or diagnose a person.") })
            };
            // Vary correct-answer positions without changing the authored content.
            for (int m = 0; m < lessons.Length; m++)
                for (int q = 0; q < lessons[m].Quiz.Length; q++)
                {
                    var item = lessons[m].Quiz[q]; int slot = (m + q) % 3;
                    string temp = item.Options[slot]; item.Options[slot] = item.Options[0]; item.Options[0] = temp; item.Correct = slot;
                }
            return lessons;
        }

        static ModuleLesson Psych(string title, string heading, string[] stages, string[] descriptions, string biology,
            string daily, string care, string url, string[] examples, ReviewQuestion[] quiz)
        {
            return new ModuleLesson {
                Title = title, Heading = heading, Psychiatric = true, Stages = stages, Descriptions = descriptions,
                Biology = biology, DailyLife = daily, Care = care, SourceUrl = url,
                SourceName = url.Contains("nhs.uk") ? "NHS · Dissociative disorders" : "NIMH · Condition overview",
                Focus = "Choose an example below and compare practical support. The 3D objects organize an explanation; they are not a map of symptoms onto brain regions.",
                Caveat = "Fictional conceptual scenario. No claim to reproduce lived experience, induce symptoms, diagnose a person, or predict treatment response. No sensory hallucination effects are used.",
                Views = new[] { "Reference atlas", "Scenario", "Concept model", "Support context" },
                Compare = new[] { "Support: off", "Support: on" }, Examples = examples, ExampleNotes = Notes(title), Quiz = quiz
            };
        }

        static string[] Notes(string title)
        {
            switch(title)
            {
                case "Schizophrenia": return new[] {
                    "In this fictional planning context, check what the person understands and what help they want. The scene does not induce or imitate psychosis.",
                    "Starting a task may be difficult even when its steps are understood. Avoid treating reduced motivation or expression as laziness.",
                    "Attention and planning difficulties can make several instructions hard to manage. Offer one agreed step at a time.",
                    "The visible plan markers represent agreed steps and communication support, not a guaranteed change in symptoms." };
                case "Depression": return new[] {
                    "Preparing a meal can demand effort when energy is low. Discuss a manageable option rather than judging the completed task.",
                    "A previously enjoyable study activity may no longer feel rewarding. A visible book does not measure motivation or interest.",
                    "Replying to a message can involve several small decisions. Splitting the task may reduce its immediate demands.",
                    "Teal cues represent agreed small steps. They do not remove depression or replace professional assessment." };
                case "Generalized anxiety disorder": return new[] {
                    "The fictional appointment contains uncertainty. The diagram does not establish that a threat is present.",
                    "Repeated what-if thinking may take attention away from preparing for the appointment.",
                    "Avoiding preparation may bring short relief while leaving the appointment unresolved. Follow the marker around the conceptual cycle.",
                    "The teal branch represents an agreed practical next step with support. It is a discussion prompt, not a prescribed exposure exercise." };
                case "Bipolar disorder": return new[] {
                    "The baseline marker represents a selected period of stability, not a claim that symptoms are absent for every person between episodes.",
                    "The elevated marker groups examples for discussion. Mania and hypomania differ clinically; increased energy and reduced need for sleep require assessment in context.",
                    "The lower marker represents an example depressive episode. Its drawn height does not measure severity or predict duration.",
                    "A care plan can identify preferred supports and changes that warrant review. Adding the plan does not instantly change an episode." };
                default: return new[] {
                    "The cards represent fictional everyday events. They are not records about any real person.",
                    "The dim card marks unavailable recall in this example. It is not evidence of a particular cause or a diagnosis.",
                    "Uncertainty about an event does not reveal what happened. Avoid filling the gap with assumptions or pressure to remember.",
                    "An agreed shared record can provide present-day context without claiming to recover a missing memory." };
            }
        }
    }
}
