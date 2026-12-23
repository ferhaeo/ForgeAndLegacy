using UnityEngine;
using UnityEngine.Rendering;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        void WaterEffects(Transform land)
        {
            // Spray uses gravity in world units. Nothing enters the physics simulation.
            void Jet(Vector3 origin,Vector3 velocity,float width,float duration,float scatter)
            {
                var ps=Group("Su zerrecikleri",origin,land).gameObject.AddComponent<ParticleSystem>();
                ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
                var main=ps.main;main.loop=true;main.duration=2;main.prewarm=true;
                main.maxParticles=72;main.startSpeed=0;main.startLifetime=duration;
                main.startSize=new ParticleSystem.MinMaxCurve(width*.6f,width*1.4f);
                main.startColor=new Color(.61f,.84f,.9f,.66f);
                main.gravityModifier=1;
                var shape=ps.shape;shape.radius=scatter;shape.shapeType=ParticleSystemShapeType.Sphere;
                var vel=ps.velocityOverLifetime;vel.enabled=true;
                vel.x=new ParticleSystem.MinMaxCurve(velocity.x-scatter,velocity.x+scatter);
                vel.y=new ParticleSystem.MinMaxCurve(velocity.y-scatter,velocity.y+scatter);
                vel.z=new ParticleSystem.MinMaxCurve(velocity.z-scatter,velocity.z+scatter);
                var flow=ps.emission;flow.rateOverTime=76;
                var r=ps.GetComponent<ParticleSystemRenderer>();
                r.sharedMaterial=Custom("Haze");r.shadowCastingMode=ShadowCastingMode.Off;
                r.renderMode=ParticleSystemRenderMode.Stretch;
                r.lengthScale=1.07f;r.velocityScale=.036f;
                ps.Play();
            }
            for(int i=0;i<8;i++)
            {
                var dir=U(Mathf.Cos(.785398f*i),0,Mathf.Sin(.785398f*i));
                Jet(U(0,19.52f,0)+dir*1.53f,dir*.76f+Vector3.up*.33f,.092f,.68f,.037f);
                if(i%2==0)Jet(U(0,20.67f,0)+dir*.68f,dir*.57f+Vector3.up*.45f,.089f,.56f,.026f);
            }
            Jet(U(0,21.26f,0),U(0,2.5f,0),.143f,.74f,.12f);
            for(int j=-2;j<=2;j++)
                Jet(U(291+j*.46f,6.1f,-181.37f),U(.4f,2.6f,-.73f),.33f,.65f,.45f);
        }
        public float StreamVolume(Vector3 p)
        {
            float x=p.x-Cadia.Origin,z=p.z;
            float d=Vector2.Distance(new Vector2(x,z),Vector2.zero);
            float mill=Vector2.Distance(new Vector2(x,z),new Vector2(291,-184));
            float level=Mathf.Max(.44f*Mathf.InverseLerp(38,8,mill),.23f*Mathf.InverseLerp(16,3,d));
            if(p.y>28 || z>170 || d<110)return level;
            for(int i=0;i<8;i++)
            {
                float t=i*.785398f;
                var v=new Vector2(Mathf.Cos(t),Mathf.Sin(t));
                if(Height(x+v.x*9,z+v.y*9)<6.14f)level=Mathf.Max(level,.28f);
                else if(Height(x+v.x*23,z+v.y*23)<6.14f)level=Mathf.Max(level,.14f);
            }
            return level;
        }
        readonly System.Collections.Generic.List<(Transform body,Transform left,Transform right,Vector3 center,float phase)> flock=new();
        void Swifts(Transform land)
        {
            for(int n=0;n<22;n++)
            {
                Vector3 center=n<10?U(-7,38,3):n<17?U(15,22,-210):U(-322,26,-324);
                var body=Group("Ebabil",center,land);
                var hull=new Yard(this,body);
                var feathers=Surface("","272728",.12f);
                hull.Beam(feathers,U(0,0,-.24f),U(0,0,.23f),.092f);
                hull.Q(feathers,U(0,0,.09f),U(.14f,.01f,-.31f),U(0,0,-.22f),U(-.14f,0,-.31f));
                hull.Build("Kuyruk");
                Transform Wing(int sign)
                {
                    var wing=Group("Kanat",Vector3.zero,body);
                    var blade=new Yard(this,wing);
                    blade.Q(feathers,U(0,0,-.12f),U(0,0,.16f),U(.42f*sign,.12f,.1f),U(.46f*sign,.1f,-.09f));
                    blade.Q(feathers,U(.46f*sign,.1f,-.09f),U(.42f*sign,.12f,.1f),U(.71f*sign,.06f,-.29f),U(.71f*sign,.06f,-.29f));
                    blade.Build("Kanat");
                    return wing;
                }
                flock.Add((body,Wing(-1),Wing(1),center,PickRange(0,11)));
            }
        }
        void Flight(float t)
        {
            foreach(var b in flock)
            {
                float a=t*(.22f+.046f*Mathf.Cos(b.phase))+b.phase;
                float radius=24+1.56f*b.phase;
                b.body.localPosition=b.center+U(radius*Mathf.Sin(a),b.phase+1.41f*Mathf.Sin(a*2),radius*Mathf.Cos(a));
                b.body.localRotation=Quaternion.Euler(-6*Mathf.Cos(a*2),a*Mathf.Rad2Deg+90,-18);
                float beats=7+Mathf.Sin(19*t+b.phase)*28*Mathf.Max(0,Mathf.Sin(a*4.1f));
                b.left.localRotation=Quaternion.Euler(0,0,-beats);
                b.right.localRotation=Quaternion.Euler(0,0,beats);
            }
        }
    }
}
