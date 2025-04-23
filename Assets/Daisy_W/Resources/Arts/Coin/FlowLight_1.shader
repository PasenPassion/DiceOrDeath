Shader "Custom/Sprite-Lit-DynamicLight-Local"
{
    Properties
    {
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor("Base Color", Color) = (1,1,1,1)
        _LightLocalPos("Light Local Position", Vector) = (0,1,0,1)  // xyz=局部位置, w=强度
        _LightRange("Light Range", Float) = 2.0
        _LightFalloff("Light Falloff", Range(0.1, 5)) = 1.0
        _LightColor("Light Color", Color) = (1,1,1,1)
        _AmbientIntensity("Ambient Intensity", Range(0, 0.5)) = 0.1
    }

    SubShader
    {
        Tags {"RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline"}

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS   : POSITION;
                float2 uv           : TEXCOORD0;
                float3 normalOS     : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS  : SV_POSITION;
                float2 uv           : TEXCOORD0;
                float3 positionOS   : TEXCOORD1;  // 改为物体局部坐标
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            float4 _LightLocalPos;  // xyz=局部位置, w=强度
            float _LightRange;
            float _LightFalloff;
            half4 _LightColor;
            float _AmbientIntensity;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.positionOS = IN.positionOS.xyz;  // 直接使用物体局部坐标
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // 采样基础颜色
                half4 baseColor = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;
                
                // 计算灯光方向(在物体局部空间)
                float3 lightDir = _LightLocalPos.xyz - IN.positionOS;
                float distance = length(lightDir);
                float normalizedDistance = saturate(distance / _LightRange);
                
                // 光照衰减
                float attenuation = saturate(1.0 - pow(normalizedDistance, _LightFalloff));
                attenuation *= _LightLocalPos.w;  // 乘以灯光强度
                
                // 应用灯光颜色
                half4 litColor = baseColor * _LightColor * attenuation;
                
                // 环境光
                half4 ambient = baseColor * _AmbientIntensity;
                half4 finalColor = lerp(ambient, litColor, attenuation);
                
                return finalColor;
            }
            ENDHLSL
        }
    }
}