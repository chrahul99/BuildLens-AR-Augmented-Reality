using UnityEngine;
namespace BuildLens {
public class SelectionManager {
 public int room=-1;
 public string slot="ExteriorWalls";
 public Surface selected;
 readonly RaycastHit[] hits=new RaycastHit[96];
 public void Tap(BuildingManager b,float x,float y,bool inspect){
  Physics.SyncTransforms();
  int n=Physics.RaycastNonAlloc(b.cam.ViewportPointToRay(new Vector3(x,1-y,0)),hits);
  float best=float.PositiveInfinity;Surface chosen=null;Vector3 hit=default;
  for(int i=0;i<n;i++){
   var h=hits[i];if(h.distance>=best)continue;
   if(!h.collider.TryGetComponent<Surface>(out var p))continue;
   if(!SectionCutManager.Inside(b.root.InverseTransformPoint(h.point),b.cut.current,b.cut.direction))continue;
   best=h.distance;chosen=p;hit=h.point;
  }
  if(!chosen)return;
  if(b.measuring&&!inspect){b.measure.Point(chosen,hit);return;}
  selected=chosen;room=chosen.room;slot=chosen.Slot;
  if(inspect)b.ui.Notify("inspect|"+chosen.category+"|"+chosen.room+"|"+chosen.Slot);
  else b.ui.Notify("pick|"+chosen.category+"|"+chosen.room+"|"+chosen.Slot);
 }
}
}
