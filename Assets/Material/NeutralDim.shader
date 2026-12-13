Shader "Supernatural/NeutralDim"
{
    Properties { _Dimming ("Dimming", Range(0, 0.2)) = 0.05 }
    SubShader
    {
        Tags { "Queue"="Overlay+500" "RenderType"="Transparent" "DisableBatching"="True" "IgnoreProjector"="True" }
        Pass
        {
            Cull Off ZTest Always ZWrite Off
            // Attenuate virtual RGB and reduce the passthrough contribution equally.
            Blend Zero OneMinusSrcAlpha, One OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            half _Dimming;
            struct Attributes { float4 vertex : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 position : SV_POSITION; UNITY_VERTEX_OUTPUT_STEREO };
            Varyings vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output;
                UNITY_INITIALIZE_OUTPUT(Varyings, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.position = float4(input.vertex.xy * 2.01, 0.5, 1);
                return output;
            }
            half4 frag(Varyings input) : SV_Target
            {
                return half4(0, 0, 0, clamp(_Dimming, 0, 0.2));
            }
            ENDCG
        }
    }
}
