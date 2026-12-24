"""Run with Blender -b -t 6 --factory-startup --python house.py"""
import sys, math, random, struct, bpy, bmesh
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from layout import *
from mathutils import Vector
from math import pi,cos,sin
bpy.ops.wm.read_factory_settings(use_empty=True)
random.seed(24)
scene=bpy.context.scene
scene.unit_settings.system='METRIC'
palette={'Concrete':'F8F6EF','Cement':'B9B5AC','Metal':'24292D','Oak':'BE8955','Walnut':'754931','Marble':'F1ECE3','Tile':'D8D1C4','Brick':'AF533B','Glass':'7BABBB','Linen':'DED3BD','Clay':'A75235','Sage':'819383','Ink':'353C42','Leaf':'638149','Pine':'344F36','Lime':'93A55C','Water':'40B9BC','Light':'FFDB8B','Blue':'4F98E7','Wire':'EB9B24','Stone':'878985'}
mats={}
for name,h in palette.items():
    m=bpy.data.materials.new(name)
    m.use_nodes=True
    bs=m.node_tree.nodes['Principled BSDF']
    color=tuple((int(h[i:i+2],16)/255)**2.2 for i in [0,2,4])+(1,)
    m.diffuse_color=color
    bs.inputs['Base Color'].default_value=color
    bs.inputs['Roughness'].default_value=.17 if name in ('Metal','Water','Glass') else .58
    if name=='Glass':
        bs.inputs['Transmission Weight'].default_value=.86
        bs.inputs['IOR'].default_value=1.16
        bs.inputs['Alpha'].default_value=.38
    if name=='Light':
        bs.inputs['Emission Color'].default_value=color
        bs.inputs['Emission Strength'].default_value=3
    mats[name]=m
batches={}
def group(name,f=-1,r=-1):
    global key
    key=(name,f,r)
def geom(m,v,faces,bevel=0):
    V,F=batches.setdefault((*key,m,bevel),([],[]))
    n=len(V);V.extend(v)
    F.extend(tuple(n+i for i in face) for face in faces)
def box(m,x,z,y,w,d,h,b=0,yaw=0):
    # bottom elevation, centred in plan
    v=[(x+a*w/2*cos(yaw)-k*d/2*sin(yaw),z+a*w/2*sin(yaw)+k*d/2*cos(yaw),y+c*h) for c in [0,1] for a,k in [(-1,-1),(1,-1),(1,1),(-1,1)]]
    geom(m,v,[(3,2,1,0),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)],b)
def rod(m,a,b,r,R=None,n=9):
    A=Vector(a);B=Vector(b);q=(B-A).to_track_quat('Z','Y')
    v=[t+q@Vector((s*cos(i*2*pi/n),s*sin(i*2*pi/n),0)) for t,s in [(A,r),(B,r if R==None else R)] for i in range(n)]
    geom(m,v,[tuple(reversed(range(n))),tuple(range(n,2*n))]+[(i,(i+1)%n,n+(i+1)%n,n+i) for i in range(n)])
def orb(m,x,z,y,w,d,h):
    v=[];F=[];n=9
    for j in range(6):
        a=(j/5-.5)*3.13
        for i in range(n):
            t=i*2*pi/n+j*.31
            v.append((x+w*cos(t)*cos(a),z+d*sin(t)*cos(a),y+h*sin(a)))
            if j:
                k=j*n+i;l=j*n+(i+1)%n
                F.extend([(k-n,l-n,l),(k-n,l,k)])
    geom(m,v,F)
def rail(x,z,X,Z,y):
    n=math.ceil(math.hypot(X-x,Z-z)/1.4)
    dx=(X-x)/n;dz=(Z-z)/n
    for i in range(n):
        box('Glass',x+(i+.5)*dx,z+(i+.5)*dz,y+.06,max(.03,abs(dx)-.026),max(.03,abs(dz)-.026),.96)
    for i in range(n+1):box('Metal',x+i*dx,z+i*dz,y,.045,.045,1.08)
    box('Metal',(x+X)/2,(z+Z)/2,y+1.045,max(.065,abs(x-X)),max(.065,abs(z-Z)),.048)
