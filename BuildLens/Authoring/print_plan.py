from layout import *
from reportlab.pdfgen.canvas import Canvas
from reportlab.lib.colors import HexColor
from reportlab.lib.units import mm
import math, random, pypdfium2 as pdf
out=root/'Assets/WebGLTemplates/BuildLens'
path=out/'House-01.pdf'
c=Canvas(str(path),pagesize=(297*mm,210*mm))
c.setTitle('BuildLens   /   Courtyard House 01     •     Ground plan')
red='#E10600';black='#17191a';grey='#777b78';fog='#e8eae6';white='#FFFFFF'
s=1000*mm/110
c.translate(148.5*mm,105*mm+s);c.scale(s,s)
def line(x,z,X,Z,w=.025,col=black):
    c.setLineWidth(w);c.setStrokeColor(HexColor(col));c.line(x,z,X,Z)
def rect(x,z,w,d,col=black):
    c.setFillColor(HexColor(col));c.rect(x,z,w,d,fill=1,stroke=0)
def label(x,z,txt,h=.36,col=black,l=False,b=True):
    c.setFillColor(HexColor(col));c.setFont('Helvetica-Bold' if b else 'Helvetica',h)
    (c.drawString if l else c.drawCentredString)(x,z,txt)
def tree(x,z,r):
    random.seed(x+z)
    c.setStrokeColor(HexColor(grey));c.setLineWidth(.026)
    c.circle(x,z,r)
    for i in range(38):
        a=random.random()*6.28
        u=random.uniform(.3,.96)*r
        line(x,z,x+math.cos(a)*u,z+math.sin(a)*u,random.choice([.02,.05,.12]),random.choice([black,grey,'#bcc2b4']))
for x,z in [(-15,8.55),(-15,-11.35),(13.87,8.55),(13.87,-11.35)]:
    random.seed(x*z)
    for i in range(6):
        for j in range(6):
            if random.random()<.55:rect(x+i*.2,z+j*.2,.2,.2)
rect(-15,6.6,.18,1.9,red)
label(-14.5,7.64,'BuildLens',.88,l=True)
label(-14.5,6.75,'01   /   COURTYARD HOUSE',.32,l=True)
label(14.85,7.53,'N',.4)
line(14.85,6.1,14.85,7.28,.07);line(14.85,7.28,14.52,6.58,.11);line(14.85,7.28,15.18,6.58)
for x,z,r in [(-10,-7,1.25),(-9.8,4,1.45),(10,2,1.6),(9.85,-5.9,1.04),(7.5,7,1.05),(-4,7,1.2),(1.8,7.6,.93)]:tree(x,z,r)
rect(-7.75,-10.95,4.4,5.95,fog)
for j in range(10):line(-7.75,-5-j*.6,-3.35,-5-j*.6,.018,grey)
for j in range(7):rect(-2.73,-5.7-j*.82,1.95,.68,'#b8bcb5')
rect(1,-9.9,7,3.5,black);rect(1.12,-9.78,6.76,3.26,fog)
for i in range(15):line(1.15,-9.65+.21*i,7.85,-9.65+.21*i,.025,white)
label(4.5,-8.24,'POOL',.34)
for w in walls:
    if w['f']:continue
    for a,b,k in pieces(w):
        x,z=xy(w,a);X,Z=xy(w,b)
        if k in ('door','entry'):
            if x==X:line(x,z,x+b-a,z,.06);c.arc(x-b+a,z-b+a,x+b-a,Z,0,90)
            else:line(x,z,x,z+b-a,.06);c.arc(x-b+a,z-b+a,X,z+b-a,0,90)
        elif k:
            line(x,z,X,Z,.12,grey);line(x,z,X,Z,.055,white)
            for i in range(round((b-a)/1.3)+1):
                u,v=xy(w,a+i*(b-a)/max(1,round((b-a)/1.3)))
                rect(u-.065,v-.065,.13,.13)
        else:line(x,z,X,Z,.24 if w['e'] else .15)
for i in range(20):line(-.55,-1.45+i*.275,.85,-1.45+i*.275,.036)
line(.15,-1,.15,3.38,.048,red);line(.15,3.38,-.05,3,.05,red);line(.15,3.38,.35,3,.05,red)
for x,z,w,d in [(-7.6,2.74,2,2),(-7.53,4.14,.82,.45),(-6.52,4.14,.82,.45),(2.32,-3.7,.96,2.85),(3.3,-3.7,1.66,.93),(4.27,-2.45,1.68,.74),(7.44,-3.98,.26,3.2),(2.41,1.22,1.05,2.43),(4.9,1.15,2.32,.97),(4.72,4.13,2.96,.6),(7.18,2.36,.55,1.77),(-3.79,3.84,1.58,1)] + [(x,z,.43,.47) for x in (1.82,3.61) for z in (1.38,2.22,3.06)]:
    rect(x,z,w,d,grey);rect(x+.045,z+.045,w-.09,d-.09,fog)
for i,(r,(x,z)) in enumerate(zip(rooms,[(-1.85,-3.5),(5.14,-1.54),(2.8,.48),(5.89,3.31),(-6.1,1.86),(-3,3.05),(-5.63,-2)])):
    label(x,z,r['name'].upper(),.29 if i in (5,0) else .34)
line(-8,5.7,8,5.7)
for x in [-8,-4,1,8]:line(x-.12,5.58,x+.12,5.82,.055)
for x,t in [(-6,'4.00'),(-1.5,'5.00'),(4.5,'7.00')]:label(x,5.88,t,.3)
label(-13.48,-11.29,'GROUND FLOOR     /     1:110 AT A4     /     METRES',.33,l=True)
label(7.24,-10.95,'SCAN THE FULL SHEET     +     AR  01',.32,red,l=True)
for i in range(5):rect(-15+i,-9.55,1,.15,grey if i%2 else black)
label(-15,-9.22,'0',.32);label(-10,-9.22,'5 m',.32)
for x,z in [(-13,-6.8),(-13,1.1),(12.35,-8.9),(12.3,4.55)]:
    random.seed(x*z)
    for i in range(7):
        for j in range(13):
            if random.random()<.44:rect(x+i*.176,z+j*.176,.176,.176,random.choice([black,black,grey]))
c.showPage();c.save()
im=pdf.PdfDocument(path)[0].render(scale=1188/(297*mm)).to_pil()
im.save(out/'target.png')

