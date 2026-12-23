Shader "Cadia/River"
{
    Properties { [Normal] _Ripples("Ripple normal",2D)="bump"{} }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-20" "RenderType"="Transparent"}
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            TEXTURE2D(_Ripples);SAMPLER(sampler_Ripples);
            struct V {float4 vertex:POSITION;};
            struct F {float4 p:SV_POSITION;float3 world:TEXCOORD0;};
            F vert(V v){F o;o.world=TransformObjectToWorld(v.vertex.xyz);o.p=TransformWorldToHClip(o.world);return o;}
            float _Daylight,_Sunset;
            half4 frag(F f):SV_Target
            {
                float2 uv=f.world.xz;
                float t=_Time.y;
                float2 n=UnpackNormal(SAMPLE_TEXTURE2D(_Ripples,sampler_Ripples,uv*float2(.092,.21)+float2(-.037,.023)*t)).xy;
                n+=UnpackNormal(SAMPLE_TEXTURE2D(_Ripples,sampler_Ripples,uv.yx*float2(.46,.13)+float2(-.063,-.012)*t)).yx*.42;
                n+=float2(.18*sin(uv.x*1.4+uv.y-.92*t),.27*sin(uv.y*4.14+.74*t+sin(uv.x*2)));
                float3 normal=normalize(float3(.163*n.x,1,.16*n.y));
                float3 eye=normalize(_WorldSpaceCameraPos-f.world);
                float3 ray=reflect(-eye,normal);
                float facing=saturate(1-dot(normal,eye));
                float2 coord=f.p.xy/_ScaledScreenParams.xy;
                float z=LinearEyeDepth(SampleSceneDepth(coord),_ZBufferParams);
                float depth=max(0,(z-f.p.w)*max(.13,eye.y));
                float3 sun=normalize(_MainLightPosition.xyz);
                float glint=saturate(dot(ray,sun));
                float3 water=lerp(float3(.043,.258,.217),float3(.008,.086,.105),smoothstep(0,2.2,depth));
                float3 sky=lerp(float3(.123,.24,.32),float3(.39,.59,.71),saturate(.9-ray.y));
                sky*=.67+.32*smoothstep(-.41,.33,ray.y)+.065*sin(uv.x*.6+sin(uv.y*.25));
                float3 c=lerp(water,sky,.08+.51*pow(facing,3)+n.y*.17);
                c+=float3(1,.8,.59)*(.82*pow(glint,22)+5*pow(glint,490));
                float foam=(1-smoothstep(.04,.32,depth+n.x*.25))*(.27+.58*abs(n.y));
                c+=foam*.76;
                c*=.12+_Daylight*.85;
                float fade=exp(-pow(length(_WorldSpaceCameraPos-f.world)*.00121,2));
                return half4(lerp(unity_FogColor.rgb,c,fade),.56+.42*smoothstep(.06,.89,depth)+facing*.2);
            }
            ENDHLSL
        }
    }
}

