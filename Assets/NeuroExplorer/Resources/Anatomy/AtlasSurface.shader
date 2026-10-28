Shader "NeuroExplorer/AtlasSurface"
{
    Properties { _Color("Surface", Color) = (0.7,0.5,0.45,1) _Glow("Highlight", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes { float4 positionOS: POSITION; float3 normalOS: NORMAL; };
            struct Varyings { float4 positionCS: SV_POSITION; float3 normalWS: TEXCOORD0; float3 positionWS: TEXCOORD1; };
            CBUFFER_START(UnityPerMaterial)
            float4 _Color;
            float _Glow;
            CBUFFER_END
            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }
            half4 frag(Varyings input): SV_Target
            {
                float3 n = normalize(input.normalWS);
                float3 v = normalize(GetWorldSpaceViewDir(input.positionWS));
                float3 key = normalize(float3(-.5,.8,-.8));
                float diffuse = saturate(dot(n,key));
                float fill = saturate(dot(n,normalize(float3(.8,.2,.5))));
                float rim = pow(1-saturate(dot(n,v)), 3);
                // Broad, restrained highlights keep the surface readable without a plastic finish.
                float specular = pow(saturate(dot(n,normalize(key+v))), 25);
                float3 color = _Color.rgb * (.28 + .69*diffuse + .20*fill);
                color += float3(.47,.61,.72)*rim*.16 + specular*.075;
                color += _Color.rgb * _Glow * .20;
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}
