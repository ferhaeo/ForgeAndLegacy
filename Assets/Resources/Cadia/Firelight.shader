Shader "Cadia/Firelight"
{
 Properties{_Color("Tint",Color)=(1,1,1,1) _Mode("Style",Float)=0 _Seed("Seed",Float)=0}
 SubShader{
 Tags{"Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"}
 Blend One One
 ZWrite Off Cull Off
 Pass{
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V {float4 p:POSITION;float2 uv:TEXCOORD0;};
 struct P {float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
 float _Seed,_Mode;
 half4 _Color;
 P vert(V v){P o;o.p=TransformObjectToHClip(v.p.xyz);o.uv=v.uv;return o;}
 float hash(float2 p){float3 q=frac(p.xyx*float3(.1031,.1030,.0973));q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
 float n(float2 p){
    float2 k=floor(p),t=frac(p);
    t=t*t*(3-2*t);
    return lerp(lerp(hash(k),hash(k+float2(1,0)),t.x),lerp(hash(k+float2(0,1)),hash(k+1),t.x),t.y);
 }
 float fb(float2 p){return n(p)*.52+n(p*2.15)*.27+n(p*4.5)*.14+n(p*9)*.07;}
 half4 frag(P i):SV_Target{
    float2 q=i.uv;
    float t=_Time.y+_Seed;
    float2 a=q*2-1;
    if(_Mode==1) return _Color*pow(saturate(1-dot(a,a)),4);
    if(_Mode==3) return _Color*pow(saturate(1-dot(a,a)),2)*fb(q*5+float2(t,-t));
    if(_Mode==2){
        float streak=fb(float2(q.x*15+.12*t,q.y*.7));
        return _Color*pow(saturate(1-a.x*a.x),2)*sin(q.y*3.14159)*streak;
    }
    float2 p=float2(q.x*8+_Seed,q.y*3-t*2.9);
    p.x+=fb(p*.74+float2(t,-t))*2.25;
    float v=fb(p);
    float h=saturate((v*1.67-q.y*1.05-.17-abs(a.x)*.34)*1.8)*smoothstep(0,.1,q.y)*smoothstep(1,.74,q.y)*smoothstep(1,.65,abs(a.x));
    return half4(h*3.8,h*h*1.38,h*h*h*h*.19,1);
 }
 ENDHLSL
 }
 }
}
