using UnityEngine;
using UnityEngine.InputSystem;
namespace BuildLens {
public class GestureManager {
 public static Vector2 Keys(){
  var k=Keyboard.current;if(k==null)return Vector2.zero;
  return new((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
 }
 public static void Drag(BuildingManager b,float x,float y,bool pan,float zoom){
  var w=b.walk;var ar=b.ar;var cam=b.cam;var orbit=b.orbit;
  if(w.active){w.yaw+=x*105;w.pitch=Mathf.Clamp(w.pitch+y*100,-84,84);return;}
  if(ar.requested){
   if(pan){
    var a=b.anchor.InverseTransformDirection(new Vector3(x,-y,0));
    ar.pan=Vector3.ClampMagnitude(ar.pan+new Vector3(a.x,0,a.z)*19,14);
   }else ar.yaw-=x*175;
   ar.zoom=Mathf.Clamp(ar.zoom*zoom,.23f,2.85f);
  }else{
   if(pan)orbit.pivot+=(-cam.transform.right*x+cam.transform.up*y)*orbit.radius*.76f;
   else {orbit.yaw+=x*157;orbit.pitch=Mathf.Clamp(orbit.pitch+y*140,1,90);}
   orbit.radius=Mathf.Clamp(orbit.radius/zoom,3,73);
  }
 }
}
}
