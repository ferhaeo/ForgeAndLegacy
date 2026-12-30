using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        Light sun,fill,doorlight;
        Transform eyePoint;
        readonly List<Light> wickLights=new();
        readonly List<Transform> lanterns=new();
        Transform dustBox;

        public float Daylight {get;private set;}
        Vector3 beamSlope;
        Material Custom(string id)
        {
            if(!paints.TryGetValue(id,out var mat))
            {
                var shader=Resources.Load<Shader>("Cadia/"+id);
                mat=new Material(shader){name=id};paints.Add(id,mat);
            }
            return mat;
        }
        void Window(Transform holder,float x,float z,int side)
        {
            var sheet=GameObject.CreatePrimitive(PrimitiveType.Quad);
            sheet.name="Valley beyond";
            sheet.transform.SetParent(holder,false);
            sheet.transform.localScale=U(1.55f,1.93f,1);
            sheet.transform.localPosition=U(x,2.064f,z+.019f);
            sheet.GetComponent<Collider>().enabled=false;
            var r=sheet.GetComponent<Renderer>();r.sharedMaterial=Custom("ValleyGlass");
            r.shadowCastingMode=ShadowCastingMode.Off;
            // Lead canes are joined into one static mesh with the wall.
            for(int n=-6;n<=6;n++)
            {
                float offset=n*.212f;
                float low=Mathf.Max(-.871f,(-.68f-offset)/.715f);
                float high=Mathf.Min(.871f,(.68f-offset)/.715f);
                if(high<=low)continue;
                float mid=(low+high)*.5f;
                foreach(int m in new[]{-1,1})
                {
                    var lead=Block(holder,"Came",forgeIron,U(x+offset+mid*.715f,2.061f+m*mid,z-.083f),U(.008f,(high-low)*1.23f,.008f),.001f);
                    lead.localEulerAngles=U(0,0,-m*35.56f);
                }
            }
        }
        Light Glow(Vector3 pos,Color tint,float radius,float brightness)
        {
            var l=Group("Light",pos).gameObject.AddComponent<Light>();
            l.type=LightType.Point;l.color=tint;l.range=radius;l.intensity=brightness;
            return l;
        }
        void Lamps(Camera cam)
        {

            eyePoint=cam.transform;
            cam.GetUniversalAdditionalCameraData().requiresDepthTexture=true;
            foreach(var light in Object.FindObjectsByType<Light>())
                if(light.type==LightType.Directional){sun=light;break;}
            if(!sun)
            {
                sun=Group("Sun",Vector3.zero).gameObject.AddComponent<Light>();
                sun.type=LightType.Directional;
            }
            RenderSettings.sun=sun;
            sun.shadows=LightShadows.Soft;
            sun.shadowBias=.038f; sun.shadowNormalBias=.16f;
            sun.shadowNearPlane=.18f;
            var rays=GameObject.CreatePrimitive(PrimitiveType.Cube);
            rays.name="Window shafts";rays.transform.SetParent(parent,false);
            dustBox=rays.transform;
            dustBox.localPosition=U(0,1.92f,1);
            dustBox.localScale=U(10.2f,4.3f,6);
            rays.GetComponent<Collider>().enabled=false;
            var boxRenderer=rays.GetComponent<Renderer>();
            boxRenderer.shadowCastingMode=ShadowCastingMode.Off;
            boxRenderer.sharedMaterial=Custom("SunDust");
            fill=Glow(U(2.2f,2.83f,-2.06f),new Color(.96f,.66f,.4f),5.7f,3);
            doorlight=Glow(U(-3.31f,2.6f,3.24f),new Color(.72f,.83f,1),6,5);
            foreach(int sign in new[]{-1,1})
            {
                float z=sign<0?1.78f:.015f;
                float h=sign<0?2.35f:2.52f;
                var lamp=Group("Oil lantern",U(sign*2.403f,3.69f,z),NearWalls.transform);
                lanterns.Add(lamp);
                for(int i=0;i<(sign<0?14:12);i++)
                    Link(lamp,forgeIron,U(0,-.077f*i,0),.023f,.007f,1.98f).localEulerAngles=U(0,90*(i%2),0);
                var body=Prop("Lamp",lamp,U(0,h-3.69f,0),.657f,U(0,sign*15,0),5);
                var glow=Surface("","FFE099",.1f);
                glow.EnableKeyword("_EMISSION");
                glow.SetColor("_EmissionColor",new Color(5.3f,1.77f,.274f));
                foreach(int j in new[]{2,4})body.Find("Lamp"+j).GetComponent<Renderer>().sharedMaterial=glow;
                var flare=PlaneFX(U(0,-.022f,-.17f),new Vector2(.72f,.72f),new Color(1.6f,.62f,.083f),1,28,body);
                flare.localScale*=1.51f;
                wickLights.Add(Glow(U(2.403f*sign,h-.22f,z-.05f),new Color(1,.495f,.185f),3.65f,2f));
            }
            float indoor=GameIdentity.Current.ambience.interiorLights;
            Glow(U(1.016f,2.36f,-.74f),new Color(.86f,.83f,.81f),4.35f,2.19f*indoor);
            Glow(U(-1.54f,2.72f,-2.775f),new Color(.73f,.835f,1),5.165f,4.2f*indoor);
            TimeOfDay(720,false,false);
        }
        public void TimeOfDay(double seconds,bool outside,bool iso)
        {
            float hr=(float)(seconds%2880)/120;
            float daylight=Mathf.SmoothStep(0,1,Mathf.InverseLerp(4.95f,6.46f,hr))*
                Mathf.SmoothStep(0,1,Mathf.InverseLerp(20.35f,18.65f,hr));
            float orange=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.29f,3.3f,Mathf.Min(Mathf.Abs(hr-6),Mathf.Abs(hr-19))));
            Daylight=daylight;
            Shader.SetGlobalFloat("_Daylight",daylight);
            Shader.SetGlobalFloat("_Sunset",orange);
            float t=Time.time;
            float dir=Mathf.Clamp((12-hr)/6,-1,1);
            beamSlope=U(-dir*.725f,1.36f-.91f*dir*dir,0);
            Shader.SetGlobalVector("_BeamSlope",beamSlope);
            bool shafts=!outside && !iso && daylight>.02f;
            if(dustBox.gameObject.activeSelf!=shafts)dustBox.gameObject.SetActive(shafts);
            sun.transform.rotation=Quaternion.LookRotation(outside ? U(-dir*1.15f,-.52f-1.1f*(1-dir*dir),-.53f) : U(-beamSlope.x,-beamSlope.y,-1),Vector3.up);
            sun.shadowStrength=outside?Mathf.Lerp(.70f,.79f,daylight):1;
            var mood=GameIdentity.Current.ambience;
            sun.intensity=mood.sunlight*(outside?Mathf.Lerp(.37f,2.49f,daylight):iso?1.3f:Mathf.Lerp(.59f,5.9f,daylight));
            sun.color=Color.Lerp(mood.sunNight,Color.Lerp(mood.sunDay,mood.sunset,orange),daylight);
            var warm=Color.Lerp(mood.interiorNight,mood.interiorDay,daylight);
            RenderSettings.ambientLight=outside?Color.Lerp(mood.exteriorNight,mood.exteriorDay,daylight):warm;
            if(outside)
            {
                float distance=(eyePoint.position-Cadia.Point(-46,18,0)).magnitude;
                RenderSettings.fogDensity=mood.fogDensity*Mathf.Lerp(.0083f,.00151f,Mathf.SmoothStep(0,1,(distance-16f)/27f));
            }
            if(outside)RenderSettings.fogColor=Color.Lerp(mood.fogNight,mood.fogDay,daylight);
            for(int i=0;i<streetLights.Count;i++)
            {
                var lamp=streetLights[i];
                lamp.intensity=mood.streetLights*Mathf.Lerp(6.8f,1.34f,daylight)*(.96f+.04f*Mathf.Sin(9*t+4*i));
            }
            fill.intensity=mood.interiorLights*(4.6f+daylight*2.13f);
            doorlight.intensity=mood.interiorLights*(1.65f+daylight*3.5f);
            for(int i=0;i<candleCount;i++)
                candles[i].intensity=mood.interiorLights*(.46f+.06f*Mathf.Sin(t*18+i)+.14f*Mathf.Sin(t*7.5f+i*4));
            for(int i=0;i<lanterns.Count;i++)
            {
                lanterns[i].localRotation=Quaternion.Euler(.94f*Mathf.Cos(t*1.25f+i),0,1.95f*Mathf.Sin(t*1.51f+i*4));
                wickLights[i].intensity=mood.interiorLights*(2.65f-.83f*daylight)*(.97f+.038f*Mathf.Sin(t*10.43f+i)+.082f*Mathf.Sin(t*6.54f));
            }
        }
        // Group the fixed components by finish. Moving parts stay independent.
        void Batch(Transform root)
        {
            var groups=new Dictionary<Material,List<CombineInstance>>();
            var local=root.worldToLocalMatrix;
            foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                if(renderer.shadowCastingMode==ShadowCastingMode.Off || !renderer.enabled || !renderer.gameObject.activeSelf)continue;
                var filter=renderer.GetComponent<MeshFilter>();
                if(!filter || !filter.sharedMesh)continue;
                var mat=renderer.sharedMaterial;
                if(!groups.TryGetValue(mat,out var list))groups[mat]=list=new List<CombineInstance>();
                list.Add(new CombineInstance{mesh=filter.sharedMesh,transform=local*filter.transform.localToWorldMatrix});
                renderer.enabled=false;
            }
            foreach(var pair in groups)
            {
                var merged=new Mesh{name="Joinery",indexFormat=IndexFormat.UInt32};
                merged.CombineMeshes(pair.Value.ToArray(),true,true);
                generated.Add(merged);Shape(root,"Joinery",merged,pair.Key,Vector3.zero);
            }
        }
    }
}
