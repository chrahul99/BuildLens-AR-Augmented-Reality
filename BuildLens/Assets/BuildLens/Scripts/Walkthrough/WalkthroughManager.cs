using UnityEngine;
namespace BuildLens {
public class WalkthroughManager {
 public bool active;
 public Vector3 feet;
 public Vector2 stick;
 public float speed=2,yaw,pitch;
 public void Enter(Room r){
  feet=new(r.sx,3.25f*r.f,r.sz);active=true;pitch=6;stick=Vector2.zero;
  Vector3 v=r.Center-feet;yaw=Mathf.Atan2(v.x,v.z)*Mathf.Rad2Deg;
 }
 public static float Stairs(float z)=>Mathf.InverseLerp(-1.45f,3.85f,z)*3.25f;
 bool Allowed(Layout plan,ref Vector3 p){
  bool stair=p.x>-.6f&&p.x<.9f&&p.z>=-1.45f&&p.z<=3.85f;
  float y=stair?Stairs(p.z):feet.y>1.625f?3.25f:0;
  if(Mathf.Abs(y-feet.y)>.29f)return false;
  if(stair&& (p.x<-.43f||p.x>.73f))return false;
  if(Mathf.Abs(p.x)>7.78||p.z>4.78||p.z< -4.78&&(y<3||p.x>.8||p.z< -6.65))return false;
  if(y>=3.24&&p.x>.8&&p.z<.19)return false;
  foreach(var b in plan.barriers){
   if(b.f!=(y>1.625?1:0))continue;
   float dx=p.x-Mathf.Clamp(p.x,b.x,b.X),dz=p.z-Mathf.Clamp(p.z,b.z,b.Z);
   if(dx*dx+dz*dz<.0529)return false;
  }
  p.y=y;return true;
 }
 public void Tick(Camera cam,Layout plan,Vector2 key,float dt){
  var rot=Quaternion.Euler(0,yaw,0);
  var dir=Vector2.ClampMagnitude(stick+key,1);
  var step=rot*new Vector3(dir.x,0,dir.y)*speed*Mathf.Min(dt,.05f);
  var next=feet+Vector3.right*step.x;
  if(Allowed(plan,ref next))feet=next;
  next=feet+Vector3.forward*step.z;
  if(Allowed(plan,ref next))feet=next;
  cam.orthographic=false;cam.fieldOfView=71;
  cam.transform.SetPositionAndRotation(feet+Vector3.up*1.61f,Quaternion.Euler(pitch,yaw,0));
 }
}
}
