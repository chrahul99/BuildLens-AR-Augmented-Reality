using UnityEngine;
using UnityEngine.UI;
namespace BuildLens {
public class MeasurementManager:MonoBehaviour {
 public RectTransform line;
 public Text label;
 public bool feet;
 public int count;
 public Vector3 a,b;
 public Transform first,second;
 public Vector3 localA,localB;
 public static float Units(float m,bool imperial)=>m*(imperial?3.2808399f:1);
 public string Length(float m)=>Units(m,feet).ToString("0.00")+(feet?" ft":" m");
 public string Area(float m)=>Units(Units(m,feet),feet).ToString("0.0")+(feet?" ft²":" m²");
 public void Point(Surface p,Vector3 pos){
  var t=p.transform;
  Vector3 q=t.InverseTransformPoint(pos);
  // Exported meshes use the original building coordinate system.
  if(count!=1){first=t;localA=a=q;count=1;}
  else{second=t;localB=b=q;count=2;}
 }
 public void Show(Camera cam,bool visible){
  visible&=count>0&&first&&first.gameObject.activeInHierarchy;
  if(count==2)visible&=second&&second.gameObject.activeInHierarchy;
  line.gameObject.SetActive(visible&&count==2);label.gameObject.SetActive(visible);
  if(!visible)return;
  var p=cam.WorldToScreenPoint(first.TransformPoint(localA));
  var q=count==2?cam.WorldToScreenPoint(second.TransformPoint(localB)):p;
  if(p.z<=0||q.z<=0){line.gameObject.SetActive(false);label.gameObject.SetActive(false);return;}
  Vector2 d=q-p;Vector2 mid=(p+q)*.5f;
  line.position=mid;line.sizeDelta=new Vector2(d.magnitude,3);
  line.rotation=Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);
  label.rectTransform.position=mid+Vector2.up*22;
  label.text=count==2?Length(Vector3.Distance(a,b)):"＋ A";
 }
}
}
