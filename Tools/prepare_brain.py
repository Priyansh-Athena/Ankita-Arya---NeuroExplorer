"""Convert the CC BY 4.0 HRA brain into an offline Unity FBX resource.
Run with Blender --background --factory-startup --python Tools/prepare_brain.py.
"""
import bpy
import json
from pathlib import Path
from mathutils import Vector

root = Path(__file__).resolve().parents[1]
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.gltf(filepath=str(root / 'SourceAssets/HRA/brain.glb'))
objects = [o for o in bpy.context.scene.objects if o.type == 'MESH']
points = [o.matrix_world @ Vector(c) for o in objects for c in o.bound_box]
low = Vector(tuple(min(p[i] for p in points) for i in range(3)))
high = Vector(tuple(max(p[i] for p in points) for i in range(3)))
center = (low + high) / 2
scale = 3.1 / max(high - low)
for obj in objects:
    matrix = obj.matrix_world.copy()
    obj.parent = None
    obj.matrix_world.identity()
    for vertex in obj.data.vertices:
        vertex.co = (matrix @ vertex.co - center) * scale
    obj.data.materials.clear()
    for face in obj.data.polygons:
        face.use_smooth = True
    # Keep the source surfaces intact: shading may improve, anatomy is not smoothed or invented.
for obj in list(bpy.context.scene.objects):
    if obj.type != 'MESH':
        bpy.data.objects.remove(obj, do_unlink=True)
for index, obj in enumerate(objects):
    # A real surface vertex, not a bounding-box center that may fall in empty space.
    bounds_center = sum((Vector(c) for c in obj.bound_box), Vector()) / 8
    anchor_vertex = min(obj.data.vertices, key=lambda v: (v.co - bounds_center).length_squared)
    anchor = bpy.data.objects.new('Anchor_' + str(index), None)
    bpy.context.collection.objects.link(anchor)
    anchor.parent = obj
    anchor.location = anchor_vertex.co
bpy.ops.object.select_all(action='SELECT')
output = root / 'Assets/NeuroExplorer/Resources/Anatomy/HraBrain.fbx'
bpy.ops.export_scene.fbx(filepath=str(output), use_selection=True, object_types={'MESH', 'EMPTY'},
                         add_leaf_bones=False, bake_anim=False, axis_forward='-Z', axis_up='Y')
print('EXPORTED', len(objects), 'meshes;', sum(len(o.data.polygons) for o in objects), 'faces;', output)
manifest = {'source': 'HRA brain-female v1.3', 'faces': sum(len(o.data.polygons) for o in objects),
            'meshes': [{'id': o.name, 'anchor': 'Anchor_' + str(i)} for i, o in enumerate(objects)]}
(output.parent / 'AtlasManifest.json').write_text(json.dumps(manifest, indent=2), encoding='utf-8')
