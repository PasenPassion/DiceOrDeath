Shader "Custom/Sprite-Lit-DynamicLight"
{
    Properties
    {
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor("Base Color", Color) = (1,1,1,1)
        _LightPos("Light Position", Vector) = (0,0,0,1)  // 灯光位置(x,y,z,强度)
        _LightRange("Light Range", Float) = 2.0
        _LightFalloff("Light Falloff", Range(0.1, 5)) = 1.0
        _LightColor("Light Color", Color) = (1,1,1,1)
        _AmbientIntensity("Ambient Intensity", Range(0, 1)) = 0.7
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
                float3 positionWS   : TEXCOORD1;  // 世界坐标
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            float4 _LightPos;  // xyz=位置, w=强度
            float _LightRange;
            float _LightFalloff;
            float _AmbientIntensity;
            half4 _LightColor;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // 采样基础颜色
                half4 baseColor = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;
                
                // 计算灯光衰减
                float3 lightDir = _LightPos.xyz - IN.positionWS;
                float distance = length(lightDir);
                float normalizedDistance = saturate(distance / _LightRange);
                
                // 使用平方反比衰减模拟真实光照
                float attenuation = saturate(1.0 - pow(normalizedDistance, _LightFalloff));
                attenuation *= _LightPos.w;  // 乘以灯光强度
                
                // 应用灯光颜色和衰减
                half4 litColor = baseColor * _LightColor * attenuation;
                
                // 混合环境光(保持暗部可见)
                half4 ambient = baseColor * _AmbientIntensity;  // 环境光
                half4 finalColor = lerp(ambient, litColor, attenuation);
                
                return finalColor;
            }
            ENDHLSL
        }
    }
}