import bpy, math
from mathutils import Vector
from pathlib import Path
s=bpy.context.scene
s.render.engine='CYCLES'
s.cycles.samples=9
s.cycles.use_denoising=True
s.cycles.max_bounces=6
s.render.resolution_x=1760;s.render.resolution_y=1180
s.render.resolution_percentage=100
s.world=bpy.data.worlds.new('Sky')
s.world.color=(.66,.73,.82)
s.view_settings.view_transform='AgX'
s.view_settings.look='AgX - Medium High Contrast'
for o in s.objects:
    if o.name.startswith(('Plumbing','Electrical')):o.hide_render=True
bpy.ops.object.light_add(type='SUN',location=(8,-11,14))
l=bpy.context.object
l.data.energy=4.4;l.data.angle=.12;l.data.color=(1,.88,.72)
l.rotation_euler=(-l.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.object.camera_add(location=(15.7,-30.1,9.6))
c=bpy.context.object
c.rotation_euler=(Vector((.8,-1.25,2.32))-c.location).to_track_quat('-Z','Y').to_euler()
c.data.lens=37;s.camera=c
s.render.film_transparent=True
s.render.use_stamp_filename=False
s.render.filepath=str(Path(__file__).resolve().parents[1]/'Assets/WebGLTemplates/BuildLens/cover.png')
bpy.ops.render.render(write_still=True)
