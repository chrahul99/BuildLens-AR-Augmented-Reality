using UnityEngine;
namespace BuildLens {
public interface IImagePose { void Receive(float[] m,float width);void Lose(); }
public class ARTrackingManager:IImagePose {
 public bool requested,found,seen;
 public float fov,zoom=1,yaw;
 public Vector3 pan,position;
 public Quaternion rotation;
 public void Reset(){zoom=1;yaw=0;pan=Vector3.zero;}
 public void Lose(){found=false;}
 // MindAR supplies GL camera-space columns. Target origin is the lower left.
 public void Receive(float[] m,float width){
  Vector3 x=new(m[0],m[1],-m[2]),z=new(m[4],m[5],-m[6]),y=new(m[8],m[9],-m[10]);
  Vector3 o=new(m[12],m[13],-m[14]);
  var p=(o+x*(m[16]*.5f)+z*(m[17]*.5f))*(width/m[16])+z;
  float k=found?.74f:1;
  position=Vector3.Lerp(position,p,k);
  rotation=Quaternion.Slerp(rotation,Quaternion.LookRotation(z,y),k);
  fov=m[18];found=true;
 }
 public void Apply(Transform anchor,Transform user){
  anchor.SetPositionAndRotation(position,rotation);
  user.localScale=Vector3.one*zoom;
  user.localRotation=Quaternion.Euler(0,yaw,0);
  user.localPosition=pan;
 }
}
}
