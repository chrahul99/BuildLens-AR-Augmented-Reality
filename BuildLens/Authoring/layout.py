"""Courtyard House 01. Metres, X east, Z north. Plan and Blender share this description."""
import json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
rooms=[]
def room(name,f,x,z,X,Z,sx,sz,h=3):
    rooms.append(dict(name=name,f=f,x=x,z=z,X=X,Z=Z,sx=sx,sz=sz,h=h))
room('Entry',0,-3,-5,1,1,-1.75,-3.5)
room('Living',0,1,-5,8,0,2,-2,6.25)
room('Dining',0,1,0,4.5,5,1.6,1)
room('Kitchen',0,4.5,0,8,5,5.7,2.85)
room('Guest',0,-8,1,-4,5,-4.85,2)
room('Bath',0,-4,2,-2,5,-3,2.65)
room('Garage',0,-8,-5,-3,1,-3.7,-1)
room('Main suite',1,-8,-5,-3,0,-4.1,-2)
room('Bedroom',1,-8,2,-4,5,-4.65,2.8)
room('En suite',1,-8,0,-5.5,2,-6,1)
room('Shower',1,-4,3,-2,5,-3.3,3.6)
room('Wardrobe',1,-5.5,0,-3,2,-4.6,1)
room('Balcony',1,-8,-6.9,1,-5,-4,-6)
room('Office',1,4.5,0,8,5,5.3,1)
room('Lounge',1,1,0,4.5,5,1.7,3.9)
room('Landing',1,-3,-5,1,0,-2,-2)
walls=[]
def wall(f,r,axis,v,a,b,*holes,e=False):
    walls.append(dict(f=f,r=r,axis=axis,v=v,a=a,b=b,holes=holes,e=e))
# openings [centre, width, kind]
for f in [0,1]:
    wall(f,6 if not f else 7,'x',-5,-8,-3,(-5.6,3.95,'garage' if not f else 'slide'),e=True)
    wall(f,f*15,'x',-5,-3,1,(-1.75,1.34,'entry') if not f else (-1.15,2.75,'slide'),e=True)
    wall(f,1,'x',-5,1,8,(4.55,6.32,'glass'),e=True)
    wall(f,1,'z',8,-5,0,(-2.56,4.15,'glass'),e=True)
    wall(f,13 if f else 3,'z',8,0,5,(2.35,3.5,'window'),e=True)
    wall(f,7 if f else 6,'z',-8,-5,2 if f else 1,(-2.2,2.6,'window' if f else 'high'),e=True)
    wall(f,8 if f else 4,'z',-8,2 if f else 1,5,(3.5,1.85,'window'),e=True)
    wall(f,8 if f else 4,'x',5,-8,-4,(-6,2.65,'window'),e=True)
    wall(f,10 if f else 5,'x',5,-4,1,(-3,1.12,'high'),(0,1.43,'glass'),e=True)
    wall(f,14 if f else 2,'x',5,1,4.5,(2.75,2.92,'glass'),e=True)
    wall(f,13 if f else 3,'x',5,4.5,8,(6.25,2.68,'window'),e=True)
wall(0,6,'z',-3,-5,1,(-.06,.98,'door'))
wall(0,4,'x',1,-8,-3)
wall(0,4,'z',-4,1,5,(1.61,1,'door'))
wall(0,5,'x',2,-4,-2,(-2.94,.9,'door'))
wall(0,5,'z',-2,2,5)
wall(1,7,'z',-3,-5,2,(-1.5,1,'door'))
wall(1,9,'x',0,-8,-5.5,(-6,.86,'door'))
wall(1,11,'x',0,-5.5,-3,(-4.5,1.1,'open'))
wall(1,9,'z',-5.5,0,2)
wall(1,8,'x',2,-8,-3)
wall(1,8,'z',-4,2,5,(2.52,.9,'door'),(3.75,.86,'door'))
wall(1,10,'x',3,-4,-2)
wall(1,10,'z',-2,3,5)
wall(1,13,'z',4.5,0,5,(1.36,1,'door'))
def pieces(w):
    a=w['a']
    for c,d,k in w['holes']:
        if c-d/2>a:yield a,c-d/2,None
        yield c-d/2,c+d/2,k
        a=c+d/2
    if w['b']>a:yield a,w['b'],None
def xy(w,u):return (u,w['v']) if w['axis']=='x' else (w['v'],u)
if __name__=='__main__':
    barriers=[]
    for w in walls:
        for a,b,k in pieces(w):
            if k in ('door','entry','open','slide'):continue
            x,z=xy(w,a);X,Z=xy(w,b)
            barriers.append(dict(x=x,z=z,X=X,Z=Z,f=w['f']))
    data=dict(rooms=rooms,barriers=barriers,width=32.67,area=160+125-1.5*5.3,height=6.88)
    (root/'Assets/BuildLens/Models/Plan.json').write_text(json.dumps(data,indent=2))

