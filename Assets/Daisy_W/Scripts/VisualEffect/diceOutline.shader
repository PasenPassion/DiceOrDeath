Shader "Custom/GlowOutline2D" {
    Properties {
        _MainTex ("Sprite Texture", 2D) = "white" { }
        _OutlineColor ("Outline Color", Color) = (1, 1, 0, 1)
        _OutlineSize ("Outline Size", Range(0, 10)) = 1
        _GlowStrength ("Glow Strength", Range(0, 5)) = 1
    }

    SubShader {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" }
        LOD 100

        Pass {
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off
            ZWrite Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _OutlineColor;
            float _OutlineSize;
            float _GlowStrength;

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert(appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            float4 frag(v2f i) : SV_Target {
                float4 original = tex2D(_MainTex, i.uv);
                float alpha = original.a;

                float2 uv = i.uv;

                // 计算到边缘的最小距离（上下左右）
                float edgeDist = min(min(uv.x, 1.0 - uv.x), min(uv.y, 1.0 - uv.y));

                // 控制描边宽度（_OutlineSize 越大越粗）
                float outlineOnly = smoothstep(0.0, _OutlineSize * 0.01, edgeDist); // 0~1
                outlineOnly = 1.0 - outlineOnly; // 反转：离边近的为1，其他为0

                // 混合颜色
                float4 glow = _OutlineColor * outlineOnly * _GlowStrength;
                float4 final = original + glow;

                return final;
            }
            ENDCG
        }
    }
}