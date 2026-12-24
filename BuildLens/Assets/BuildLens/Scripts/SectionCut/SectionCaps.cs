using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace BuildLens {
// Fill each closed, convex contour of the procedural structural solids.
// End points are joined in unscaled house space. Other planes clip the cap in the same shader.
public sealed class SectionCaps {
 readonly Mesh mesh;
 readonly MeshRenderer renderer;
 readonly List<Vector3> vertices=new();
 readonly List<int> indices=new();
 readonly List<Vector2> uv=new();
 readonly Dictionary<Mesh,Vector3[]> cache=new();
 readonly List<(Vector3 a,Vector3 b)> segments=new();
 readonly List<Vector3> contour=new();
 Vector3 lastCut,lastSigns;
 bool stale=true;
 public SectionCaps(BuildingManager b){
  var o=new GameObject("Section profiles");
  o.transform.SetParent(b.root,false);
  mesh=new Mesh{name="Section surfaces"};mesh.MarkDynamic();
  o.AddComponent<MeshFilter>().sharedMesh=mesh;
  renderer=o.AddComponent<MeshRenderer>();renderer.shadowCastingMode=ShadowCastingMode.Off;
  renderer.sharedMaterial=b.definition.Finish("Clay");
 }
 public void Dispose(){Object.Destroy(mesh);}
 public void Tick(BuildingManager b,bool modified){
  var cut=b.cut;
  stale|=modified||cut.direction!=lastSigns||lastCut!=cut.current;
  if(!stale)return;
  renderer.enabled=false;
  if(b.floors.wire||b.floors.xray||cut.direction==Vector3.zero||b.build.rate!=0||
     (cut.value-cut.current).sqrMagnitude>.000001f)return;
  lastCut=cut.current;lastSigns=cut.direction;stale=false;
  vertices.Clear();indices.Clear();uv.Clear();
  foreach(var part in b.parts){
   if(!part.gameObject.activeSelf||part.mesh.sharedMaterial.name=="Glass"||
      part.category is "Landscaping" or "Furniture" or "Electrical" or "Plumbing" or "ExteriorLighting")continue;
   var source=part.hit.sharedMesh;
   var tr=part.transform;
   for(int axis=0;axis<3;axis++){
    if(lastSigns[axis]==0)continue;
    float plane=(lastCut[axis]-tr.localPosition[axis])/tr.localScale[axis];
    if(plane<=source.bounds.min[axis]||plane>=source.bounds.max[axis])continue;
    if(!cache.TryGetValue(source,out var v))cache[source]=v=source.vertices;
    segments.Clear();
    for(int j=0;j<v.Length;j+=3){
     Vector3 a=v[j],d=v[j+1],c=v[j+2];
     bool A=a[axis]<plane,D=d[axis]<plane,C=c[axis]<plane;
     if(A==D&&A==C)continue;
     if(A==D)(a,c)=(c,a);else if(A==C)(a,d)=(d,a);
     var u=Vector3.Lerp(a,d,(plane-a[axis])/(d[axis]-a[axis]));
     var w=Vector3.Lerp(a,c,(plane-a[axis])/(c[axis]-a[axis]));
     if((w-u).sqrMagnitude>1e-12f)segments.Add((u,w));
    }
    while(segments.Count>0)Fill(tr,axis,lastSigns[axis]);
   }
  }
  mesh.Clear();
  if(indices.Count==0)return;
  mesh.SetVertices(vertices);mesh.SetTriangles(indices,0);mesh.SetUVs(0,uv);mesh.RecalculateNormals();renderer.enabled=true;
 }
 void Fill(Transform tr,int axis,float sign){
  var edge=segments[^1];segments.RemoveAt(segments.Count-1);
  contour.Clear();contour.Add(edge.a);var p=edge.b;
  while((p-edge.a).sqrMagnitude>1e-8f){
   contour.Add(p);bool found=false;
   for(int j=segments.Count-1;j>=0;j--){
    var seg=segments[j];
    if((p-seg.a).sqrMagnitude<1e-8f)p=seg.b;
    else if((p-seg.b).sqrMagnitude<1e-8f)p=seg.a;
    else continue;
    segments.RemoveAt(j);found=true;break;
   }
   if(!found)return;
  }
  for(int j=2;j<contour.Count;j++){
   var a=contour[0];var d=contour[j-1];var c=contour[j];
   float n=Vector3.Cross(d-a,c-a)[axis]*sign;
   if(Mathf.Abs(n)<1e-8f)continue;
   if(n<0)(d,c)=(c,d);
   Add(a,Vector2.right);Add(d,Vector2.up);Add(c,Vector2.zero);
  }
  void Add(Vector3 v,Vector2 tex){
   indices.Add(vertices.Count);vertices.Add(Vector3.Scale(tr.localScale,v)+tr.localPosition);uv.Add(tex);
  }
 }
}
}
