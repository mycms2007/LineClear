Shader "Custom/FeverAuraShader"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _TopColor ("Top Color", Color) = (1, 0.3, 0.3, 0)
        _BottomColor ("Bottom Color", Color) = (1, 0.8, 0.2, 1)
        _WaveSpeed ("Wave Speed", Float) = 1.0
        _WaveAmount ("Wave Amount", Range(0, 1)) = 0.1
        _WaveFrequency ("Wave Frequency", Float) = 5.0
        
        _BlurAmount ("Blur Amount", Range(0, 0.2)) = 0.05
        _GlowIntensity ("Glow Intensity", Range(0, 5)) = 2.0
        _EdgeSoftness ("Edge Softness", Range(0, 1)) = 0.7
        
        // ⭐⭐⭐ 범위 대폭 확장!
        _EdgeFadeDistance ("Edge Fade Distance", Range(0, 3)) = 0.3
        _EdgeFadePower ("Edge Fade Power", Range(0, 10)) = 0.1
        
        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
    }
    
    SubShader
    {
        Tags 
        { 
            "Queue"="Transparent" 
            "IgnoreProjector"="True"
            "RenderType"="Transparent" 
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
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
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };
            
            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
                float4 worldPosition : TEXCOORD1;
            };
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _MainTex_TexelSize;
            fixed4 _TopColor;
            fixed4 _BottomColor;
            float _WaveSpeed;
            float _WaveAmount;
            float _WaveFrequency;
            float _BlurAmount;
            float _GlowIntensity;
            float _EdgeSoftness;
            float _EdgeFadeDistance;
            float _EdgeFadePower;
            float4 _ClipRect;
            
            v2f vert (appdata v)
            {
                v2f o;
                
                float edgeFactor = pow(v.uv.y, 1.5);
                float wave = sin((v.uv.y * _WaveFrequency) + (_Time.y * _WaveSpeed)) * _WaveAmount;
                wave *= edgeFactor;
                
                v.vertex.y += wave;
                
                o.worldPosition = v.vertex;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                float2 centered = abs(i.uv - 0.5) * 2.0;
                float distToEdgeX = 1.0 - centered.x;
                float distToEdgeY = 1.0 - centered.y;
                float distToEdge = min(distToEdgeX, distToEdgeY);
                
                // ⭐ Power가 0일 때도 작동하도록 조정
                float topEdgeFade = 1.0;
                if (_EdgeFadeDistance > 0)
                {
                    topEdgeFade = 1.0 - smoothstep(1.0 - _EdgeFadeDistance, 1.0, i.uv.y);
                    
                    if (_EdgeFadePower > 0.01)
                    {
                        topEdgeFade = pow(topEdgeFade, _EdgeFadePower * 0.5);
                    }
                }
                
                float sideEdgeFade = 1.0;
                if (_EdgeFadeDistance > 0)
                {
                    sideEdgeFade = smoothstep(0.0, _EdgeFadeDistance, distToEdge);
                    
                    if (_EdgeFadePower > 0.01)
                    {
                        sideEdgeFade = pow(sideEdgeFade, _EdgeFadePower);
                    }
                }
                
                float edgeMask = min(topEdgeFade, sideEdgeFade);
                
                float2 offsets[16] = {
                    float2(-1, -1), float2(0, -1), float2(1, -1),
                    float2(-1,  0),                float2(1,  0),
                    float2(-1,  1), float2(0,  1), float2(1,  1),
                    float2(-2, -2), float2(0, -2), float2(2, -2),
                    float2(-2,  0),                float2(2,  0),
                    float2(-2,  2), float2(0,  2), float2(2,  2)
                };
                
                fixed4 blurredColor = fixed4(0, 0, 0, 0);
                float blurSize = _BlurAmount * _MainTex_TexelSize.xy;
                
                blurredColor += tex2D(_MainTex, i.uv) * 3.0;
                
                for (int j = 0; j < 16; j++)
                {
                    float2 offset = offsets[j] * blurSize;
                    float weight = (j < 8) ? 1.5 : 0.8;
                    blurredColor += tex2D(_MainTex, i.uv + offset) * weight;
                }
                
                blurredColor /= (3.0 + 8 * 1.5 + 8 * 0.8);
                
                fixed4 originalColor = tex2D(_MainTex, i.uv);
                fixed4 texColor = lerp(originalColor, blurredColor, _EdgeSoftness);
                texColor.rgb += blurredColor.rgb * _GlowIntensity;
                
                texColor.a *= edgeMask;
                
                fixed4 col = lerp(_BottomColor, _TopColor, i.uv.y);
                
                float wave = sin((i.uv.y * _WaveFrequency * 2) + (_Time.y * _WaveSpeed * 2)) * 0.3 + 1.0;
                col.rgb *= wave;
                
                col *= texColor * i.color;
                
                col.a = saturate(col.a * (1.0 + _GlowIntensity * 0.3));
                
                return col;
            }
            ENDCG
        }
    }
}