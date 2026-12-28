Shader "Cadia/Lettering"
{
    Properties { _MainTex ("Font", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Back ZWrite Off ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            struct Data { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; half4 tint:COLOR; };
            Data Vert(float4 p:POSITION,float2 uv:TEXCOORD0,half4 tint:COLOR)
            {
                Data o;
                o.pos=TransformObjectToHClip(p.xyz);
                o.uv=uv;
                o.tint=tint;
                return o;
            }
            half4 Frag(Data i):SV_Target
            {
                return half4(i.tint.rgb,i.tint.a*SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).a);
            }
            ENDHLSL
        }
    }
}
