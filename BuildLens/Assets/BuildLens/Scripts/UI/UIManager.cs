using UnityEngine;
using System;
using System.Globalization;
using System.Runtime.InteropServices;
namespace BuildLens {
public class UIManager:MonoBehaviour {
 public BuildingManager b;
 #if UNITY_WEBGL && !UNITY_EDITOR
 [DllImport("__Internal")] static extern void BL_Event(string message);
 #endif
 public void Notify(string s){
  #if UNITY_WEBGL && !UNITY_EDITOR
  BL_Event(s);
  #endif
 }
 void Start(){Notify("layout|"+JsonUtility.ToJson(b.plan));Status();}
 static float N(string s)=>float.Parse(s,CultureInfo.InvariantCulture);
 public void Pose(string csv){
  if(!b.ar.requested)return;
  if(csv=="lost"){b.ar.Lose();return;}
  var m=Array.ConvertAll(csv.Split(','),N);
  if(m.Length!=19)return;
  b.ar.Receive(m,b.plan.width);
  if(!b.ar.seen){b.ar.seen=true;b.build.Control("replay");b.dirty=true;}
 }
 string last;
 public void Status(){
  var a=b.ar;var w=b.walk;var m=b.measure;
  string info=m.count==2?m.Length(Vector3.Distance(m.a,m.b)):m.count==1?"Choose point B":"Choose point A";
  string s="state|"+Mathf.Round(b.build.progress*100)+"|"+info+"|"+(w.active?"Walking":a.requested?(a.found?"Tracked":"Scanning"):"3D view")+"|"+b.materials.undo.Count+"|"+b.materials.redo.Count;
  if(s!=last){last=s;Notify(s);}
 }
 public void Command(string command){
  var c=command.Split('|');float V(int i=1)=>N(c[i]);int I(int i=1)=>(int)V(i);
  var a=b.ar;var f=b.floors;var w=b.walk;var s=b.solar;var o=b.orbit;
  var sel=b.selection;var m=b.materials;var cut=b.cut;
  switch(c[0]){
   case "mode":a.requested=c[1]=="ar";a.found=a.seen=w.active=false;b.ResetView();b.build.Control("skip");break;
   case "frame":o.frame=new Vector2(V(),V(2));return;
   case "view":
    b.ResetView();
    if(c[1]=="top"){o.pitch=90;o.yaw=0;o.ortho=true;o.radius=38;}
    if(c[1]=="front"){o.pitch=1;o.yaw=0;o.ortho=true;}
    break;
   case "ortho":o.ortho=I()==1;break;
   case "drag":GestureManager.Drag(b,V(),V(2),I(3)==1,V(4));return;
   case "tap":sel.Tap(b,V(),V(2),I(3)==1);break;
   case "room":
    sel.room=I();sel.selected=null;
    if(sel.room>=0){
     var r=b.plan.rooms[sel.room];
     if(w.active)w.Enter(r);
     else if(!a.requested){o.pivot=r.Center+Vector3.up;o.radius=15;o.pitch=58;}
    }break;
   case "floor":f.ground=I()==1;f.first=I(2)==1;f.roof=I(3)==1;f.gap=V(4);break;
   case "cut":cut.value[I()]=V(2);cut.direction[I()]=V(3);break;
   case "opacity":f.coverage[c[1]]=V(2);break;
   case "highlight":f.highlight=c[1];break;
   case "isolate":f.isolate=c[1];break;
   case "style":f.xray=I()==1;f.wire=I(2)==1;break;
   case "restore":f.Restore();sel.selected=null;sel.room=-1;break;
   case "paint":
    int count=m.Apply(b.parts,c[1],I(2),c[3],c[4]);
    Notify("toast|"+(count>0?"Finish applied":"No matching surface in this room"));
    if(count>0){sel.selected=null;sel.room=-1;}
    break;
   case "undo":m.History(true);break;
   case "redo":m.History(false);break;
   case "reset":m.Reset(b.parts);break;
   case "save":ConfigurationManager.Save(m);Notify("toast|Finishes saved on this device");break;
   case "load":Notify("toast|"+(ConfigurationManager.Load(m)?"Finishes loaded":"No saved finishes"));break;
   case "sun":s.hour=V();s.doy=I(2);s.lat=V(3);s.lon=V(4);s.utc=V(5);s.north=V(6);s.shadows=I(7)==1;s.lamps=I(8)==1;break;
   case "horizon":
    float hour=s.Horizon(I()==1);
    Notify(hour<0?"toast|No crossing on this date":"hour|"+hour.ToString(CultureInfo.InvariantCulture));break;
   case "unit":b.measure.feet=I()==1;break;
   case "measure":b.measuring=I()==1;break;
   case "clear":b.measure.count=0;break;
   case "time":b.build.Control(c[1],c.Length>2?V(2):0);break;
   case "walk":
    f.Restore();cut.direction=Vector3.zero;b.build.Control("skip");
    sel.room=-1;sel.selected=null;w.Enter(b.plan.rooms[I()]);b.measuring=false;break;
   case "exit":w.active=false;b.ResetView();break;
   case "speed":w.speed=V();break;
   case "stick":w.stick=new(V(),V(2));return;
  }
  b.dirty=true;Status();
 }
 #if UNITY_EDITOR
 void Update(){
  var mouse=UnityEngine.InputSystem.Mouse.current;
  if(mouse==null)return;
  Vector2 d=mouse.delta.ReadValue()/Screen.height;
  if(mouse.leftButton.isPressed||mouse.rightButton.isPressed)GestureManager.Drag(b,d.x,-d.y,mouse.rightButton.isPressed,1);
  float scroll=mouse.scroll.y.ReadValue();
  if(scroll!=0)GestureManager.Drag(b,0,0,false,Mathf.Exp(scroll*.003f));
 }
 #endif
}
}
