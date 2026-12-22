Shader "Cadia/IronHeat" {
 Properties { _Heat("Heat",Float)=1 _Blow("Blow",Float)=0 }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V{float4 v:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;};
 struct F{float4 p:SV_POSITION;float3 q:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;};
 float _Heat,_Blow;
 F vert(V i){ F o; o.q=i.v.xyz; o.n=TransformObjectToWorldNormal(i.n);o.p=TransformObjectToHClip(i.v.xyz);o.uv=i.uv;return o; }
 float hash(float2 q){float3 p=frac(q.xyx*.1031);p+=dot(p,p.yzx+33.33);return frac((p.x+p.y)*p.z);}
 float field(float2 uv)
 {
    float2 cell=floor(uv),t=frac(uv);
    t=t*t*(3-2*t);
    return lerp(lerp(hash(cell),hash(cell+float2(1,0)),t.x),lerp(hash(cell+float2(0,1)),hash(cell+1),t.x),t.y);
 }
 half4 frag(F i):SV_Target
 {
    float2 p=i.uv*float2(14,13);
    float n=.5*field(p)+.29*field(p*2.25)+.21*field(p*6.89);
    float flake=smoothstep(.67,.84,n);
    float side=smoothstep(0,.22,i.uv.x)*(1-smoothstep(.79,1,i.uv.x));
    float scale=lerp(.72,1,side)+.11*(n-.38)+.07*i.n.y;
    float burn=saturate(_Heat*scale);
    float3 cold=lerp(float3(.058,.044,.046),float3(.36,.28,.22),n);
    float3 metal=lerp(cold,float3(1.34,.082,.008),saturate(burn*2.18));
    metal+=float3(2.33,.69,.058)*burn*burn*burn;
    metal+=float3(.53,.40,.054)*pow(burn,7);
    metal+=float3(1.13,.60,.048)*_Blow*side;
    return half4(lerp(metal,cold,flake*.92),1);
 }
 ENDHLSL
 }
 }
}
