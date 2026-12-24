using UnityEngine;
using System.Collections.Generic;
namespace BuildLens {
public class FloorManager {
 public bool ground=true,first=true,roof=true,xray,wire;
 public float gap,spread;
 public string isolate="",highlight="";
 public Dictionary<string,float> coverage=new(){{"Electrical",0},{"Plumbing",0}};
 public void Restore(){
  ground=first=roof=true;xray=wire=false;gap=0;highlight=isolate="";coverage.Clear();
  coverage["Electrical"]=coverage["Plumbing"]=0;
 }
 public float Opacity(Surface p){
  var cat=p.category;
  if(isolate!="")return cat==isolate?1:0;
  if(cat=="Roof"&&!roof||p.level==1&&!first||p.level==0&&!ground||cat=="Staircase"&&!ground||
    cat=="Ceiling"&&(p.level==0&&(!first||gap>0)||p.level==1&&!roof))return 0;
  if(xray && (cat=="Electrical"||cat=="Plumbing"))return 1;
  coverage.TryGetValue(cat,out float a);
  if(!coverage.ContainsKey(cat))a=1;
  return xray&&(cat=="ExteriorWalls"||cat=="InteriorWalls"||cat=="Ceiling"||cat=="Flooring"||cat=="Roof")?a*.17f:a;
 }
}
}
