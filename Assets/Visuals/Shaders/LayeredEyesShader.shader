Shader "Custom/LayeredEyesShader"
{
    Properties
    {
        [NoScaleOffset] _BackgroundL("Background L", 2D) = "" {}
        [NoScaleOffset] _BackgroundR("Background R", 2D) = "" {}

        [NoScaleOffset] _ForegroundL("Foreground L", 2D) = "" {}
        [NoScaleOffset] _ForegroundR("Foreground R", 2D) = "" {}

        [NoScaleOffset] _MiddleL("Middle L", 2D) = "" {}
        [NoScaleOffset] _MiddleR("Middle R", 2D) = "" {}
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }

        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_BackgroundL);
            SAMPLER(sampler_BackgroundL);

            TEXTURE2D(_BackgroundR);
            SAMPLER(sampler_BackgroundR);

            TEXTURE2D(_ForegroundL);
            SAMPLER(sampler_ForegroundL);

            TEXTURE2D(_ForegroundR);
            SAMPLER(sampler_ForegroundR);

            TEXTURE2D(_MiddleL);
            SAMPLER(sampler_MiddleL);

            TEXTURE2D(_MiddleR);
            SAMPLER(sampler_MiddleR);

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 Over(half4 back, half4 front)
            {
                half alpha = front.a + back.a * (1.0 - front.a);
                half3 rgb = alpha > 0.0001
                    ? (front.rgb * front.a + back.rgb * back.a * (1.0 - front.a)) / alpha
                    : 0;
                return half4(rgb, alpha);
            }

            half4 frag(Varyings i) : SV_Target
            {
                half4 background = Over(
                    SAMPLE_TEXTURE2D(_BackgroundL, sampler_BackgroundL, i.uv),
                    SAMPLE_TEXTURE2D(_BackgroundR, sampler_BackgroundR, i.uv)
                );

                half4 middle = Over(
                    SAMPLE_TEXTURE2D(_MiddleL, sampler_MiddleL, i.uv),
                    SAMPLE_TEXTURE2D(_MiddleR, sampler_MiddleR, i.uv)
                );

                half4 foreground = Over(
                    SAMPLE_TEXTURE2D(_ForegroundL, sampler_ForegroundL, i.uv),
                    SAMPLE_TEXTURE2D(_ForegroundR, sampler_ForegroundR, i.uv)
                );

                half4 color = Over(background, middle);
                color = Over(color, foreground);
                return color;
            }

            ENDHLSL
        }
    }
}
