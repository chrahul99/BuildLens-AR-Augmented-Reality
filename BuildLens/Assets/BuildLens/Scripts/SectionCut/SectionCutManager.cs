using UnityEngine;
namespace BuildLens {
public class SectionCutManager {
 public Vector3 value=new(0,3,0),direction,current=new(0,3,0);
 public static bool Inside(Vector3 p,Vector3 at,Vector3 dir){
  Vector3 d=Vector3.Scale(at-p,dir);
  return d.x>=-.0001f&&d.y>=-.0001f&&d.z>=-.0001f;
 }
 public void Tick(Transform building,float t){
  current=Vector3.Lerp(current,value,t);
  if((current-value).sqrMagnitude<.000001f)current=value;
  Shader.SetGlobalMatrix("_ToHouse",building.worldToLocalMatrix);
  Shader.SetGlobalVector("_Cuts",current);Shader.SetGlobalVector("_Signs",direction);
 }
}
}
