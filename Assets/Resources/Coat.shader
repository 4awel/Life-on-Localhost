Shader "Localhost/Coat" {
 SubShader {
 Tags {"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline"}
 Pass {
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 struct V{float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float3 local:TEXCOORD2;half4 color:COLOR;};
 V vert(float3 p:POSITION,float3 n:NORMAL,half4 c:COLOR){V o;o.w=TransformObjectToWorld(p);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(n);o.local=p;o.color=c;return o;}
 float rand(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
 half4 frag(V i):SV_Target{
 float3 n=normalize(i.n),v=normalize(_WorldSpaceCameraPos-i.w);
 float3 p=i.local;
 float2 uv=float2(p.x+p.z*.67+.12*sin(14*p.y),p.y+.36*p.z);
 float grain=rand(floor(uv*float2(1300,290)))-.5;
 float rim=pow(1-saturate(dot(n,v)),3);
 float3 l=normalize(float3(-.44,.85,.39));
 float3 base=i.color.rgb*(1+.29*grain);
 float lit=.56+.25*dot(n,l)+.18*saturate(n.y);
 float3 color=base*lit+rim*(.07+.17*saturate(n.y))*float3(1,.74,.47);
 return half4(color,1);
 }
 ENDHLSL
 }
 }
}
