using UnityEngine;
namespace BuildLens {
public class Surface:MonoBehaviour {
 public int level,room;
 public string category,finish;
 public MeshRenderer mesh;
 public MeshCollider hit;
 public int Stage=> category switch {
  "Foundation"=>0, "Roof"=>6,"Staircase"=>4,"SwimmingPool" or "Landscaping" or "ExteriorLighting"=>7,
  _ when level==1=>5,"Doors" or "Windows"=>2,"Furniture" or "Ceiling"=>3,_=>1
 };
 public string Slot=>category switch {
  "Windows" when finish=="Metal"=>"Frames",
  "ExteriorWalls" when finish=="Oak"||finish=="Walnut"=>"Panels",
  "Furniture" when room==3=>"Kitchen",
  "Flooring" when room==7||room==8||room==4=>"Bedroom",
  "Flooring" when room==5||room==9||room==10=>"Bathroom",
  _=>category
 };
}
}
