Shader "BuildLens/Architectural" {
 Properties {
  _Color ("Albedo",Color)=(1,1,1,1)
  _Map ("Grain",2D)="white"{}
  _Metal ("Metalness",Float)=0
  _Rough ("Roughness",Float)=.6
  _Emission ("Luminaire",Float)=0
  _Opacity ("Coverage",Float)=1
  _Focus ("Selection",Float)=0
  _Z ("Depth",Float)=1
 }
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
  HLSLINCLUDE
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
  TEXTURE2D(_Map); SAMPLER(sampler_Map);
  CBUFFER_START(UnityPerMaterial)
  float4 _Color;
  float _Metal,_Rough,_Emission,_Opacity,_Focus,_Z;
  CBUFFER_END
  float4x4 _ToHouse;
  float3 _Cuts,_Signs;
  float _Grid,_Inside,_Day;
  struct A { float4 vertex:POSITION; float3 n:NORMAL;float2 uv:TEXCOORD0; };
  struct V { float4 pos:SV_POSITION; float3 ws:TEXCOORD0;float3 normal:TEXCOORD1; float3 os:TEXCOORD2; float2 uv:TEXCOORD3; };
  V vert(A a) {
    V o;
    o.ws=TransformObjectToWorld(a.vertex.xyz);
    o.pos=TransformWorldToHClip(o.ws);
    o.normal=TransformObjectToWorldNormal(a.n);
    o.os=a.vertex.xyz;
    o.uv=a.uv;return o;
  }
  void section(V i) {
    float3 local=mul(_ToHouse,float4(i.ws,1)).xyz;
    clip((_Cuts-local)*_Signs+.0001);
    if(_Opacity<.999)clip(_Opacity-frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837)))));
  }
  ENDHLSL
  Pass {
   Name "House"
   Tags {"LightMode"="UniversalForward"}
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite [_Z]
   Cull Back
   HLSLPROGRAM
   #pragma target 3.0
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
   half4 frag(V i):SV_Target {
    section(i);
    float3 n=normalize(i.normal);
    float3 eye=GetWorldSpaceNormalizeViewDir(i.ws);
    float3 axis=abs(normalize(mul((float3x3)_ToHouse,n)));
    float2 uv=axis.y>max(axis.x,axis.z)?i.os.xz:(axis.x>axis.z?i.os.zy:i.os.xy);
    float3 albedo=_Color.rgb*SAMPLE_TEXTURE2D(_Map,sampler_Map,uv*.62).rgb*1.12;
    Light l=GetMainLight(TransformWorldToShadowCoord(i.ws));
    float nl=saturate(dot(n,l.direction));
    float nv=max(.04,saturate(dot(n,eye)));
    float3 h=SafeNormalize(eye+l.direction);
    float nh=saturate(dot(n,h));
    float3 F0=lerp(.04.xxx,albedo,_Metal);
    float3 F=F0+(1-F0)*pow(1-saturate(dot(h,eye)),5);
    float a=max(.045,_Rough*_Rough);
    float d=nh*nh*(a*a-1)+1;
    float D=a*a/(3.14159*d*d+.0001);
    float k=(_Rough+1)*(_Rough+1)*.125;
    float G=1/(4*(nl*(1-k)+k)*(nv*(1-k)+k)+.001);
    float3 lit=(albedo*(1-.72*_Metal)+min(.5.xxx,F*D*G))*l.color*nl*l.shadowAttenuation;
    float3 home=mul((float3x3)_ToHouse,n);
    float hemi=normalize(home).y*.13+.52;
    float3 local=mul(_ToHouse,float4(i.ws,1)).xyz;
    float inside=saturate(min(8.4-abs(local.x),5.6-abs(local.z))*2)*saturate(6.54-local.y);
    float3 ambient=lerp(float3(.16,.22,.38),float3(.97,.99,1),_Day)*hemi;
    ambient+=_Inside*inside*float3(.44,.31,.16);
    float3 c=albedo*ambient+lit+_Emission*(_Inside+.14)*float3(1,.74,.39);
    float alpha=_Color.a;
    if(_Z<.5){
      float edge=pow(1-nv,3);
      c=lerp(float3(.47,.65,.75)*(.38+.62*_Day),1,edge);
      alpha+=edge*.46;
    }
    if(_Grid>.5){
      float3 b=float3(i.uv,1-i.uv.x-i.uv.y);
      float3 stroke=smoothstep(0,fwidth(b)*1.35,b);
      clip(.62-min(stroke.x,min(stroke.y,stroke.z)));
      c=lerp(.06.xxx,albedo,.18);
    }
    c=lerp(c,float3(1,.2,.05),_Focus*.42);
    return half4(c,alpha);
   }
   ENDHLSL
  }
  Pass {
   Name "ShadowCaster"
   Tags {"LightMode"="ShadowCaster"}
   ColorMask 0
   ZWrite On
   HLSLPROGRAM
   #pragma vertex cast
   #pragma fragment depth
   float3 _LightDirection;
   V cast(A a){
     V o=vert(a);
     o.pos=TransformWorldToHClip(ApplyShadowBias(o.ws,o.normal,_LightDirection));
     return o;
   }
   half4 depth(V i):SV_Target{section(i);clip(_Z-.5);return 0;}
   ENDHLSL
  }
 }
}
