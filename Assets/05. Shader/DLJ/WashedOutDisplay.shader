// 월드 RenderTexture를 보여주는 RawImage(Screen 프리팹의 Display Render)에 쓰는 탈색 셰이더.
// UI 캔버스는 이 머티리얼을 거치지 않으므로 색이 그대로 남는다.
Shader "EighthSin/UI/WashedOutDisplay"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint (Vertex)", Color) = (1,1,1,1)

        [Header(Washed Out)]
        _Saturation ("Saturation (0 = Gray)", Range(0, 1)) = 0.05
        _Contrast ("Contrast", Range(0, 2)) = 0.85
        _Brightness ("Brightness", Range(-0.5, 0.5)) = 0.0
        _Lift ("Black Lift", Range(0, 0.5)) = 0.08
        _FadeColor ("Fade Tint", Color) = (0.93, 0.91, 0.86, 1)
        _FadeStrength ("Fade Tint Strength", Range(0, 1)) = 0.12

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
            Name "WashedOut"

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
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;

            half _Saturation;
            half _Contrast;
            half _Brightness;
            half _Lift;
            half4 _FadeColor;
            half _FadeStrength;

            v2f vert(appdata_t v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.worldPosition = v.vertex;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.color = v.color * _Color;
                return o;
            }

            half3 WashOut(half3 rgb)
            {
                // 채도: 휘도 쪽으로 끌어당김
                half luma = dot(rgb, half3(0.2126, 0.7152, 0.0722));
                rgb = lerp(luma.xxx, rgb, _Saturation);

                // 대비/밝기
                rgb = (rgb - 0.5) * _Contrast + 0.5 + _Brightness;

                // 검정 들어올림 (바랜 필름 느낌)
                rgb = _Lift + saturate(rgb) * (1.0 - _Lift);

                // 바랜 종이색으로 살짝 물들임
                rgb = lerp(rgb, rgb * _FadeColor.rgb, _FadeStrength);
                return saturate(rgb);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                half4 color = (tex2D(_MainTex, i.texcoord) + _TextureSampleAdd) * i.color;
                color.rgb = WashOut(color.rgb);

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
