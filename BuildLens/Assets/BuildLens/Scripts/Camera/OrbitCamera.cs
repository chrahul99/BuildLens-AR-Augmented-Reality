using UnityEngine;
namespace BuildLens {
public class OrbitCamera {
 public float yaw=-28,pitch=24,radius=40;
 public Vector3 pivot=new(0,.8f,-1);
 public bool ortho;
 public Vector2 frame;
 Vector2 shift;
 public float explode;
 public void Reset(){yaw=-28;pitch=24;radius=40;pivot=new(0,.8f,-1);ortho=false;}
 public void Show(Camera cam,float t){
  shift=Vector2.Lerp(shift,frame,t);
  float size=(radius+explode*1.8f)*Mathf.Max(1,1.1f/(cam.aspect*(1+shift.x)));
  if(shift.y>.05f)size=Mathf.Max(size,radius/(1-shift.y));
  var center=pivot+Vector3.up*(explode*.87f);
  Quaternion q=Quaternion.Euler(pitch,yaw,0);
  cam.orthographic=ortho;cam.orthographicSize=size*.345f;cam.fieldOfView=40;
  cam.transform.SetPositionAndRotation(Vector3.Lerp(cam.transform.position,center-q*Vector3.forward*size,t),Quaternion.Slerp(cam.transform.rotation,q,t));
  var projection=cam.projectionMatrix;
  if(ortho){projection.m03=shift.x;projection.m13=shift.y;}
  else{projection.m02=-shift.x;projection.m12=-shift.y;}
  cam.projectionMatrix=projection;
 }
}
}
