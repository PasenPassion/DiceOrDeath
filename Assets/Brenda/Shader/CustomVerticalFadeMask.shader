Shader "Custom/VerticalFadeGlow_NoiseDissolve"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _NoiseTex ("Noise Texture", 2D) = "white" {}         // ÐÂÔö£ºÔëÉùÌùÍ¼
        _CenterFadeRange ("Transparent Range", Range(0, 1)) = 0.2
        _Up ("Up", Range(0, 1)) = 0.2
        _MaxAlpha ("Max Alpha", Range(0, 1)) = 0.8
        _Color ("Tint Color", Color) = (1, 1, 1, 1)
        _GlowIntensity ("Glow Intensity", Range(0, 2.5)) = 0.15
        _FadePower ("Alpha Falloff Power", Range(0.1, 5)) = 1.5
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 200

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _NoiseTex;

            float _CenterFadeRange;
            float _Up;
            float _MaxAlpha;
            fixed4 _Color;
            float _GlowIntensity;
            float _FadePower;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            float Remap(float value, float inMin, float inMax, float outMin, float outMax)
            {
                return (value - inMin) / (inMax - inMin) * (outMax - outMin) + outMin;
            }

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv = i.uv;
                fixed4 texColor = tex2D(_MainTex, uv);

                float centerMin = 0.5 - _CenterFadeRange / 2;
                float centerMax = 0.5 + _CenterFadeRange / 2 - _Up;

                // ÔëÉùÈÅ¶¯ UV£ºËõÐ¡ÔëÉùÍ¼³ß´ç£¬²¢¶¯Ì¬ÈÅ¶¯
                /*float2 noiseUV = uv * 5.0 + float2(sin(_Time.y * 1.5), cos(_Time.y * 1.2)) * 0.3;
                float noise = tex2D(_NoiseTex, noiseUV).r; // [0,1]*/
                float2 noiseUV = uv * 5.0; // ¹Ì¶¨ÔëÉù£¬²»¹ö¶¯
float noise = tex2D(_NoiseTex, noiseUV).r;
                float rawAlpha;

                if (uv.y >= centerMin && uv.y <= centerMax)
                    rawAlpha = 0.0;
                else if (uv.y < centerMin)
                {
                    float remapped = Remap(uv.y, 0.0, centerMin, _MaxAlpha, 0.0);
                    rawAlpha = pow(remapped * noise, _FadePower);
                }
                else
                {
                    float remapped = Remap(uv.y, 1.0, centerMax, _MaxAlpha, 0.0);
                    rawAlpha = pow(remapped * noise, _FadePower);
                }

                // ºôÎü·¢¹â¶¯»­
                float breath = pow(sin(_Time.y * 1.5), 2);

                // Glow Ä£Äâ£º¼òµ¥ 3x3 Ä£ºý
                float2 texelSize = float2(1.0 / _ScreenParams.x, 1.0 / _ScreenParams.y);
                float glowSum = 0.0;

                [unroll]
                for (int y = -1; y <= 1; y++)
                {
                    [unroll]
                    for (int x = -1; x <= 1; x++)
                    {
                        float offsetY = uv.y + y * texelSize.y;
                        float alphaSample;
                        if (offsetY >= centerMin && offsetY <= centerMax)
                            alphaSample = 0.0;
                        else if (offsetY < centerMin)
                            alphaSample = Remap(offsetY, 0.0, centerMin, _MaxAlpha, 0.0);
                        else
                            alphaSample = Remap(offsetY, 1.0, centerMax, _MaxAlpha, 0.0);

                        float weight = (x == 0 && y == 0) ? 0.4 : 0.1;
                        glowSum += alphaSample * weight;
                    }
                }

                fixed4 emission = _Color * glowSum * _GlowIntensity * breath;
                fixed4 color = texColor * _Color + emission;
                color.a *= rawAlpha;
                return color;
            }
            ENDCG
        }
    }
}
