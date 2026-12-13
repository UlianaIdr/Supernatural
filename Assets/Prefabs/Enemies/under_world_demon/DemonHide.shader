Shader "Supernatural/DemonHide" {
 Properties { _MainTex("Skin",2D)="white"{} _Flash("Flash",Float)=0 }
 SubShader { Tags { "RenderType"="Opaque" }
 Pass {
 Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float _Flash;
 struct V {float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct F {float4 p:SV_POSITION;float2 uv:TEXCOORD0;float3 light:TEXCOORD1;UNITY_VERTEX_OUTPUT_STEREO};
 F vert(V v){
 UNITY_SETUP_INSTANCE_ID(v);
 F o;UNITY_INITIALIZE_OUTPUT(F,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.p=UnityObjectToClipPos(v.p);o.uv=v.uv;
 float3 n=UnityObjectToWorldNormal(v.n);
 float3 view=normalize(WorldSpaceViewDir(v.p));
 float rim=1-saturate(abs(dot(n,view)));
 o.light=float3(.53+.66*saturate(dot(n,normalize(view+float3(-.4,.8,0)))),rim*rim*rim,saturate(n.y));
 return o;
 }
 half4 frag(F i):SV_Target {
 half3 c=tex2D(_MainTex,i.uv).rgb*i.light.x;
 c+=half3(.24,.027,.014)*i.light.y*(.25+i.light.z);
 return half4(lerp(c,half3(2,.035,.01)+c*.6,_Flash),1);
 }
 ENDCG
 }
 }
}
