Shader "Supernatural/DemonBurst" {
 Properties { _Flash("Flash",Float)=0 }
 SubShader { Tags {"Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True"}
 Pass {
 Blend SrcAlpha One
 ZWrite Off
 Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 float _Flash;
 struct V {float4 p:POSITION;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct F {float4 p:SV_POSITION;float2 q:TEXCOORD0;UNITY_VERTEX_OUTPUT_STEREO};
 F vert(V v){
 UNITY_SETUP_INSTANCE_ID(v);
 F o;UNITY_INITIALIZE_OUTPUT(F,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 float3 pos=UnityObjectToViewPos(float3(0,0,0));
 pos.xy+=v.p.xy*(1.55-.48*_Flash);
 o.p=mul(UNITY_MATRIX_P,float4(pos,1));o.q=v.p.xy*2;
 return o;
 }
 half4 frag(F i):SV_Target {
 float r=length(i.q);
 float glow=saturate(1-r);
 float core=pow(glow,6);
 float ray=saturate(1-abs(i.q.y)*24)*glow*glow;
 float ring=saturate(1-abs(r-(.72-.43*_Flash))*16);
 return half4(1,.018+.22*core,.008,_Flash*(.78*glow*glow+.26*ray+.14*ring));
 }
 ENDCG
 }
 }
}
