Shader "Cadia/ValleyGlass"
{
 SubShader
 {
    Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
    Pass
    {
        Cull Off
        HLSLPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        struct Input {float4 vertex:POSITION;float2 uv:TEXCOORD0;};
        struct Vary {float4 p:SV_POSITION;float2 uv:TEXCOORD0;float3 pos:TEXCOORD1;};
        Vary vert(Input v)
        {
            Vary o;o.pos=TransformObjectToWorld(v.vertex.xyz);o.p=TransformWorldToHClip(o.pos);o.uv=v.uv;return o;
        }
        float _Daylight,_Sunset;
        float noise1(float x){return frac(sin(x*45.741)*13652.13);}
        float ridgeSample(float t)
        {
            return lerp(noise1(floor(t)),noise1(floor(t)+1),smoothstep(0,1,frac(t)));
        }
        float cloud(float2 p)
        {
            float2 i=floor(p);
            return lerp(ridgeSample(p.x+i.y*78),ridgeSample(p.x+(i.y+1)*78),smoothstep(0,1,frac(p.y)));
        }
        float fir(float2 p,float freq)
        {
            float x=p.x*freq,k=floor(x);
            float h=(.095+noise1(k)*.18);
            float y=(p.y+.14-.057*ridgeSample(k*.24))/h;
            float r=.34*(1-y)*(.84+.16*sin(y*52)+.08*sin(y*119));
            return smoothstep(-.035,.035,r-abs(frac(x)-.5))*(1-smoothstep(.98,1.02,y));
        }
        half4 frag(Vary i):SV_Target
        {
            float3 eye=normalize(i.pos-_WorldSpaceCameraPos);
            float2 p=float2(atan2(eye.x,eye.z),eye.y);
            float2 uv=i.uv;
            float fog=cloud(p*float2(4,12)+_Time.y*.009)+cloud(p*float2(10,35)-_Time.y*.014)*.4;
            float w=smoothstep(.0,.45,p.y);
            float3 day=lerp(float3(1.24,1.45,1.6),float3(.26,.57,.83),w)*1.36;
            day=lerp(day,lerp(float3(2.45,1.32,.58),float3(.39,.55,.84),w),_Sunset);
            day+=.35*smoothstep(.64,1.25,fog);
            float3 col=lerp(float3(.019,.058,.134)*(1.1-w*.55),day,_Daylight);
            float ridge=ridgeSample(p.x*5)*.145+ridgeSample(p.x*19)*.043+ridgeSample(p.x*54)*.023+ridgeSample(p.x*103)*.012;
            float mountain=smoothstep(-.009,.009,ridge-p.y);
            col=lerp(col,col*float3(.43,.56,.69),mountain);
            float2 nearP=p+float2(i.pos.x*.054+i.pos.z*.04,i.pos.y*.039);
            float farTrees=fir(nearP,39);
            col=lerp(col,col*float3(.42,.49,.52),farTrees);
            float forest=fir(nearP*float2(1,.69)+.03,16);
            col=lerp(col,col*float3(.22,.32,.33),forest);
            float dust=cloud(uv*33)*.32+cloud(uv*105)*.08;
            float edge=saturate(22*min(min(uv.x,uv.y),min(1-uv.x,1-uv.y)));
            float glass=lerp(.38,1,edge)*(.82+dust);
            return half4(col*glass+(.035+_Daylight*.045)*float3(.66,.71,.74),1);
        }
        ENDHLSL
    }
 }
}
