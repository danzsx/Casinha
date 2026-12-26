Shader "Casinha/Ceu"{
 SubShader{
 Tags{"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline"}
 Cull Off ZWrite Off
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct Out {float4 p:SV_POSITION;float3 dir:TEXCOORD0;};
 Out vert(float4 v:POSITION){
 Out o;o.p=TransformObjectToHClip(v.xyz);o.dir=v.xyz;return o;}
 float hash(float2 p){return frac(sin(dot(p,float2(61.7,201.8)))*4567.538);}
 float ruido(float2 p){
 float2 i=floor(p),f=frac(p);f=f*f*(3.-2.*f);
 return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
 float4 frag(Out i):SV_Target{
 float3 d=normalize(i.dir);float y=max(0,d.y);
 float3 col=lerp(float3(.99,.829,.54),float3(.16,.55,.82),smoothstep(0,.42,pow(y,.83)));
 float l=saturate(dot(d,normalize(float3(-.49,.36,-.7))));
 float2 q=d.xz/(y+.045)*1.5;
 float cloud=ruido(q)*.57+ruido(q*2.27)*.28+ruido(q*4.1)*.15;
 col=lerp(col,float3(1,.939,.8),smoothstep(.53,.74,cloud)*.85*smoothstep(.015,.23,y));
 return float4(col+float3(1,.73,.28)*(.4*pow(l,12)+.5*pow(l,128)+1.2*smoothstep(.997,.998,l)),1);}
 ENDHLSL
 }
 }
}
