Shader "Cadia/Haze"
{
    SubShader
    {
        Tags{ "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" "RenderType"="Transparent" }
        ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V{float4 pos:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
            struct F{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 color:TEXCOORD1;};
            F vert(V v){F o;o.pos=TransformObjectToHClip(v.pos.xyz);o.uv=v.uv;o.color=v.color;return o;}
            half4 frag(F f):SV_Target{
                float2 p=f.uv*2-1;
                float u=1-dot(p,p);
                float swirl=sin(p.x*15+1.55*sin(p.y*10+_Time.y))*sin(p.y*12+sin(p.x*7));
                f.color.a*=saturate(u+swirl*.13)*saturate(u*1.25);
                return f.color;
            }
            ENDHLSL
        }
    }
}