group('Foundation')
box('Cement',0,0,-.42,16.4,10.4,.36)
for f in [0,1]:
    y=3.25*f
    group('Flooring',f)
    slabs=[(-8,-5,8,5)] if not f else [(-8,-5,-.6,5),(-.6,-5,1,-1.45),(-.6,3.85,1,5),(.9,-1.45,1,3.85),(1,0,8,5)]
    for x,z,X,Z in slabs:
        box('Tile',(x+X)/2,(z+Z)/2,y-(.06 if not f else .245),X-x,Z-z,.058 if not f else .243)
        if f:
            group('Ceiling',0);box('Concrete',(x+X)/2,(z+Z)/2,3,X-x,Z-z,.005);group('Flooring',1)
    for j,r in enumerate(rooms):
        if r['f']!=f or j in (12,15,0):continue
        group('Flooring',f,j)
        x,z,X,Z=[r[k] for k in ('x','z','X','Z')]
        box('Oak' if j in (4,7,8,11,13,14) else 'Marble' if j in (5,9,10) else 'Cement' if j==6 else 'Tile',(x+X)/2,(z+Z)/2,y-.002,X-x,Z-z,.009)
    if f:
        group('Flooring',1,12);box('Concrete',-3.55,-5.98,2.93,9.5,2.03,.32)
        for i in range(14):box('Walnut',-3.55,-5.12-.132*i,3.25,9.26,.125,.025)
        group('Windows',1,12);rail(-8.19,-6.87,1.08,-6.87,3.27)
        for x in [-8.19,1.08]:rail(x,-6.87,x,-5.05,3.27)
        group('Windows',1,14);rail(1,0,4.5,0,3.25);rail(1,-5,1,0,3.25)
        rail(-.62,-1.45,-.62,3.85,3.25);rail(.93,.04,.93,3.85,3.25)
for w in walls:
    f=w['f'];r=w['r'];y=3.25*f
    thick=.245 if w['e'] else .145
    def tag(name=None):group(name or ('ExteriorWalls' if w['e'] else 'InteriorWalls'),f,r)
    def bar(m,u,v,h,H,t=thick,o=0):
        if v-u<.001 or H-h<.001:return
        x,z=xy(w,(u+v)*.5)
        if w['axis']=='x':box(m,x,z+o,h+y,v-u,t,H-h)
        else:box(m,x+o,z,h+y,t,v-u,H-h)
    for a,b,k in pieces(w):
        tag();H=3 if f or not w['e'] else 3.25
        if k==None:bar('Concrete',a,b,0,H);continue
        sill={'high':1.7,'window':.82}.get(k,0)
        top=2.38 if k in ('door','open','garage') else 2.83
        if r==1 and not f:top=3.25
        bar('Concrete',a,b,0,sill);bar('Concrete',a,b,top,H)
        if k=='open':continue
        door=k in ('entry','door','garage')
        tag('Doors' if door else 'Windows')
        for u in (a,b-.067):bar('Metal',u,u+.067,sill,top,.16)
        bar('Metal',a,b,top-.075,top,.16)
        if door:
            if k=='garage':
                for i in range(16):bar('Ink',a+.06,b-.06,i*.144,i*.144+.134,.095)
            elif k=='entry':
                bar('Walnut',a+.068,b-.068,0,top-.075,.11)
                bar('Metal',b-.27,b-.23,.68,1.77,.06,-.091)
            else:
                # hinged leaf parked open
                x,z=xy(w,a+.086);width=b-a-.16
                if w['axis']=='z':box('Oak',x+width/2,z,.01+y,width,.052,2.29)
                else:box('Oak',x,z+width/2,.01+y,.052,width,2.29)
        else:
            bar('Metal',a,b,sill,sill+.065,.16)
            bar('Glass',a+.067,b-.067,sill+.065,top-.075,.02)
            n=math.ceil((b-a)/1.62)
            for i in range(1,n):
                u=a+(b-a)*i/n;bar('Metal',u-.028,u+.028,sill,top,.125)
# rainscreen, blade columns and entry canopy
for f in [0,1]:
    group('ExteriorWalls',f,15 if f else 0)
    for i in range(24):
        x=-.93+i*.078 if not f else -3.2+i*.078
        if (not f and x<1) or (f and x<-2.5):box('Oak',x,-5.17,3.25*f,.054,.115,3.0 if f else 3.24)
    for i in range(20):box('Walnut',8.16, -.36+i*.053,3.25*f,.11,.04,3 if f else 3.25)
    box('Concrete',8.29,-5.07,3.25*f,.42,1.12,3.25)
    box('Concrete',-8.18,-5.19,3.25*f,.38,1.16,3.25)
