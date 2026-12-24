using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
namespace BuildLens {
public static class Generate {
 const string Base="Assets/BuildLens/";
 const string Scene=Base+"Scenes/Courtyard.unity";
 static T Store<T>(T item,string path) where T:UnityEngine.Object{
  string full=Base+path;
  T old=AssetDatabase.LoadAssetAtPath<T>(full);
  if(old){EditorUtility.CopySerialized(item,old);EditorUtility.SetDirty(old);return old;}
  AssetDatabase.CreateAsset(item,full);return item;
 }
 static Transform Child(Transform parent,string name){
  var tr=parent?parent.Find(name):null;
  if(!tr){tr=new GameObject(name).transform;tr.SetParent(parent,false);}
  return tr;
 }
 static Material Finish(string name,string hex){
  var m=new Material(Shader.Find("BuildLens/Architectural")){name=name};
  ColorUtility.TryParseHtmlString("#"+hex,out var color);
  if(name=="Glass"){color.a=.29f;m.SetFloat("_Z",0);m.renderQueue=3000;}
  m.color=color;
  m.SetFloat("_Metal",name=="Metal"?.75f:0);
  m.SetFloat("_Rough",name=="Metal"||name=="Water"||name=="Glass"?.21f:name=="Marble"?.31f:.72f);
  m.SetFloat("_Emission",name=="Light"?1:0);
  var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(Base+"Art/"+name+".png");
  if(tex)m.SetTexture("_Map",tex);
  return Store(m,"Materials/"+name+".mat");
 }
 static void Pipeline(){
  var r=AssetDatabase.LoadAssetAtPath<UniversalRendererData>(Base+"ScriptableObjects/Forward.asset");
  if(!r){
   r=ScriptableObject.CreateInstance<UniversalRendererData>();
   r.name="Forward";AssetDatabase.CreateAsset(r,Base+"ScriptableObjects/Forward.asset");
  }
  var u=UniversalRenderPipelineAsset.Create(r);
  u.name="CourtyardURP";u.supportsHDR=false;u.shadowDistance=64;
  u.mainLightShadowmapResolution=2048;u.msaaSampleCount=2;u.shadowCascadeCount=1;
  u.shadowDepthBias=.36f;u.shadowNormalBias=.35f;
  var asset=Store(u,"ScriptableObjects/CourtyardURP.asset");
  GraphicsSettings.defaultRenderPipeline=asset;
  QualitySettings.renderPipeline=asset;
  PlayerSettings.productName="BuildLens";PlayerSettings.companyName="BuildLens";
  PlayerSettings.WebGL.template="PROJECT:BuildLens";
  PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
  PlayerSettings.WebGL.decompressionFallback=false;
  PlayerSettings.runInBackground=false;
 }
 static void CreateMesh(Transform root,string cat,int level,int room,string mat,Vector3[] vertices,int id){
  var floor=level>=0&&cat!="Electrical"&&cat!="Plumbing"&&cat!="ExteriorLighting"?Child(root,level==0?"GroundFloor":"FirstFloor"):root;
  var parent=Child(floor,cat);
  string name=cat+"_"+mat+"_"+id;
  var tr=Child(parent,name);
  var mesh=new Mesh{name=name};
  if(vertices.Length>65000)mesh.indexFormat=IndexFormat.UInt32;
  var uv=new Vector2[vertices.Length];var tri=new int[vertices.Length];
  for(int i=0;i<tri.Length;i++){tri[i]=i;uv[i]=i%3==0?Vector2.right:i%3==1?Vector2.up:Vector2.zero;}
  mesh.vertices=vertices;mesh.triangles=tri;mesh.uv=uv;mesh.RecalculateNormals();mesh.RecalculateBounds();
  mesh=Store(mesh,"Models/Parts/"+id+".asset");
  tr.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
  var p=tr.gameObject.AddComponent<Surface>();p.level=level;p.room=room;p.finish=mat;p.category=cat;
  p.mesh=tr.gameObject.AddComponent<MeshRenderer>();
  p.mesh.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(Base+"Materials/"+mat+".mat");
  p.hit=tr.gameObject.AddComponent<MeshCollider>();p.hit.sharedMesh=mesh;
  if(cat=="Landscaping"&&mat!="Cement"&&mat!="Leaf"||cat=="ExteriorLighting"||cat=="Furniture"&&vertices.Length<200){
   var group=tr.gameObject.AddComponent<LODGroup>();
   group.SetLODs(new[]{new LOD(.011f,new Renderer[]{p.mesh})});group.RecalculateBounds();
  }
 }
 static void Model(Transform root,HouseDefinition def){
  var palette=new Dictionary<string,Material>();
  if(!AssetDatabase.IsValidFolder(Base+"Models/Parts"))AssetDatabase.CreateFolder(Base+"Models","Parts");
  string custom=Base+"Models/Replacement.bytes";
  using var reader=new BinaryReader(File.OpenRead(File.Exists(custom)?custom:Base+"Models/Courtyard.bytes"));
  int id=0;
  while(reader.BaseStream.Position<reader.BaseStream.Length){
   string header="";char ch;
   while((ch=(char)reader.ReadByte())!='\n')header+=ch;
   var h=header.Split(',');
   if(!palette.ContainsKey(h[3]))palette.Add(h[3],Finish(h[3],h[4]));
   var vertices=new Vector3[int.Parse(h[5])*3];
   for(int i=0;i<vertices.Length;i++)vertices[i]=new(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
   CreateMesh(root,h[0],int.Parse(h[1]),int.Parse(h[2]),h[3],vertices,id++);
  }
  foreach(string entry in new[]{"Brick:B65B40","Concrete:F8F6EF","Cement:B9B5AC","Metal:24292D","Oak:BE8955","Walnut:754931","Marble:F1ECE3","Tile:D8D1C4","Glass:7BABBB","Clay:A75235"}){
   var pair=entry.Split(':');
   if(!palette.ContainsKey(pair[0]))palette[pair[0]]=Finish(pair[0],pair[1]);
  }
  def.palette=new List<Material>(palette.Values).ToArray();
 }
 static void CanvasFor(BuildingManager b){
  var canvas=new GameObject("Dimensions",typeof(Canvas)).GetComponent<Canvas>();
  canvas.renderMode=RenderMode.ScreenSpaceOverlay;
  b.measure=canvas.gameObject.AddComponent<MeasurementManager>();
  var line=new GameObject("Dimension",typeof(Image)).GetComponent<Image>();line.transform.SetParent(canvas.transform,false);
  line.color=new Color(.88f,.02f,0);b.measure.line=line.rectTransform;
  var text=new GameObject("Distance",typeof(Text)).GetComponent<Text>();text.transform.SetParent(canvas.transform,false);
  text.alignment=TextAnchor.MiddleCenter;text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
  text.fontSize=21;text.color=Color.white;text.rectTransform.sizeDelta=new(190,48);
  text.gameObject.AddComponent<Outline>().effectColor=Color.black;b.measure.label=text;
  line.gameObject.SetActive(false);text.gameObject.SetActive(false);
 }
 [MenuItem("Tools/BuildLens/Generate Complete Project")]
 public static void All(){
  if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  Pipeline();
  var b=new GameObject("BuildLens").AddComponent<BuildingManager>();
  b.ui=b.gameObject.AddComponent<UIManager>();b.ui.b=b;
  b.background=new GameObject("Camera feed").AddComponent<CameraFeed>();
  b.background.feedMaterial=Store(new Material(Shader.Find("BuildLens/Camera")){name="Feed"},"Materials/Feed.mat");
  b.anchor=Child(null,"Tracking");b.user=Child(b.anchor,"Manipulation");b.root=Child(b.user,"BuildingRoot");
  var def=ScriptableObject.CreateInstance<HouseDefinition>();def.name="House01";
  def.plan=JsonUtility.FromJson<Layout>(File.ReadAllText(Base+"Models/Plan.json"));
  Model(b.root,def);b.definition=Store(def,"ScriptableObjects/House01.asset");
  PrefabUtility.SaveAsPrefabAssetAndConnect(b.root.gameObject,Base+"Prefabs/BuildingRoot.prefab",InteractionMode.AutomatedAction);
  b.cam=new GameObject("Main Camera").AddComponent<Camera>();b.cam.tag="MainCamera";
  b.cam.clearFlags=CameraClearFlags.SolidColor;b.cam.nearClipPlane=.055f;b.cam.farClipPlane=175;
  b.cam.allowHDR=false;b.cam.backgroundColor=new Color(.92f,.92f,.91f);
  new OrbitCamera().Show(b.cam,1);
  b.sun=new GameObject("Solar").AddComponent<Light>();b.sun.type=LightType.Directional;
  b.sun.shadows=LightShadows.Hard;b.sun.transform.eulerAngles=new(48,24,0);RenderSettings.sun=b.sun;
  CanvasFor(b);
  EditorSceneManager.SaveScene(scene,Scene);
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true)};
  AssetDatabase.SaveAssets();
  Debug.Log("BuildLens generated "+b.root.GetComponentsInChildren<Surface>().Length+" surfaces");
 }
 public static void Build(){All();Web();}
 [MenuItem("Tools/BuildLens/Build WebGL")]
 public static void Web(){
  var result=BuildPipeline.BuildPlayer(new[]{Scene},Path.GetFullPath("../WebGL"),BuildTarget.WebGL,BuildOptions.None);
  if(result.summary.result!=BuildResult.Succeeded)throw new Exception(result.summary.result.ToString());
 }
}
}
