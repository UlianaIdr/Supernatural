Shader "Supernatural/GhostCloth"
{
 Properties {
  _MainTex("Ghost",2D)="white"{}
  _Pose("Time, glide, strike, dissolve",Vector)=(0,0,0,0)
 }
 SubShader {
  Tags { "RenderType"="Opaque" "DisableBatching"="True" }
  Pass {
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   float4 _Pose;
   struct V {float4 pos:POSITION; float2 uv:TEXCOORD0; float3 normal:NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
   struct F {float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float3 data:TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
   F vert(V v){
    UNITY_SETUP_INSTANCE_ID(v);
    F o;
    UNITY_INITIALIZE_OUTPUT(F,o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    // FBX axes: +X is up, -Z is right and -Y is forward.
    float3 p=v.pos.xyz;
    float h=saturate((p.x+.043982)/.051434);
    float side=(-p.z-.001168)/.022547;
    float sleeve=smoothstep(.31,.82,abs(side));
    float hem=1-smoothstep(.08,.72,h);
    float t=_Pose.x;
    float wave=sin(5*t-7*h+side*2);
    float strike=_Pose.z;
    p.z-=.003*hem*wave;
    p.y+=hem*(.0025*sin(4*t-8*h)+.005*_Pose.y);
    p.x+=sleeve*(.0022*sin(t*3.4+side)+.002*strike);
    p.y-=sleeve*(.002*sin(3.4*t+side-1)+.010*strike);
    p.z+=sleeve*side*.006*strike;
    p.x+=_Pose.w*.003*wave;
    o.pos=UnityObjectToClipPos(float4(p,1));
    o.uv=v.uv;
    float3 view=normalize(ObjSpaceViewDir(v.pos));
    o.data=float3(h,side,1-abs(dot(normalize(v.normal),view)));
    return o;
   }
   half4 frag(F i):SV_Target {
    float edge=i.data.x+.07*sin(29*i.data.y+14*i.data.x)+.05*sin(70*i.data.x+16*i.data.y)+.125-1.26*_Pose.w;
    clip(edge);
    half3 tex=tex2D(_MainTex,i.uv).rgb;
    half glow=pow(saturate(i.data.z),3)*.17+.38*saturate(_Pose.z)+.9*_Pose.w;
    return half4(tex*half3(.83,.96,1.08)+half3(.2,.72,1)*(glow*(.17+tex)+.55*_Pose.w*(1-smoothstep(0,.15,edge))),1);
   }
   ENDCG
  }
 }
}
