Shader "Cadia/HighSkies"
{
    SubShader
    {
        Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline"}
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct In {float4 vertex:POSITION;};
            struct Out {float4 p:SV_POSITION;float3 ray:TEXCOORD0;};
            Out vert(In v) { Out o; o.p=TransformObjectToHClip(v.vertex.xyz);o.ray=v.vertex.xyz;return o; }
            float _Daylight,_Sunset;
            float hash2(float2 p){
                float3 a=frac(p.xyx*float3(.1031,.1030,.0973));
                a+=dot(a,a.yzx+33.33);
                return frac((a.x+a.y)*a.z);
            }
            float smoothNoise(float2 p){
                float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);
                return lerp(lerp(hash2(i),hash2(i+float2(1,0)),f.x),
                    lerp(hash2(i+float2(0,1)),hash2(i+1),f.x),f.y);
            }
            float veil(float2 p){
                float n=0,a=.526;
                [unroll] for(int i=0;i<5;i++){
                    n+=a*smoothNoise(p);
                    p=mul(float2x2(1.76,1.22,-1.22,1.76),p)+4.27; a*=.495;
                }
                return n;
            }
            half4 frag(Out o):SV_Target{
                float3 d=normalize(o.ray);
                float h=max(0,d.y);
                float3 sun=normalize(_MainLightPosition.xyz);
                float l=saturate(dot(d,sun));
                float3 zenith=lerp(float3(.003,.008,.028),float3(.048,.214,.398),_Daylight);
                float3 horizon=lerp(float3(.032,.057,.092),float3(.64,.774,.867),_Daylight);
                horizon=lerp(horizon,float3(1,.52,.253),_Sunset*pow(l,2)*.91);
                float3 sky=lerp(horizon,zenith,pow(h,.49));
                float2 p=d.xz/(h+.115)*1.74+float2(-.007,.002)*_Time.y;
                float n=veil(p);
                float cloud=smoothstep(.46,.67,n)*smoothstep(.021,.24,h);
                float3 haze=lerp(float3(.071,.095,.15),float3(.93,.939,.94),_Daylight);
                haze*=.73+.5*smoothstep(.38,.76,veil(p+sun.xz*.115));
                haze+=_Sunset*float3(.72,.28,.08)*l;
                sky=lerp(sky,haze,cloud*.91);
                float3 tint=lerp(float3(.35,.51,.85),float3(1,.81,.53),_Daylight);
                sky+=tint*(.33*pow(l,9)+1.6*pow(l,192)+7*smoothstep(.99968,.99977,l))*(1-.8*cloud);
                float star=hash2(floor(d.xz/(h+.11)*619));
                sky+=(1-_Daylight)*smoothstep(.9985,1,star)*smoothstep(.08,.41,h)*.64;
                return half4(sky,1);
            }
            ENDHLSL
        }
    }
}
