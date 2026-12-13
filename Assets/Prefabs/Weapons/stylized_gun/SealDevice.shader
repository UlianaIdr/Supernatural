Shader "Supernatural/SealDevice" {
 Properties {
 _MainTex("Artwork",2D)="white"{}
 _Glow("Illuminated trim",2D)="black"{}
 _Finish("Surface",2D)="white"{}
 _Detail("Details",2D)="gray"{}
 }
 SubShader { Tags {"RenderType"="Opaque"}
 Pass {
 Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Glow,_Finish,_Detail;
 struct V {float4 p:POSITION;float3 n:NORMAL;float4 t:TANGENT;float2 uv:TEXCOORD0;float2 uv1:TEXCOORD1;float2 uv2:TEXCOORD2;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct F {float4 p:SV_POSITION;float4 uv:TEXCOORD0;float2 uv2:TEXCOORD1;half3 n:TEXCOORD2;float3 v:TEXCOORD3;half3 t:TEXCOORD4;half3 b:TEXCOORD5;UNITY_VERTEX_OUTPUT_STEREO};
 F vert(V v){
 UNITY_SETUP_INSTANCE_ID(v);F o;UNITY_INITIALIZE_OUTPUT(F,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.p=UnityObjectToClipPos(v.p);o.n=UnityObjectToWorldNormal(v.n);o.v=WorldSpaceViewDir(v.p);
 o.t=UnityObjectToWorldDir(v.t.xyz);o.b=cross(o.n,o.t)*v.t.w*unity_WorldTransformParams.w;
 o.uv=float4(v.uv,v.uv1);o.uv2=v.uv2;return o;
 }
 half4 frag(F i):SV_Target {
 half3 base=tex2D(_MainTex,i.uv.xy).rgb;
 half3 lit=tex2D(_Glow,i.uv.xy).rgb;
 half3 detail=tex2D(_Detail,i.uv2).rgb;
 half3 finish=tex2D(_Finish,i.uv.zw).rgb;
 #ifndef UNITY_COLORSPACE_GAMMA
 detail=LinearToGammaSpace(detail);finish=LinearToGammaSpace(finish);
 #endif
 half2 xy=detail.xy*2-1;
 half3 n=normalize(i.n+xy.x*i.t+xy.y*i.b),v=normalize(i.v),l=normalize(half3(-.4,.85,-.22)+v*.6);
 half spec=pow(saturate(dot(n,normalize(l+v))),lerp(64,9,finish.g));
 half edge=pow(1-saturate(abs(dot(n,v))),3);
 half light=max(lit.r,max(lit.g,lit.b));
 half3 c=base*(.53+.66*saturate(dot(n,l)))+spec*(.08+.22*finish.b);
 return half4(c+half3(.035,.67,1)*(light*(1.2+.11*sin(4*_Time.y))+.09*edge),1);
 }
 ENDCG
 }
 }
}
