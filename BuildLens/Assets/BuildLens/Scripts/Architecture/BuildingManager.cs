using UnityEngine;
namespace BuildLens {
public class BuildingManager:MonoBehaviour {
 public Camera cam;
 public CameraFeed background;
 public Light sun;
 public HouseDefinition definition;
 public Transform anchor,user,root;
 public MeasurementManager measure;
 public UIManager ui;
 public Surface[] parts;
 public readonly ConstructionManager build=new();
 public readonly ARTrackingManager ar=new();
 public readonly FloorManager floors=new();
 public readonly MaterialManager materials=new();
 public readonly SunlightManager solar=new();
 public readonly SectionCutManager cut=new();
 public readonly OrbitCamera orbit=new();
 public readonly SelectionManager selection=new();
 public readonly WalkthroughManager walk=new();
 public bool measuring;
 public bool dirty=true;
 public Layout plan=>definition.plan;
 float[] alpha;
 MaterialPropertyBlock block;
 float report,lastTime;
 int frames;
 bool snap=true;
 SectionCaps profiles;
 void OnDestroy(){profiles?.Dispose();}
 void Awake(){
  parts=root.GetComponentsInChildren<Surface>(true);
  profiles=new SectionCaps(this);materials.Reset(parts);alpha=new float[parts.Length];
  block=new();Application.targetFrameRate=60;
  if(Application.isMobilePlatform&&UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset mobile){
   mobile.mainLightShadowmapResolution=1024;
  }
  lastTime=Time.realtimeSinceStartup;
  #if UNITY_WEBGL && !UNITY_EDITOR
  WebGLInput.captureAllKeyboardInput=false;
  #endif
 }
 public void ResetView(){orbit.Reset();ar.Reset();snap=true;}
 void LateUpdate(){
  float dt=Time.unscaledDeltaTime,t=1-Mathf.Exp(-12*dt);
  bool tracking=ar.requested&&!walk.active;
  if(background)background.Draw(tracking);
  root.gameObject.SetActive(!tracking||ar.found);
  cam.ResetProjectionMatrix();
  if(tracking){
   cam.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
   cam.orthographic=false;cam.fieldOfView=Mathf.Clamp(ar.fov,5,130);
   ar.Apply(anchor,user);
  }else{
   anchor.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
   user.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);user.localScale=Vector3.one;
   if(walk.active)walk.Tick(cam,plan,GestureManager.Keys(),dt);
   else {orbit.explode=floors.spread;orbit.Show(cam,snap?1:t);}
  }
  float daylight=solar.Tick(sun,root,t);
  cam.backgroundColor=tracking?Color.clear:Color.Lerp(new Color(.095f,.124f,.18f),new Color(.915f,.917f,.906f),daylight);
  if(!tracking||ar.found)build.Tick(dt);
  cut.Tick(root,t);
  Shader.SetGlobalFloat("_Grid",floors.wire?1:0);
  float old=floors.spread;floors.spread=Mathf.Lerp(old,floors.gap,t);
  if(Mathf.Abs(floors.spread-floors.gap)<.001f)floors.spread=floors.gap;
  bool update=dirty||old!=floors.spread||build.rate!=0||snap;
  if(update)Refresh(t);
  profiles.Tick(this,update);
  measure.Show(cam,measuring);
  snap=false;
  frames++;float now=Time.realtimeSinceStartup;
  if(now-lastTime>=2){
   ui.Notify("fps|"+Mathf.RoundToInt(frames/(now-lastTime)));lastTime=now;frames=0;
  }
  report+=dt;if(report>.13f){report=0;ui.Status();}
 }
 public void Refresh(float t){
  dirty=build.rate!=0;
  for(int i=0;i<parts.Length;i++){
   var p=parts[i];var tr=p.transform;
   float vis=floors.Opacity(p);
   alpha[i]=Mathf.Lerp(alpha[i],vis,snap?1:t);
   if(Mathf.Abs(alpha[i]-vis)<.009f)alpha[i]=vis;else dirty=true;
   var k=build.Stage(p.Stage);
   bool show=k>.002f&&alpha[i]>.005f;
   if(p.gameObject.activeSelf!=show)p.gameObject.SetActive(show);
   if(!show)continue;
   float offset=(p.category=="Roof"?2:p.level==1?1:0)*floors.spread;
   if(p.Stage==6)offset+=2.5f*(1-k);
   else if(p.level==1)offset+=3.25f*(1-k);
   tr.localPosition=Vector3.up*offset;
   tr.localScale=new Vector3(1,p.Stage==6?1:k,1);
   var mat=definition.Finish(materials.state.choices[i]);
   if(mat!=null)p.mesh.sharedMaterial=mat;
   block.Clear();block.SetFloat("_Opacity",alpha[i]);
   bool focused=selection.selected==p||selection.selected==null&&selection.room>=0&&p.room==selection.room||floors.highlight==p.category;
   block.SetFloat("_Focus",focused?1:0);
   string tint=materials.state.colors[i];
   if(!string.IsNullOrEmpty(tint)&&ColorUtility.TryParseHtmlString(tint,out var col)){
    col.a=mat.color.a;block.SetColor("_Color",col);
   }
   p.mesh.SetPropertyBlock(block);
  }
 }
}
}
