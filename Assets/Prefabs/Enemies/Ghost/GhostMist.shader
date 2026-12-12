Shader "Supernatural/GhostMist"
{
 Properties { _Age("Age",Range(0,1))=0 }
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True" }
  Pass {
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite Off
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #include "UnityCG.cginc"
   float _Age;
   struct V {float4 pos:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
   struct F {float4 pos:SV_POSITION; float2 p:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
   F vert(V v){
    UNITY_SETUP_INSTANCE_ID(v);
    F o;
    UNITY_INITIALIZE_OUTPUT(F,o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    float3 center=UnityObjectToViewPos(float3(0,0,0));
    center.xy+=v.pos.xy*(.54+.42*_Age);
    center.y+=.14*_Age;
    o.pos=mul(UNITY_MATRIX_P,float4(center,1));
    o.p=v.pos.xy*2;
    return o;
   }
   float hash(float2 p){
    float3 q=frac(p.xyx*float3(.1031,.103,.0973));
    q+=dot(q,q.yzx+33.33);
    return frac((q.x+q.y)*q.z);
   }
   float noise(float2 p){
    float2 a=floor(p),b=frac(p);
    b=b*b*(3-2*b);
    return lerp(lerp(hash(a),hash(a+float2(1,0)),b.x),
                lerp(hash(a+float2(0,1)),hash(a+1),b.x),b.y);
   }
   half4 frag(F i):SV_Target {
    float2 p=i.p;
    float2 q=p*3-float2(0,_Age*1.6);
    float n=noise(q+noise(q*1.8+_Age))*.7+.3*noise(q*4-_Age);
    float cloud=1-smoothstep(.08,.98,length(p)+.52*(.55-n));
    float fade=smoothstep(0,.12,_Age)*(1-smoothstep(.14,1,_Age));
    return half4(lerp(half3(.32,.54,.67),half3(.83,.95,1),n),cloud*fade*n*.89);
   }
   ENDCG
  }
 }
}
