Shader "Supernatural/RelicLight" {
 Properties { _Mode("0 Flame, 1 Water, 2 Beam",Float)=0 }
 SubShader {
 Tags {"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
 Pass {
 Blend One OneMinusSrcAlpha
 Cull Off ZWrite Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 float _Mode;
 struct V {float4 p:POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct F {float4 p:SV_POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
 F vert(V v){
 UNITY_SETUP_INSTANCE_ID(v);F o;UNITY_INITIALIZE_OUTPUT(F,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.p=UnityObjectToClipPos(v.p);o.color=v.color;o.uv=v.uv;return o;
 }
 half4 frag(F i):SV_Target {
 float2 p=i.uv*2-1;
 if(_Mode>2.5){
 float u=i.uv.x;
 float a=u*38-_Time.y*29;
 float ripple=.12*sin(a)+.11*sin(1.7*a+4*p.y);
 float d=abs(p.y+ripple);
 float mask=(1-smoothstep(.68,.94,d))*(1-smoothstep(.76,1,u));
 float glint=pow(saturate(1-abs(d-.59)*4),3);
 float fold=.5+.5*sin(a*.7+8*p.y+sin(2*a));
 float opacity=(.38+.24*fold)*mask;
 return half4(half3(.1,.55,.72)*opacity+half3(.72,.93,1)*mask*(glint*.64+.22*pow(fold,6)),opacity);
 }
 if(_Mode>1.5){
 float d=abs(p.y);
 float glow=exp2(-5.4*d)*(.85+.12*sin(15*_Time.y-9*p.x));
 float core=1-smoothstep(.009,.05,d);
 float endFade=1-smoothstep(.94,1,i.uv.x);
 return half4((half3(1,.54,.11)*glow+half3(1,.97,.76)*core)*endFade,0);
 }
 float r=dot(p,p);
 if(_Mode>.5){
 clip(.99-r);
 float3 n=float3(p,sqrt(saturate(1-r)));
 float glint=pow(saturate(dot(n,float3(-.44,.55,.71))),26);
 float rim=pow(1-n.z,2);
 float a=(.34+.5*rim)*(1-smoothstep(.85,1,r));
 return half4(a*half3(.21,.62,.79)+(.89*glint+.65*rim)*half3(.76,.97,1),a);
 }
 float t=_Time.y*6;
 float swirl=sin(8*p.x+sin(11*p.y+t)+t)+.5*sin(16*p.y-2*t+3*p.x);
 float k=saturate(1-r*1.35+.14*swirl)*(1-smoothstep(.52,1,r));
 float a=k*k*i.color.a;
 return half4(i.color.rgb*a*1.65,a*.68);
 }
 ENDCG
 }
 }
}
