Shader "Unlit/Line"
{
    Properties
    {
        _Density ("Stripe Density", Float) = 40.0
        _LineWidth ("Line Width Ratio", Range(0, 0.5)) = 0.15
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            float _Density;
            float _LineWidth;

            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                // --- ここで位置をずらす ---
                // uv.y が 0.5 未満（下半分）のときだけ、横に 0.5 分（半周期）ずらす
                float xOffset = (i.uv.y < 0.5) ? 0.5 : 0.0;
                
                // ずらした後の横位置でストライプを計算
                float stripe = frac((i.uv.x + xOffset / _Density) * _Density);
                
                float delta = fwidth(i.uv.x * _Density);
                
                // サイトの見た目（上：白背景に黒線 / 下：黒背景に白線）を再現
                float linePattern = smoothstep(_LineWidth - delta, _LineWidth + delta, stripe);
                
                float finalColor;
                if (i.uv.y > 0.5) {
                    finalColor = linePattern;       // 上：白地に黒線
                } else {
                    finalColor = 1.0 - linePattern; // 下：黒地に白線
                }
                
                return fixed4(finalColor, finalColor, finalColor, 1.0);
            }
            ENDCG
        }
    }
}