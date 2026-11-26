// Chroma key para video en UI (RawImage) con soporte de mascaras de uGUI.
//
// Dos modos:
//   Chroma: distancia de croma CbCr contra el color clave (fondos verdes/azules).
//   Luma:   recorta por luminancia (fondos negros), sin comerse los blancos.
// En ambos modos se suaviza el borde y, en Chroma, se aplica despill.
// Referencias consultadas:
//   https://github.com/otdavies/UnityChromakey (MIT)
//   https://benmcewan.com/blog/2018/05/20/understanding-despill-algorithms/
//
// Uso:
//   1. Asignar un material con este shader al RawImage que muestra el video.
//   2. Elegir Key Mode: "Luma" para fondo negro, "Chroma" para verde/azul.
//   3. Ajustar Threshold y Softness hasta que desaparezca el fondo.
Shader "Fedearroz/ChromaKey UI"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        [Header(Chroma Key)]
        [Enum(Chroma,0,Luma,1)] _KeyMode ("Key Mode", Float) = 0
        _KeyColor ("Key Color (Chroma)", Color) = (0, 1, 0, 1)
        _Threshold ("Threshold", Range(0, 0.75)) = 0.02
        _Softness ("Softness", Range(0.001, 0.3)) = 0.06
        _Despill ("Despill (Chroma)", Range(0, 1)) = 1

        [Header(UI Mask)]
        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "CHROMAKEY"

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex        : SV_POSITION;
                fixed4 color         : COLOR;
                float2 texcoord      : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _ClipRect;

            fixed4 _Color;
            fixed4 _KeyColor;
            float _KeyMode;
            float _Threshold;
            float _Softness;
            float _Despill;

            // Cb y Cr sin el offset 0.5: el offset se cancela al restar.
            float2 Chroma(float3 c)
            {
                return float2(
                    dot(c, float3(-0.168736, -0.331264, 0.5)),
                    dot(c, float3(0.5, -0.418688, -0.081312)));
            }

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(OUT.worldPosition);
                OUT.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
                OUT.color = v.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 color = tex2D(_MainTex, IN.texcoord) * IN.color;

                // ---- Mascara (croma o luma) ----
                float2 keyChroma = Chroma(_KeyColor.rgb);
                float2 pixChroma = Chroma(color.rgb);
                float distancia = distance(pixChroma, keyChroma);

                float suavizado = max(_Softness, 1e-4);
                float maskChroma = smoothstep(_Threshold, _Threshold + suavizado, distancia);

                float3 lumaColor = color.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                lumaColor = LinearToGammaSpace(lumaColor);
                #endif
                float lum = dot(lumaColor, float3(0.299, 0.587, 0.114));
                float maskLuma = smoothstep(_Threshold, _Threshold + suavizado, lum);

                float modoLuma = saturate(_KeyMode);
                float mask = lerp(maskChroma, maskLuma, modoLuma);

                // ---- Despill (solo croma) ----
                float3 keyDir = _KeyColor.rgb;
                float keyLen = max(length(keyDir), 1e-4);
                keyDir /= keyLen;

                float spill = max(0, dot(color.rgb - lum, keyDir));
                color.rgb -= keyDir * spill * _Despill * (1.0 - modoLuma);

                // ---- Alpha ----
                color.a *= mask;

                #ifdef UNITY_UI_CLIP_RECT
                color.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a - 0.001);
                #endif

                return color;
            }
            ENDCG
        }
    }

    FallBack "UI/Default"
}
