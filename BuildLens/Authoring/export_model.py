"""Export the editable Courtyard blend with semantic parent names for interchange."""
import bpy,sys
from pathlib import Path
base=Path(__file__).resolve().parents[1]
out=Path(sys.argv[sys.argv.index('--')+1]).resolve() if '--' in sys.argv else base/'Authoring'
objects=list(bpy.context.scene.objects)
named={}
def node(p,name):
    if (p,name) not in named:
        obj=bpy.data.objects.new(name,None)
        bpy.context.scene.collection.objects.link(obj)
        obj.parent=p
        named[p,name]=obj
    return named[p,name]
building=node(None,'BuildingRoot')
# Collections are stored under floor or as root-level component collections.
levels={}
for level in ('FirstFloor','GroundFloor'):
    for sub in bpy.data.collections[level].children:
        levels[sub]=level
for obj in objects:
    if obj.type!='MESH':continue
    cat,room,mat=obj.name.split('_')
    obj.name='Detail'
    col=obj.users_collection[0]
    floor=node(building,levels[col]) if col in levels else building
    parent=node(floor,cat)
    obj.parent=node(parent,'Room_'+room) if int(room)>=0 else parent
bpy.ops.export_scene.gltf(filepath=str(out/'Courtyard.glb'),export_format='GLB',export_yup=True)
if '--fbx' in sys.argv:
    bpy.ops.export_scene.fbx(filepath=str(out/'Courtyard.fbx'),object_types={'EMPTY','MESH'})
