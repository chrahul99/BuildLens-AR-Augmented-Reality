using UnityEngine;
namespace BuildLens {
public class ConstructionManager {
 public float progress=1,rate;
 public void Control(string action,float p=0){
  rate=action=="play"||action=="replay"?1:action=="reverse"?-1:0;
  if(action=="replay")progress=0;
  if(action=="skip")progress=1;
  if(action=="scrub")progress=Mathf.Clamp01(p);
 }
 public void Tick(float dt){
  progress=Mathf.Clamp01(progress+rate*dt/12);
  if(progress<=0||progress>=1)rate=0;
 }
 public float Stage(int i)=>Mathf.SmoothStep(0,1,Mathf.Clamp01(progress*8-i));
}
}
