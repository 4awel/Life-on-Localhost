Shader "Localhost/Glass" {
 Properties { _Wet("Storm",Float)=0 }
 SubShader {
 Tags {"Queue"="Transparent" "RenderType"="Transparent"}
 Pass {
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V{float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;};
 V vert(float3 p:POSITION,float3 n:NORMAL){V o;o.w=TransformObjectToWorld(p);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(n);return o;}
 float _Wet;
 half4 frag(V i):SV_Target{
 float3 d=normalize(_WorldSpaceCameraPos-i.w);
 float f=pow(1-abs(dot(normalize(i.n),d)),3);
 float u=i.w.x+i.w.z*.8-i.w.y*.39+d.x*.6;
 float stripe=1-smoothstep(.03,.13,abs(frac(u*.47)-.48));
 float2 uv=float2((i.w.x+i.w.z)*38,i.w.y*9);
 float r=frac(sin(dot(floor(uv.x),33.21))*393.13);
 uv.y+=_Time.y*(.23+1.6*r)+r*15;
 float drop=(1-smoothstep(.05,.2,length((frac(uv)-.5)*float2(1,3))))*_Wet;
 return half4(.56,.82,.96,.045+f*.23+stripe*.046+drop*.5);
 }
 ENDHLSL
 }
 }
}