group('ExteriorWalls',1,7)
for i in range(10):box('Oak',-7.94+i*.144,-5.54,3.26,.056,.48,2.99,0,.23)
group('Roof')
box('Concrete',0,0,6.25,17.36,11.12,.34)
box('Concrete',-3.45,-5.83,6.25,10.46,1.75,.34)
box('Metal',0,0,6.59,16.94,10.76,.05)
box('Cement',0,0,6.64,16.18,10.2,.027)
for j in (-1,1):
    box('Concrete',0,j*5.19,6.62,16.6,.17,.26)
    box('Concrete',j*8.21,0,6.62,.18,10.38,.26)
for i in range(22):box('Oak',-3.48,-5.22-i*.065,6.22,9.52,.054,.03)
group('Ceiling',1);box('Concrete',0,0,6.229,16,10,.021)
group('Staircase')
for i in range(19):
    z=-1.45+.279*i
    box('Oak',.15,z+.137,3.25*(i+1)/19-.1,1.38,.29,.1,.014)
    if i%2==0:rod('Metal',(-.5,z+.14,3.25*(i+1)/19),(-.5,z+.14,3.25*(i+1)/19+.93),.019)
rod('Metal',(-.5,-1.31,1.1),(-.5,3.71,4.18),.04)
for x in (-.29,.59):rod('Metal',(x,-1.29,.014),(x,3.78,3.14),.11,n=4)

def plant(x,z,y,k=.55):
    rod('Cement',(x,z,y),(x,z,y+k*.53),k*.19,k*.28,12)
    for i in range(12):
        a=random.random()*6.28
        rod(random.choice(['Leaf','Pine','Sage']),(x,z,y+k*.49),(x+k*.44*cos(a),z+k*.44*sin(a),y+k*random.uniform(.85,1.64)),k*.088,.006,5)
def table(x,z,y,w,d,h,m='Walnut'):
    box(m,x,z,y+h-.066,w,d,.067,.018)
    for i in [-1,1]:
        for j in [-1,1]:box('Metal',x+i*(w/2-.1),z+j*(d/2-.1),y,.047,.047,h-.06)
def chair(x,z,y,s):
    table(x,z,y,.48,.49,.46,'Oak')
    box('Linen',x,z,y+.46,.48,.49,.063,.026)
    box('Oak',x+s*.21,z,y+.5,.055,.49,.36,.021)
for j,x,z in [(4,-6.6,4.71),(7,-6.29,-.21),(8,-6.34,4.79)]:
    f=rooms[j]['f'];y=3.25*f
    group('Furniture',f,j)
    box('Linen',x,z-1.37,y+.01,2.79,2.51,.025)
    box('Walnut',x,z-1.09,y+.08,2,2.16,.27,.035)
    box('Sage' if f else 'Clay',x,z,y+.01,2.13,.14,1.24,.052)
    box('Concrete',x,z-1.08,y+.34,1.95,2.04,.26,.088)
    box('Linen',x,z-1.45,y+.56,2,1.39,.14,.063)
    box('Ink',x,z-1.89,y+.7,2.045,.48,.042,.018)
    for s in [-1,1]:
        box('Concrete',x+.475*s,z-.4,y+.6,.87,.47,.17,.081)
        k=x+1.27*s
        box('Oak',k,z-.32,y+.04,.45,.46,.45,.018)
        rod('Metal',(k,z-.32,y+.49),(k,z-.32,y+.8),.033)
        rod('Light',(k,z-.32,y+.76),(k,z-.32,y+1.02),.153,.12,14)
group('Furniture',1,11)
for i in range(5):box('Walnut',-5.2+.42*i,1.59,3.26,.395,.55,2.46)
for j,x,z in [(5,-3,4.29),(9,-7.23,1.32),(10,-2.68,4.28)]:
    f=rooms[j]['f'];y=f*3.25
    group('Furniture',f,j)
    box('Marble',x,z,y+.04,1.14,.98,.43,.06)
    box('Water',x,z,y+.47,.92,.71,.012,.005)
    box('Metal',x,z+.33,y+.48,.04,.045,.28)
    box('Metal',x,z+.24,y+.75,.04,.22,.03)
    orb('Concrete',x+.39,z-.86,y+.29,.24,.34,.22)
group('Furniture',0,1)
box('Linen',4.63,-2.43,.01,4.63,3.24,.02)
def sofa(x,z,y,n):
    box('Ink',x,z,y+.08,.95,.84*n,.22,.055)
    box('Linen',x-.4,z,y+.29,.23,.84*n,.57,.07)
    for i in range(n):
        u=z+(i-(n-1)/2)*.84
        box('Linen',x+.075,u,y+.29,.78,.826,.23,.082)
        box('Concrete',x-.23,u,y+.51,.23,.8,.44,.092)
    for i in [-1,1]:
        box('Linen',x,z+i*(n*.42+.075),y+.15,.97,.19,.56,.075)
        box('Clay' if i==1 else 'Sage',x-.035,z+i*(n*.42-.34),y+.5,.219,.5,.46,.092,.28*i)
