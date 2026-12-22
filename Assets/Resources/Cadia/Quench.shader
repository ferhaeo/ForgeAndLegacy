Shader "Cadia/Quench" {
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V {float4 vertex:POSITION;};
 struct F {float4 p:SV_POSITION;float3 world:TEXCOORD0;};
 F vert(V v){F o;o.world=TransformObjectToWorld(v.vertex.xyz);o.p=TransformWorldToHClip(o.world);return o;}
 float _DippedAt,_Daylight;
 half4 frag(F f):SV_Target
 {
    float t=_Time.y;
    float2 x=f.world.xz-float2(-3.91,.21);
    float dist=length(x);
    float2 r=x-float2(.094,.02);
    float age=t-_DippedAt;
    float pulse=exp(-3.3*abs(age-length(r)*2.2))*exp(-max(0,age)*.84)*step(0,age);
    float2 w=float2(sin(x.y*36+t*.9)+.38*sin(x.x*89+t*3),sin(x.x*39-t)+.65*cos(x.y*71+t*1.24))*.036;
    w+=normalize(r+.0001)*pulse*sin(length(r)*97-age*29)*.23;
    float3 normal=normalize(float3(w.x,1,w.y));
    float3 eye=normalize(_WorldSpaceCameraPos-f.world);
    float3 ray=reflect(-eye,normal);
    float2 q=ray.xz/max(.14,ray.y);
    float3 sky=float3(.28,.435,.52)*(.53+.54*_Daylight);
    float aperture=saturate(1.5-abs(q.y)*1.6)*saturate(.35-cos(q.x*15)*.39);
    sky+=aperture*float3(.73,.76,.86);
    float edge=pow(saturate(1-dot(normal,eye)),3.4);
    float3 color=lerp(float3(.022,.068,.076),sky,.23+.6*edge);
    color+=(.09+.25*aperture)*pow(saturate(.5+w.y*2.7),3);
    color+=pulse*float3(.47,.153,.012);
    color*=1-.7*smoothstep(.28,.36,dist);
    return half4(color,1);
 }
 ENDHLSL
 }
 }
}
