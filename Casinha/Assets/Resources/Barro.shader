Shader "Casinha/Barro" {
 Properties { _Contato ("Contato",2D)="black"{}  _Finish ("Finish",Float)=0 _BaseColor ("Color",Color)=(1,1,1,1) _Cutoff("cutoff",Float)=0 _Cull("Cull",Float)=0 }
 SubShader{
 Tags{"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline"}
 Pass{
 Tags{"LightMode"="UniversalForward"}
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #pragma multi_compile_fog
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 struct V {float4 p:POSITION; float3 n:NORMAL; float4 c:COLOR;};
 struct F {float4 p:SV_POSITION; float3 n:TEXCOORD0; float3 w:TEXCOORD1; half4 c:COLOR; float fog:TEXCOORD2;};
 F vert(V i){F o; o.w=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(i.n);o.c=i.c;o.fog=ComputeFogFactor(o.p.z);return o;}
 TEXTURE2D(_Contato); SAMPLER(sampler_Contato);
 float _Finish;
 float4 _Lamps[8];int _LampCount;
 float patina(float3 w,float3 n,float material){
 float3 q=abs(n);
 float2 t=q.y>.68?w.xz:float2(q.x>q.z?w.z:w.x,w.y);
 float k=fmod(material,4);
 float freq=1.6+k*.7;
 float2 uv=t*freq;
 float mottling=sin(t.x*7+cos(t.y*11))*sin(t.y*23+cos(t.x*37));
 float detail=1+.025*mottling;
 if(material<0.5)return detail;
 if(material<4.5)return detail+.026*sin(freq*t.x*6)*mottling;
 if(material<8.5) {
 float z=t.y*85+3*sin(uv.x*3+t.y*6)+sin(t.x*21);
 return detail+.05*sin(z)+.04*cos(3*z)*sin(uv.x)-.12*step(.98,frac(uv.y*2));}
 float2 p=frac(uv)-.5;
 float seam=1-smoothstep(.471,.493,max(abs(p.x),abs(p.y)));
 if(material<12.5)return lerp(.71,detail+.06*sin(dot(floor(uv),float2(73,32))),seam);
 if(material<16.5){
 float petals=length(abs(p)-.224);
 return lerp(.61,detail-.31*(1-smoothstep(.128+k*.014,.16+k*.014,petals))-.14*step(.37,length(p)),seam);}
 if(material<20.5)return detail-.09*pow(abs(sin(uv.x+uv.y*1.7+sin(t.x*6)+.15*mottling)),16);
 return detail+.048*sin(t.x*141)*cos(t.y*197)+.06*cos(t.y*freq*8);
 }
 half4 frag(F i):SV_Target{
 float3 n=normalize(i.n); if(dot(n,GetWorldSpaceViewDir(i.w))<0)n=-n;
 Light sun=GetMainLight(TransformWorldToShadowCoord(i.w));
 float l=saturate(dot(n,sun.direction))*sun.shadowAttenuation;
 float view=saturate(dot(n,normalize(GetWorldSpaceViewDir(i.w))));
 float grain=frac(52.982*frac(dot(i.p.xy,float2(.06711,.00584))));
 float3 glow=0;
 [loop]for(int j=0;j<_LampCount;j++){
 float3 d=_Lamps[j].xyz-i.w;float dist=dot(d,d);
 glow+=float3(1,.53,.21)*saturate(1-dist/11)*(.21+.8*saturate(dot(d,n)*rsqrt(.001+dist)))/(.44+dist);}
 float3 hemi=lerp(float3(.46,.336,.245),float3(.397,.498,.63),n.y*.5+.5);
 float ground=lerp(.8,1,smoothstep(0,.52,abs(i.w.y)));
 float floorId=clamp(round(i.w.y/3),0,3);
 float4 shadow=SAMPLE_TEXTURE2D(_Contato,sampler_Contato,i.w.xz*(12.0/512)+.5);
 float ao=shadow[(int)floorId]*saturate(1-abs(i.w.y-3*floorId)*2.1);
 float3 light=hemi*ground*(1-ao*.69)+l*sun.color*.84+glow;
 float3 col=i.c.rgb*light*(.961+.057*grain);
 col*=patina(i.w,n,_Finish);
 col+=float3(.038,.029,.017)*pow(1-view,3)*l;
 col=lerp(col,col*float3(1.05,.977,.885),.38);
 return half4(MixFog(col,i.fog),1);}
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}
