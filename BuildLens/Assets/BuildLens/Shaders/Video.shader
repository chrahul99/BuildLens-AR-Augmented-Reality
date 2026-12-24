Shader "BuildLens/Camera" {
 Properties { _MainTex("Frame",2D)="black"{} }
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Background" }
  Pass {
   Cull Off ZTest Always ZWrite Off
   HLSLPROGRAM
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #pragma vertex vert
   #pragma fragment frag
   TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
   float4 _Crop;
   struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
   V vert(float3 p:POSITION){
    V o;o.pos=float4(p.xy,0,1);
    o.uv=.5+p.xy*_Crop.xy*float2(.5,-.5);
    return o;
   }
   half4 frag(V i):SV_Target{return SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);}
   ENDHLSL
  }
 }
}
