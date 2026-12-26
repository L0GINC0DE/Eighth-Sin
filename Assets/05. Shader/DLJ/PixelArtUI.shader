// 회전하거나 정수배가 아닌 크기로 그리는 도트 UI Image용 셰이더.
// 도트 안쪽은 선명하게 두고, 도트 경계에서만 화면 1픽셀 폭으로 색을 섞는다.
// 텍스처의 Filter Mode와 상관없이 셰이더의 Bilinear 샘플러를 쓰므로 임포트 설정은 Point 그대로 둔다.
Shader "EighthSin/UI/PixelArtUI"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint (Vertex)", Color) = (1,1,1,1)

        // 시트의 옆 칸 색이 새어 들어오지 않게 막는 단위
        _CellSize ("Sheet Cell Size (px, XY)", Vector) = (128, 128, 0, 0)

        // UI Mask / RectMask2D 호환용
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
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
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "PixelArtUI"

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5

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

            Texture2D _MainTex;
            SamplerState sampler_linear_clamp;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            float4 _CellSize;

            v2f vert(appdata_t v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.worldPosition = v.vertex;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.texcoord = v.texcoord;
                o.color = v.color * _Color;
                return o;
            }

            float2 PixelArtUV(float2 uv)
            {
                float2 texel = uv * _MainTex_TexelSize.zw;

                // 화면 1픽셀이 덮는 도트 수. 회전해도 폭이 일정하도록 길이로 잰다.
                float2 dx = ddx(texel);
                float2 dy = ddy(texel);
                float2 width = clamp(sqrt(dx * dx + dy * dy), 1e-5, 1.0);

                // 가장 가까운 도트 경계를 기준으로 화면 1픽셀 폭만 보간
                float2 seam = floor(texel + 0.5);
                float2 sampleTexel = seam + clamp((texel - seam) / width, -0.5, 0.5);

                // 현재 칸 밖의 도트는 섞지 않음
                float2 cellSize = max(_CellSize.xy, 1.0);
                float2 cellMin = floor(texel / cellSize) * cellSize;
                sampleTexel = clamp(sampleTexel, cellMin + 0.5, cellMin + cellSize - 0.5);

                return sampleTexel * _MainTex_TexelSize.xy;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                half4 color = _MainTex.SampleLevel(sampler_linear_clamp, PixelArtUV(i.texcoord), 0);
                color = (color + _TextureSampleAdd) * i.color;

                #ifdef UNITY_UI_CLIP_RECT
                color.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a - 0.001);
                #endif

                color.rgb *= color.a;
                return color;
            }
            ENDCG
        }
    }
}
