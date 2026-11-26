// Chroma key para unlit 3D (quad/plane con VideoPlayer o RenderTexture) en URP.
// Misma matematica que ChromaKey UI: distancia de croma CbCr + despill.
// Usar cuando el video con fondo verde se muestra en un objeto 3D y no en un RawImage.
Shader "Fedearroz/ChromaKey Unlit"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        [Header(Chroma Key)]
        [Enum(Chroma,0,Luma,1)] _KeyMode ("Key Mode", Float) = 0
        _KeyColor ("Key Color (Chroma)", Color) = (0, 1, 0, 1)
        _Threshold ("Threshold", Range(0, 0.75)) = 0.02
        _Softness ("Softness", Range(0.001, 0.3)) = 0.06
        _Despill ("Despill (Chroma)", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "ChromaKeyUnlit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _Color;
                half4 _KeyColor;
                float _KeyMode;
                float _Threshold;
                float _Softness;
                float _Despill;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
            };

            float2 Chroma(float3 c)
            {
                return float2(
                    dot(c, float3(-0.168736, -0.331264, 0.5)),
                    dot(c, float3(0.5, -0.418688, -0.081312)));
            }

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv) * _Color;

                float2 keyChroma = Chroma(_KeyColor.rgb);
                float2 pixChroma = Chroma(color.rgb);
                float distancia = distance(pixChroma, keyChroma);

                float suavizado = max(_Softness, 1e-4);
                float maskChroma = smoothstep(_Threshold, _Threshold + suavizado, distancia);

                float3 lumaColor = color.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                lumaColor = LinearToSRGB(lumaColor);
                #endif
                float lum = dot(lumaColor, float3(0.299, 0.587, 0.114));
                float maskLuma = smoothstep(_Threshold, _Threshold + suavizado, lum);

                float modoLuma = saturate(_KeyMode);
                float mask = lerp(maskChroma, maskLuma, modoLuma);

                float3 keyDir = _KeyColor.rgb;
                float keyLen = max(length(keyDir), 1e-4);
                keyDir /= keyLen;

                float spill = max(0, dot(color.rgb - lum, keyDir));
                color.rgb -= keyDir * spill * _Despill * (1.0 - modoLuma);

                color.a *= mask;
                return color;
            }
            ENDHLSL
        }
    }

    FallBack Off
}
