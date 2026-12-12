Shader "Supernatural/RiftFlow"
{
 Properties {
  _BaseColor ("Light", Color) = (0.5,0.2,1,1)
  _Part ("0 core, 1 sparks, 2 plasma, 3 filaments, 4 tunnel", Float) = 0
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
   struct Input { float4 vertex:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
   struct Output {
    float4 pos:SV_POSITION;
    float3 coord:TEXCOORD0;
    UNITY_VERTEX_OUTPUT_STEREO
   };
   float _Part;
   half4 _BaseColor;
   Output vert(Input v) {
    UNITY_SETUP_INSTANCE_ID(v);
    Output o;
    UNITY_INITIALIZE_OUTPUT(Output,o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    float3 p = v.vertex.xyz;
    float t = _Time.y;
    if (_Part == 1) {
     float phase = dot(p,float3(5,2,3));
     p.xz += 0.035 * float2(sin(t*1.6+phase),cos(t*1.6+phase));
     p.y -= 0.04*sin(t*2+phase);
    }
    o.coord = p;
    o.pos = UnityObjectToClipPos(float4(p,1));
    return o;
   }
   half4 frag(Output i):SV_Target {
    float3 p = i.coord;
    float t = _Time.y;
    float depth = saturate(p.y / 1.85);
    float2 q = (p.xz - float2(0,1.8)) * float2(1.45,1);
    float a = atan2(q.y,q.x+0.00001);
    float wave = 3*a + 16*depth - 2.4*t;
    float curl = sin(wave + 0.55*sin(5*a-8*depth+t));
    float flow = 0.5+0.5*cos(24*depth-3*t+curl*2+2*a);
    half3 c = _BaseColor.rgb;
    if (_Part == 4)
      c *= (1-depth*0.91)*(0.32+0.48*flow+0.32*curl*curl+0.9*pow(flow,6.0));
    else if (_Part == 3)
      c = (c*(0.62+1.6*flow)+0.38*pow(flow,8.0))*(1-0.8*depth);
    else if (_Part == 2)
      c = c*(1.15+0.45*curl)+0.14*pow(flow,5.0);
    else if (_Part == 1)
      c *= 0.72+0.52*sin(t*3+dot(p,float3(8,3,6)));
    return half4(c,1);
   }
   ENDCG
  }
 }
}
