Shader "Cadia/Canopy"
{
    Properties {
        _Leaves("Branch",2D)="white"{}
        _Bark("Bark",2D)="white"{}
        _StreetTree("Street tree",Float)=0
    }
    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_Leaves); SAMPLER(sampler_Leaves);
        TEXTURE2D(_Bark); SAMPLER(sampler_Bark);
        float _Daylight;
        float _StreetTree;
        struct V {
            float4 p:POSITION; float2 uv:TEXCOORD0;float4 c:COLOR;float3 n:NORMAL;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };
        struct F {
            float4 p:SV_POSITION;float2 uv:TEXCOORD0;float4 c:TEXCOORD1;
            float3 ws:TEXCOORD2;float4 normalFog:TEXCOORD3;
        };
        F vert(V v)
        {
            UNITY_SETUP_INSTANCE_ID(v);
            F o;
            float3 ws=TransformObjectToWorld(v.p.xyz);
            float3 localN=dot(v.n,v.n)>1e-8 ? v.n : float3(0,1,0);
            float3 axis=TransformObjectToWorldNormal(localN);
            float t=_Time.y*1.78+ws.x*.316+ws.z*.47;
            float sway=sin(t)*.045 + .023*sin(t*2.3+ws.y*1.4);
            ws.xz+=float2(1,.45)*sway*v.c.a*saturate(v.uv.y);
            o.p=TransformWorldToHClip(ws);
            o.normalFog=float4(axis,ComputeFogFactor(o.p.z));
            o.uv=v.uv;
            o.ws=ws;
            float3 tree=TransformObjectToWorld(float3(0,0,0));
            float mix=frac(sin(dot(floor(tree.xz),float2(.0153,.0711)))*345.37);
            o.c=float4(v.c.rgb*lerp(float3(.74,.85,.83),float3(1.17,1.08,.96),mix),v.c.a);
            return o;
        }
        half4 shade(F f):SV_Target
        {
            half4 tex=SAMPLE_TEXTURE2D(_Leaves,sampler_Leaves,f.uv);
            bool bark=f.c.a<.01;
            if(bark)tex=SAMPLE_TEXTURE2D(_Bark,sampler_Bark,f.uv);
            clip(tex.a-(bark?.001:.32));
            float3 n=SafeNormalize(f.normalFog.xyz);
            Light key=GetMainLight(TransformWorldToShadowCoord(f.ws));
            float cosine=dot(n,key.direction);
            float lum=bark?saturate(cosine):.42+.52*saturate(cosine)+.13*abs(cosine);
            float3 rgb=f.c.rgb*tex.rgb;
            float3 baseLight=lerp(float3(.065,.09,.14),float3(.41,.47,.6),_Daylight);
            if (_StreetTree > .5)
            {
                float diffuse=bark ? .19+.75*saturate(cosine) : .39+.44*saturate(abs(cosine));
                float3 light=baseLight+key.color*key.shadowAttenuation*diffuse;
                float3 surface=max(MixFog(rgb*light,f.normalFog.w),0.0);
                // Limit HDR peaks while preserving the texture hue.
                float peak=max(surface.r,max(surface.g,surface.b));
                return half4(surface*(.28 / max(.28,peak)),1);
            }
            float3 view=normalize(_WorldSpaceCameraPos-f.ws);
            float rim=pow(saturate(dot(-view,key.direction)),4);
            float3 sun=key.color*key.shadowAttenuation*(lum+(bark?0:rim*.67));
            rgb*=baseLight+sun;
            return half4(MixFog(rgb,f.normalFog.w),1);
        }
        half4 mask(F f):SV_Target
        {
            half a=SAMPLE_TEXTURE2D(_Leaves,sampler_Leaves,f.uv).a;
            clip(f.c.a<.01?1:a-.38);
            return 0;
        }
        ENDHLSL
        Pass
        {
            Tags {"LightMode"="UniversalForward"}
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment shade
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="ShadowCaster"}
            ColorMask 0
            Offset 1,1
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment mask
            #pragma multi_compile_instancing
            ENDHLSL
        }
        Pass
        {
            Tags {"LightMode"="DepthOnly"}
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment mask
            #pragma multi_compile_instancing
            ENDHLSL
        }
    }
}
