Shader "Localhost/Sky" {
 Properties { _Night ("Night",Float)=1 _Rain ("Rain",Float)=0 }
 SubShader {
 Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
 Cull Off ZWrite Off
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct Attr {float3 p:POSITION;};
 struct Vary {float4 p:SV_POSITION; float3 ray:TEXCOORD0;};
 Vary vert(Attr v){Vary o;o.p=TransformObjectToHClip(v.p);o.ray=v.p;return o;}
 float _Night,_Rain;
 float hash(float2 p){return frac(sin(dot(p,float2(41.8,29.3)))*14578.23);}
 float noise(float2 p){
 float2 n=floor(p),f=frac(p);f=f*f*(3-2*f);
 return lerp(lerp(hash(n),hash(n+float2(1,0)),f.x),lerp(hash(n+float2(0,1)),hash(n+1),f.x),f.y);}
 half4 frag(Vary v):SV_Target{
 float3 d=normalize(v.ray);
 float t=saturate(d.y*2.35);
 float3 sky=lerp(lerp(float3(1,.54,.27),float3(.12,.36,.78),sqrt(t)),lerp(float3(.29,.094,.17),float3(.009,.014,.064),sqrt(t)),_Night);
 float2 p=d.xz/max(.06,d.y)*1.6+_Time.y*.012;
 float n=noise(p)*.54+noise(p*2)*.28+noise(p*5)*.18;
 float dist=length(d-normalize(float3(.32,.23,1)));
 sky+=float3(1,.77,.53)*(.23*exp(-dist*6)+1-smoothstep(.037,.04,dist));
 sky+=_Night*step(.997,hash(floor(d.xy*470)))*t*.55;
 sky=lerp(sky,lerp(float3(.92,.76,.62),float3(.066,.06,.12),_Night),smoothstep(.42,.85,n)*(.63+_Rain*.31)*t);
 return half4(lerp(sky,sky*.48+float3(.032,.04,.05),_Rain),1);
 }
 ENDHLSL
 }
 }
}
