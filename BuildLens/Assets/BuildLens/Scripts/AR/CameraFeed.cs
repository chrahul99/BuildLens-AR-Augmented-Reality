using UnityEngine;
using System.Runtime.InteropServices;
namespace BuildLens {
public class CameraFeed:MonoBehaviour {
 public Material feedMaterial;
 #if UNITY_WEBGL && !UNITY_EDITOR
 [DllImport("__Internal")] static extern int BL_Size();
 [DllImport("__Internal")] static extern void BL_Frame(int texture);
 Texture2D frame;
 int texture;
 MeshRenderer display;
 Material instance;
 Mesh quad;
 void Awake(){
  display=gameObject.AddComponent<MeshRenderer>();
  display.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  instance=new Material(feedMaterial);
  display.sharedMaterial=instance;display.enabled=false;
  quad=new Mesh{name="Video surface"};
  quad.vertices=new[]{new Vector3(-1,-1),new Vector3(1,-1),new Vector3(1,1),new Vector3(-1,1)};
  quad.triangles=new[]{0,1,2,0,2,3};quad.bounds=new Bounds(Vector3.zero,Vector3.one*300);
  gameObject.AddComponent<MeshFilter>().sharedMesh=quad;
 }
 void Release(){if(frame){Destroy(frame);frame=null;}}
 public void Draw(bool active){
  int size=active?BL_Size():0;
  display.enabled=size>0;
  if(size<=0){Release();return;}
  int width=size>>16,height=size&65535;
  if(frame==null||width!=frame.width||height!=frame.height){
   Release();frame=new Texture2D(width,height,TextureFormat.RGBA32,false);
   frame.wrapMode=TextureWrapMode.Clamp;frame.Apply(false,true);
   texture=frame.GetNativeTexturePtr().ToInt32();instance.mainTexture=frame;
  }
  float scale=Mathf.Max(Screen.width/(float)width,Screen.height/(float)height);
  instance.SetVector("_Crop",new Vector4(Screen.width/(width*scale),Screen.height/(height*scale),0,0));
  BL_Frame(texture);
 }
 void OnDestroy(){Release();Destroy(instance);Destroy(quad);}
 #else
 public void Draw(bool active){}
 #endif
}
}
