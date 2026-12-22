Shader "Cadia/SunDust"
{
 SubShader
 {
    Tags {"Queue"="Transparent-2" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent"}
    Pass
    {
        Cull Front ZWrite Off ZTest Always Blend One One
        HLSLPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
        struct Input {float4 vertex:POSITION;};
        struct Vary {float4 p:SV_POSITION;float3 pos:TEXCOORD0;};
        Vary vert(Input v)
        {
            Vary o;o.pos=TransformObjectToWorld(v.vertex.xyz);o.p=TransformWorldToHClip(o.pos);return o;
        }
        float _Daylight,_Sunset;
        float3 _BeamSlope;
        half4 frag(Vary i):SV_Target
        {
            if(unity_OrthoParams.w>.5 || _Daylight<.02)discard;
            float2 uv=i.p.xy/_ScaledScreenParams.xy;
            float depth=SampleSceneDepth(uv);
            #if !UNITY_REVERSED_Z
            depth=lerp(UNITY_NEAR_CLIP_VALUE,1,depth);
            #endif
            float3 pos=ComputeWorldSpacePosition(uv,depth,UNITY_MATRIX_I_VP);
            float3 ray=normalize(i.pos-_WorldSpaceCameraPos);
            float3 origin=_WorldSpaceCameraPos;
            float tmax=min(length(pos-origin),length(i.pos-origin));
            // Integrate dust along the ray within the two north window beams.
            float3 o=float3(origin.xy+(4-origin.z)*_BeamSlope.xy,origin.z);
            float3 d=float3(ray.xy-ray.z*_BeamSlope.xy,ray.z);
            float3 inv=rcp(d+0.00001);
            float sum=0;
            [unroll]for(int k=-1;k<=1;k+=2)
            {
                float3 local=o-float3(k*3.34,2.06,1);
                float3 b=float3(.71,.88,3);
                float3 a=(-b-local)*inv;
                float3 c=(b-local)*inv;
                float3 mn=min(a,c),mx=max(a,c);
                float start=max(.05,max(mn.x,max(mn.y,mn.z)));
                float end=min(tmax,min(mx.x,min(mx.y,mx.z)));
                if(end<=start)continue;
                float total=0;
                float jitter=frac(52.982*frac(dot(i.p.xy,float2(.06711,.005837))));
                [unroll]for(int n=0;n<12;n++)
                {
                    float3 q=local+d*lerp(start,end,(n+jitter)/12.);
                    float2 f=abs(q.xy)/b.xy;
                    float2 v=smoothstep(0,.13,f)*(1-smoothstep(.75,1,f));
                    float fade=saturate(.52+q.z*.165);
                    total+=v.x*v.y*fade*(.75+.22*sin(22*q.x)+.03*sin(q.x*88+_Time.y));
                }
                sum+=total*(end-start)/12;
            }
            float3 scatter=lerp(float3(.079,.103,.136),float3(.198,.125,.067),_Sunset);
            return half4(scatter*sum*_Daylight,1);
        }
        ENDHLSL
    }
 }
}
