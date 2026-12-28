using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        Light hearth;
        readonly Transform[] sparks=new Transform[45];
        readonly Vector3[] sparkVelocity=new Vector3[45];
        float startImpact=-10, steamTime=-10;
        readonly Transform[] mist=new Transform[14];
        Vector3 sparkSource;
        VolumeProfile grading;
        Transform PlaneFX(Vector3 pos,Vector2 size,Color tint,int mode,float seed,Transform root=null)
        {
            var o=GameObject.CreatePrimitive(PrimitiveType.Quad);
            o.name="Embers";o.GetComponent<Collider>().enabled=false;
            o.transform.SetParent(root?root:parent,false);
            o.transform.localScale=size;
            o.transform.localPosition=pos;
            string key="effect"+mode+seed;
            if(!paints.TryGetValue(key,out var mat))
            {
                mat=new Material(Resources.Load<Shader>("Cadia/Firelight"));
                mat.SetFloat("_Mode",mode);mat.SetFloat("_Seed",seed);
                mat.SetColor("_Color",tint);
                paints[key]=mat;
            }
            var r=o.GetComponent<Renderer>(); r.sharedMaterial=mat;
            r.shadowCastingMode=ShadowCastingMode.Off;
            return o.transform;
        }
        void Ironwork()
        {
            var foot=Group("Bickern",new Vector3(-.68f,.72f,.22f));
            Form(foot,black,Vector3.zero,new[]{
                R(0,.41f,.28f),R(.025f,.446f,.274f),R(.071f,.443f,.27f),R(.094f,.405f,.244f),
                R(.16f,.293f,.152f),R(.218f,.246f,.128f),R(.285f,.243f,.12f),
                R(.354f,.279f,.131f),R(.394f,.335f,.155f),R(.433f,.457f,.192f),
                R(.462f,.572f,.207f,-.053f),R(.542f,.572f,.207f,-.053f),R(.553f,0,0)},40,.25f);
            Band(foot,edge,new Vector3(-.054f,.55f,0),.04f,.578f,.211f,.16f);
            var horn=Form(foot,edge,new Vector3(.427f,.465f,0),new[]{
                R(0,.091f,.18f),R(.095f,.099f,.162f),R(.23f,.08f,.119f,-.014f),R(.36f,.059f,.075f,-.029f),
                R(.485f,.023f,.025f,-.066f),R(.542f,.006f,.006f,-.088f),R(.543f,0,0,-.088f)},28);
            horn.localEulerAngles=new Vector3(0,0,-90);
            Part("Square",-.68f-.43f,1.291f,0.22f,.063f,.003f,.063f,"151213");
            foreach(float i in new[]{-1,1})foreach(float j in new[]{-1,1})
                Band(foot,edge,new Vector3(i*.322f,.095f,j*.178f),.052f,.031f,.031f,.4f);

        }
        public void Detail(Camera cam)
        {
            RenderSettings.ambientMode=AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.52f,.49f,.455f);
            RenderSettings.fog=true;RenderSettings.fogColor=new Color(.57f,.65f,.72f);
            RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.021f;
            Ironwork();
            for(int i=0;i<mist.Length;i++)
                mist[i]=PlaneFX(Vector3.zero,Vector2.zero,new Color(.39f,.43f,.48f),3,i);
            var fx=Group("Lighting",Vector3.zero).gameObject.AddComponent<Volume>();
            fx.isGlobal=true;fx.priority=55;
            grading=ScriptableObject.CreateInstance<VolumeProfile>();fx.sharedProfile=grading;
            var b=grading.Add<Bloom>();b.intensity.Override(.44f);b.threshold.Override(.8f);b.scatter.Override(.63f);
            // Bound the input to the bloom pyramid before bright outliers spread.
            b.clamp.Override(3.5f);
            var vignette=grading.Add<Vignette>();vignette.intensity.Override(.173f);vignette.smoothness.Override(.47f);
            var tone=grading.Add<Tonemapping>();tone.mode.Override(TonemappingMode.ACES);
            var cc=grading.Add<ColorAdjustments>();cc.postExposure.Override(.26f);cc.saturation.Override(-9);cc.contrast.Override(-4);
            var cd=cam.GetUniversalAdditionalCameraData();cd.renderPostProcessing=true;cd.stopNaN=true;
            cd.antialiasing=AntialiasingMode.FastApproximateAntialiasing;
            hearth=Group("Forge light",new Vector3(0,1.28f,1.988f)).gameObject.AddComponent<Light>();
            hearth.color=new Color(1,.465f,.185f);hearth.range=5.85f;hearth.intensity=7;


            for(int i=0;i<3;i++)
                PlaneFX(new Vector3(0,1.31f,2.52f+.29f*i),new Vector2(1.97f,1.2f),Color.white,0,i*3.3f).localEulerAngles=new Vector3(i*8-4,0,0);
            PlaneFX(new Vector3(0,1.15f,2.4f),new Vector2(3,2.2f),new Color(.94f,.26f,.03f),1,11);
            var rand=new System.Random(917);
            float Rand()=>(float)rand.NextDouble();
            var coals=Group("Embers bed",Vector3.zero);
            for(int i=0;i<104;i++)
            {
                var pos=new Vector3((Rand()-.5f)*1.76f,.85f+Rand()*.11f,2.39f+Rand()*.81f);
                var coal=Shape(coals,"Coal",Read("Clinker"),charcoal,pos);
                coal.localEulerAngles=new Vector3(i*75,i*48,i*33);
                coal.localScale=Vector3.one*(.14f+Rand()*.13f);
            }
            for(int i=0;i<sparks.Length;i++)
            {
                sparks[i]=PlaneFX(Vector3.zero,new Vector2(.017f,.04f),new Color(4,1.2f,.085f),1,17);
                sparkVelocity[i]=new Vector3(Rand()*3-1.5f,Rand()*3.3f+.31f,Rand()*3-1.5f);
            }
            Batch(coals);
            Lamps(cam);
            var chain=Group("Anchor chain",U(-.68f,.418f,.22f));
            for(int i=0;i<38;i++)
            {
                float a=2*Mathf.PI*i/38;
                var link=Link(chain,forgeIron,U(.523f*Mathf.Sin(a),-.068f*Mathf.Sin(a*2+.4f),.523f*Mathf.Cos(a)),.029f,.011f,1.95f);
                link.localRotation=Quaternion.Euler(0,a*Mathf.Rad2Deg,0)*Quaternion.Euler(i%2*78,0,90);
            }
            Batch(chain);
            Shader.SetGlobalFloat("_DippedAt",-12);
        }
        public void Burst(Vector3 pos,float delay=0) { startImpact=Time.time+delay; sparkSource=pos; }
        void AnimateFire(float t)
        {
            if(!hearth)return;
            for(int i=0;i<mist.Length;i++)
            {
                float u=Mathf.Clamp01((t-steamTime-.032f*i)/1.06f);
                mist[i].localScale=Vector3.one*(.67f*Mathf.Sin(u*Mathf.PI));
                mist[i].localRotation=Quaternion.Euler(0,90,i*32);
                mist[i].position=new Vector3(-3.91f+.14f*Mathf.Sin(i*3),1.46f+u*(.62f+.023f*i),.21f+(.11f+.12f*u)*Mathf.Cos(i*5+u));
            }
            Operate(t);
            hearth.intensity=7.44f+5*pump+Mathf.Sin(t*19)*.92f+Mathf.Sin(t*7.1f)*1.2f;
            for(int i=0;i<sparks.Length;i++)
            {
                var vel=sparkVelocity[i];
                float life=Mathf.Repeat(t*.75f+i*.087f,1);
                var pos=new Vector3(vel.x*.44f+Mathf.Sin(i+t*3)*.065f,.93f+life*1.13f,2.45f+vel.z*.05f);
                float factor=1-life;
                float age=t-startImpact;
                if(age>=0 && age<.54f && i<33)
                {
                    pos=sparkSource+vel*age-Vector3.up*(4.9f*age*age);
                    factor=2*(1-age/.54f);
                }
                sparks[i].position=pos;
                sparks[i].localScale=new Vector3(.014f,.039f,1)*factor;
                sparks[i].localRotation=Quaternion.Euler(0,0,vel.x*28);
            }
        }
    }
}
