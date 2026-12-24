"""Blender background converter for static FBX / GLB assets with BuildLens semantics.
Run blender -b --factory-startup --python-exit-code 1 --python import_model.py -- source.glb
Output is an optional Replacement.bytes. Original meshes are retained.
"""
import sys,bpy,struct,re
from pathlib import Path
src=Path(sys.argv[sys.argv.index('--')+1]).resolve()
root=Path(__file__).resolve().parents[1]/'Assets/BuildLens/Models'
bpy.ops.wm.read_factory_settings(use_empty=True)
if src.suffix.lower()=='.fbx':bpy.ops.import_scene.fbx(filepath=str(src))
elif src.suffix.lower() in ['.glb','.gltf']:bpy.ops.import_scene.gltf(filepath=str(src))
else:raise ValueError('Expected FBX or glTF')
groups=set('Foundation ExteriorWalls InteriorWalls Flooring Windows Doors Furniture Ceiling Roof Staircase Electrical Plumbing Landscaping SwimmingPool ExteriorLighting'.split())
palette={}
with (root/'Courtyard.bytes').open('rb') as f:
    while h:=f.readline():
        cat,level,room,mat,hex,n=h.decode().strip().split(',')
        palette[mat]=hex
        f.seek(36*int(n),1)
palette['Brick']='B65B40'
dg=bpy.context.evaluated_depsgraph_get()
def segment(v):
    return re.sub(r'\.\d+$','',v)
chunks={};ignored=[]
for srcobj in bpy.context.scene.objects:
    if srcobj.type!='MESH': continue
    obj=srcobj.evaluated_get(dg)
    path=[segment(obj.name)]
    p=obj.parent
    while p:
        path.append(segment(p.name));p=p.parent
    cat=next((k for k in path if k in groups),None)
    if cat is None:ignored.append(obj.name);continue
    level=1 if 'FirstFloor' in path else (0 if 'GroundFloor' in path else -1)
    room=next((int(k[5:]) for k in path if re.fullmatch(r'Room_\d+',k)),-1)
    mesh=obj.to_mesh()
    mesh.calc_loop_triangles()
    for face in mesh.loop_triangles:
        mat=mesh.materials[face.material_index] if face.material_index<len(mesh.materials) else None
        m=segment(mat.name) if mat else 'Concrete'
        if m not in palette:raise ValueError(f'Unknown finish {m}. Use one of {list(palette)}')
        buf=chunks.setdefault((cat,level,room,m),bytearray())
        indices=face.vertices if obj.matrix_world.to_3x3().determinant()<0 else reversed(face.vertices)
        for i in indices:
            x,z,y=obj.matrix_world@mesh.vertices[i].co
            buf.extend(struct.pack('<fff',x,y,z))
    obj.to_mesh_clear()
if ignored:raise ValueError(f'Mesh nodes outside named groups: {ignored[:10]}')
if not chunks:raise RuntimeError('No architectural meshes')
with (root/'Replacement.bytes').open('wb') as f:
    for (cat,level,room,m),buf in chunks.items():
        f.write(f'{cat},{level},{room},{m},{palette[m]},{len(buf)//36}\n'.encode())
        f.write(buf)
print('Replacement geometry exported',len(chunks),'surface groups')