sofa(2.84,-2.28,.026,3)
box('Linen',3.97,-3.3,.1,1.34,.95,.415,.075)
for x,z,h,r in [(4.77,-2.22,.39,.56),(5.47,-2.43,.27,.39)]:
    rod('Walnut',(x,z,.025),(x,z,h),r*.61,r*.57,18)
    rod('Marble',(x,z,h),(x,z,h+.045),r,n=24)
plant(4.74,-2.17,.44,.26)
box('Walnut',7.58,-2.72,.16,.48,3.2,.38,.03)
box('Metal',7.63,-2.64,.79,.11,1.96,1.16,.026)
plant(7,-.57,.01,1.13);plant(1.7,-4.31,.01,.85)
group('Furniture',0,2)
table(2.92,2.44,.01,1.09,2.5,.76,'Oak')
for i in range(3):
    for s in [-1,1]:
        chair(2.92+.84*s,1.58+i*.86,.01,s)
        x=2.92+s*.323;z=1.58+i*.86
        rod('Concrete',(x,z,.77),(x,z,.797),.147,n=14)
plant(2.92,2.44,.77,.25)
group('Furniture',0,3)
for i in range(5):
    x=4.98+i*.566
    box('Oak',x,4.44,.02,.55,.65,.91)
    box('Walnut',x,4.59,1.62,.55,.416,.98)
    box('Metal',x,4.11,.76,.36,.021,.028)
box('Marble',6.13,4.44,.93,2.93,.72,.065)
box('Ink',7.42,3.19,.01,.78,1.61,2.58,.02)
box('Walnut',6.14,1.61,.01,2.19,.96,.94)
box('Marble',6.14,1.61,.95,2.38,1.13,.069,.018)
box('Metal',6.78,1.61,1.02,.71,.5,.014)
for i in range(3):
    x=5.38+i*.73
    rod('Metal',(x,1.62,2.27),(x,1.62,3),.014)
    rod('Light',(x,1.62,2.13),(x,1.62,2.39),.16,.064,14)
    rod('Metal',(x,.81,.02),(x,.81,.63),.05)
    rod('Clay',(x,.81,.63),(x,.81,.72),.24,n=14)
group('Furniture',1,13)
table(6.48,2.6,3.26,1,2,.76,'Oak');chair(5.78,2.5,3.26,-1)
box('Metal',6.59,2.62,4.18,.058,.97,.58)
box('Metal',6.59,2.62,4.018,.04,.11,.24)
plant(7.27,4.48,3.26,.9)
group('Furniture',1,14);sofa(2,1.91,3.27,2);table(3.26,2,3.26,.63,1.28,.42,'Marble')
group('Furniture',1,12)
plant(-7.63,-6.19,3.27,.78);plant(.28,-6.21,3.27,.77)
table(-2.66,-5.99,3.27,.68,.69,.68);chair(-3.37,-6,3.27,-1);chair(-1.94,-6,3.27,1)
group('Furniture',0,6)
for i in range(5):box('Metal',-7.45,-1.15,i*.495,.6,3.1,.05)
for j in [-2.62,.31]:box('Metal',-7.45,j,0,.6,.053,2.12)
for f in (0,1):
    y=f*3.25
    group('Electrical',f)
    for x in (-7.71,-3.17,1.32,7.78):
        rod('Wire',(x,-4.5,y+.24),(x,4.5,y+.24),.039)
        rod('Wire',(x,-4.5,y+.24),(x,-4.5,y+2.85),.04)
    rod('Wire',(-7.71,4.5,y+.24),(7.78,4.5,y+.24),.045)
    group('Plumbing',f)
    for x in (-3,6,-6.78):
        rod('Blue',(x,4.3,y-.14),(x,4.3,y+3.11),.067)
    rod('Blue',(-6.78,4.3,y+.16),(6,4.3,y+.16),.067)
    group('ExteriorLighting',f)
    for x in [-7,-4.6,-1.8,.5,2.7,5,7.4]:
        rod('Light',(x,-5.34,2.88+y),(x,-5.34,2.93+y),.081)
group('Landscaping')
box('Cement',0,-1,-.78,23.12,20,.31)
box('Leaf',0,-1,-.47,23.08,19.97,.19)
for i in range(7):
    box('Concrete',-1.75,-5.48-i*.835,-.28,1.95,.71,.255-i*.03,.022)
