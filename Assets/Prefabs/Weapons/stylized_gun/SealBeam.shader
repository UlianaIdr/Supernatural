Shader "Supernatural/SealBeam" {
 Properties { _Power("Active",Range(0,1))=0 }
 SubShader { Tags {"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
 Pass {
 Blend One OneMinusSrcAlpha
 Cull Off ZWrite Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 half _Power;
 struct V {float4 p:POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct F {float4 p:SV_POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
 F vert(V v){
 UNITY_SETUP_INSTANCE_ID(v);F o;UNITY_INITIALIZE_OUTPUT(F,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.p=UnityObjectToClipPos(v.p);o.uv=v.uv;o.color=v.color;return o;
 }
 half4 frag(F i):SV_Target {
 float d=abs(i.uv.y*2-1);
 half wave=.85+.15*cos(i.uv.x*38-_Time.y*12);
 half core=1-smoothstep(.018,.083,d);
 half halo=exp2(-6*d)*(1-smoothstep(.65,1,d));
 halo*=smoothstep(0,.1,i.uv.x)*(1-smoothstep(.88,1,i.uv.x));
 half3 c=i.color.rgb*(core*.83+halo*.35);
 half3 neon=i.color.rgb*(1.65*halo*wave+.36*core)+half3(.82,.98,1)*core;
 return half4(lerp(c,neon,_Power),core*lerp(.42,.85,_Power));
 }
 ENDCG
 }
 }
}

