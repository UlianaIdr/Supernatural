Shader "Supernatural/RelicSurface" {
 Properties { _MainTex("Artwork",2D)="white"{} _Color("Tint",Color)=(1,1,1,1) _Gloss("Gloss",Float)=.1 }
 SubShader { Tags {"RenderType"="Opaque"}
 Pass {
 Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 sampler2D _MainTex;half4 _Color;half _Gloss;
 struct V {float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct F {float4 p:SV_POSITION;float2 uv:TEXCOORD0;float3 n:TEXCOORD1;float3 v:TEXCOORD2;UNITY_VERTEX_OUTPUT_STEREO};
 F vert(V v){
 UNITY_SETUP_INSTANCE_ID(v);F o;UNITY_INITIALIZE_OUTPUT(F,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.p=UnityObjectToClipPos(v.p);o.n=UnityObjectToWorldNormal(v.n);o.v=WorldSpaceViewDir(v.p);o.uv=v.uv;return o;
 }
 half4 frag(F i):SV_Target {
 float3 n=normalize(i.n),v=normalize(i.v),l=normalize(float3(-.5,.9,.3)+v*.6);
 half3 c=tex2D(_MainTex,i.uv).rgb*_Color.rgb;
 float spec=pow(saturate(dot(n,normalize(l+v))),32)+.33*pow(1-abs(dot(n,v)),4);
 return half4(c*(.48+.68*saturate(dot(n,l)))+_Gloss*spec,1);
 }
 ENDCG
 }
 }
}