for i in range(10):box('Cement',-5.56,-5.32-i*.591,-.28,4.4,.571,.242-i*.02)
box('Cement',4.5,-8.1,-.28,8.3,4.75,.21)
for i in range(24):box('Oak',-.04,-5.6-i*.214,-.25,.79,.201,.18)
for i in range(2):
    box('Walnut',9.19+i*1.04,-8,-.28,.86,2.18,.25,.034)
    box('Linen',9.19+i*1.04,-8,-.03,.8,2.1,.11,.04)
    box('Concrete',9.19+i*1.04,-7.29,.08,.69,.45,.15,.046)
group('SwimmingPool')
box('Water',4.5,-8.15,-.07,7,3.5,.039)
for j in [-1,1]:
    box('Marble',4.5,-8.15+1.805*j,-.07,7.28,.126,.106)
    box('Marble',4.5+3.56*j,-8.15,-.07,.126,3.53,.106)
for x in (1.42,2):
    rod('Metal',(x,-9.62,0),(x,-9.62,.54),.028)
    rod('Metal',(x,-9.62,.54),(x,-10.02,.54),.028)
    rod('Metal',(x,-10.02,.54),(x,-10.02,0),.028)
group('Landscaping')
for x,z,r in [(-10,-7,1.26),(-9.8,4,1.48),(10,2,1.58),(10,-5.9,.92),(7.5,7,1.1),(-4,7,1.23),(1.8,7.6,.95)]:
    rod('Walnut',(x,z,-.28),(x,z,2.44*r),.13,.068)
    for i in range(8):
        a=i*2.4
        X=x+r*cos(a)*.61;Z=z+r*sin(a)*.61;Y=r*random.uniform(1.74,3.16)
        rod('Walnut',(x,z,r*1.28),(X,Z,Y),.056,.022,6)
        orb(random.choice(['Leaf','Pine','Lime']),X,Z,Y,.72*r,.7*r,.91*r)
for i in range(88):
    x,z=(random.choice([-10.83,10.83]),random.uniform(-9.5,8)) if i<56 else (random.uniform(-10,10),8.51)
    r=random.uniform(.32,.71);orb(random.choice(['Leaf','Pine','Lime']),x,z,-.12,.66,.64,r)
for i in range(28):
    x=random.choice([-.59,-8.51,-3.09]);z=random.uniform(-10.62,-5.76)
    orb(random.choice(['Sage','Pine','Leaf']),x,z,-.19,.2,.29,random.uniform(.22,.48))
group('ExteriorLighting')
for x in (-8.04,-.55):
    for i in range(3):
        z=-6-i*2
        rod('Metal',(x,z,-.28),(x,z,.32),.076)
        rod('Light',(x,z,.32),(x,z,.45),.077)
# Construct editable Blender meshes and bevel upholstered or machined edges.
collections={}
def coll(p,n):
    if (p,n) not in collections:
        c=bpy.data.collections.new(n);p.children.link(c);collections[p,n]=c
    return collections[p,n]
building=coll(scene.collection,'BuildingRoot')
out=root/'Assets/BuildLens/Models'
with open(out/'Courtyard.bytes','wb') as stream:
    for (cat,f,r,m,bevel),(vs,fs) in batches.items():
        parent=coll(building,['GroundFloor','FirstFloor'][f]) if f>=0 and cat not in ['Electrical','Plumbing','ExteriorLighting'] else building
        layer=coll(parent,cat)
        name=f'{cat}_{r}_{m}'
        mesh=bpy.data.meshes.new(name)
        mesh.from_pydata(vs,[],fs);mesh.update()
        if bevel:
            bm=bmesh.new();bm.from_mesh(mesh)
            bmesh.ops.bevel(bm,geom=list(bm.edges),offset=bevel,segments=2,affect='EDGES',clamp_overlap=True)
            bm.to_mesh(mesh);bm.free()
        obj=bpy.data.objects.new(name,mesh);layer.objects.link(obj);mesh.materials.append(mats[m])
        mesh.calc_loop_triangles()
        stream.write((f'{cat},{f},{r},{m},{palette[m]},{len(mesh.loop_triangles)}\n').encode())
        for tri in mesh.loop_triangles:
            for idx in reversed(tri.vertices):
                x,z,y=mesh.vertices[idx].co
                stream.write(struct.pack('<fff',x,y,z))
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Authoring/Courtyard.blend'))
print('COURTYARD',len(batches),'batches',sum(len(o.data.loop_triangles) for o in scene.objects),'triangles')

