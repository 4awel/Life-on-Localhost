Shader "Localhost/Contact" {
 Properties { _Color("Color", Color)=(0,0,0,1) }
 SubShader {
 Tags {"Queue"="Transparent" "RenderType"="Transparent"}
 Pass {
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V{float4 p:SV_POSITION;float2 xy:TEXCOORD0;};
 V vert(float3 p:POSITION){V o;o.p=TransformObjectToHClip(p);o.xy=2*p.xy;return o;}
 half4 _Color;
 half4 frag(V i):SV_Target{
 float k=saturate(1-dot(i.xy,i.xy));return half4(.022,.012,.008,k*k*_Color.a);
 }
 ENDHLSL
 }
 }
}
