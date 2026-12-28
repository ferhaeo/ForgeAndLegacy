using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        readonly List<Light> lampsOut=new();
        Material windows,litWick;
        void PostLamp(Yard y,float x,float z,float yaw,bool post=true)
        {
            float h=Height(x,z);
            y.At(x,h,z,yaw);
            if(post)
            {
                y.Box(joist,0,1.91f,0,.18f,4.19f,.18f,true);
                y.Box(foundation,0,.31f,0,.41f,1.28f,.41f);
                y.Box(ironBand,0,.98f,0,.29f,.17f,.29f);
            }
            y.Box(joist,0,3.74f,.51f,.17f,.18f,1.38f);
            y.Beam(ironBand,U(0,3,0),U(0,3.74f,.77f),.082f);
            y.Box(ironBand,0,3.53f,1.04f,.045f,.57f,.045f);
            y.Box(litWick,0,3.04f,1.04f,.31f,.48f,.31f);
            y.Box(ironBand,0,2.76f,1.04f,.39f,.09f,.39f);
            y.Drum(ironBand,0,3.28f,1.04f,.332f,.064f,.206f,4);
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
                y.Box(ironBand,.155f*i,3.03f,1.04f+.155f*j,.036f,.58f,.036f);
            var lamp=Group("Fener",y.P(0,2.95f,1.04f),y.land).gameObject.AddComponent<Light>();
            lamp.type=LightType.Point;
            lamp.color=new Color(1,.54f,.19f);lamp.range=9;lamp.intensity=0;
            lampsOut.Add(lamp);
        }
        void Cart(Yard y,float x,float z,float yaw,bool cargo)
        {
            y.At(x,Height(x,z),z,yaw);
            y.Box(board,0,.84f,0,1.37f,.18f,2.26f,true);
            y.Box(ironBand,0,.64f,0,2.13f,.14f,.19f);
            for(int s=-1;s<=1;s+=2)
            {
                y.Beam(joist,U(.46f*s,.78f,-1.19f),U(.44f*s,.21f,3.16f),.137f);
                for(int i=0;i<3;i++)
                {
                    y.Box(board,s*.693f,1.03f+i*.186f,0,.095f,.16f,2.38f);
                    y.Box(board,0,1.03f+i*.186f,-1.14f,1.45f,.16f,.092f);
                }
                for(int j=-1;j<=1;j+=2)y.Box(joist,.76f*s,1.12f,.93f*j,.107f,.86f,.15f);
                Vector3 P(int j,float r)=>U(.91f*s,.67f+Mathf.Sin(j*Mathf.PI/10)*r,Mathf.Cos(j*Mathf.PI/10)*r);
                for(int j=0;j<20;j++)
                {
                    y.Beam(ironBand,P(j,.68f),P(j+1,.68f),.056f,.12f);
                    y.Beam(joist,P(j,.615f),P(j+1,.615f),.105f);
                    if(j%2==0)y.Beam(board,P(j,0),P(j,.59f),.067f);
                }
                y.Box(joist,.91f*s,.67f,0,.18f,.21f,.21f);
            }
            if(cargo)for(int j=0;j<2;j++)Prop("Crate",y.land,y.P(.02f,1.143f,j==0?-.481f:.59f),1.04f,U(0,yaw+8*j,0),3);
        }
        void StallFront(Yard y,float x,float z,float yaw,int variety)
        {
            y.At(x,17,z,yaw);
            bool west=x < -20 && x > -58;
            Material fabric=variety%3==0?burgundy:variety%3==1?teal:straw;
            for(int i=0;i<9;i++)
            {
                float u=(i-4.5f)*.69f;
                var cloth=west?Awning(variety,i):i%3==0?straw:fabric;
                for(int j=0;j<5;j++)
                {
                    Vector3 Fold(int k,float dx)
                    {
                        float t=k*.2f;
                        return U(u+dx,3.55f-.88f*t-.279f*Mathf.Sin(t*3.14159f)+.066f*Mathf.Sin(u+dx),2.89f*t);
                    }
                    y.Q(cloth,Fold(j,0),Fold(j,.69f),Fold(j+1,.69f),Fold(j+1,0));
                    if(west && j==4)
                    {
                        var binding=Surface("Linen",variety==1?"A44126":"D4A14E",.14f);
                        Vector3 Skirt(int k,float v)
                        {
                            float sag=.049f*Mathf.Sin(k*Mathf.PI/7);
                            return Fold(5,k*.69f/7)+U(0,-v*(.243f+sag),.074f*v);
                        }
                        for(int k=0;k<7;k++)
                        {
                            y.Q(cloth,Skirt(k,0),Skirt(k+1,0),Skirt(k+1,.89f),Skirt(k,.89f));
                            y.Q(binding,Skirt(k,.89f),Skirt(k+1,.89f),Skirt(k+1,1),Skirt(k,1));
                        }
                    }
                    else if(j==4)y.Q(cloth,Fold(5,0),Fold(5,.69f),Fold(5,.68f)+U(0,-.31f,.09f),Fold(5,0)+U(0,-.32f,.09f));
                }
            }
            y.Box(joist,0,2.63f,2.81f,6.48f,.115f,.135f);
            for(int s=-1;s<=1;s+=2)
            {
                y.Box(joist,2.93f*s,1.46f,2.71f,.14f,2.98f,.16f,true);
                y.Beam(joist,U(2.93f*s,2.08f,2.71f),U(2.39f*s,2.68f,2.71f),.11f);
                y.Beam(board,U(2.93f*s,2.56f,2.76f),U(2.93f*s,3.43f,0),.115f);
            }
            y.Box(joist,0,.49f,1.75f,4.86f,.94f,1.26f,true);
            y.Box(board,0,.991f,1.75f,5.17f,.136f,1.42f);
            if(west)
            {
                DressCounter(y,variety);
                return;
            }
            for(int i=-2;i<=2;i++)
            {
                if(variety%2==1)
                {
                    var mat=i%2==0?redTile:foundation;
                    y.Drum(mat,i,1.04f,1.59f,.13f,.32f,.34f);
                    y.Drum(mat,i,1.38f,1.59f,.32f,.121f,.23f);
                    y.Drum(mat,i,1.61f,1.59f,.09f,.145f,.12f);
                    y.Drum(panes,i,1.73f,1.59f,.1f,.095f,.014f);
                }
                else
                {
                    var rolls=Form(y.land,i%2==0?teal:i>0?straw:burgundy,y.P(i,1.288f,1.33f),
                        new[]{R(0,.192f,.192f),R(.09f,.211f,.211f),R(.89f,.204f,.204f),R(.95f,.174f,.174f),R(.96f,0,0)},16);
                    rolls.localRotation=y.rot*Quaternion.Euler(90,0,0);
                }
            }
        }
        void TrailSign(Yard y,float x,float z,float turn,string legend)
        {
            var h=Height(x,z);
            y.At(x,h,z,turn);
            y.Box(joist,0,1.27f,0,.17f,2.97f,.17f,true);
            y.Box(joist,0,2.33f,0,2.39f,.71f,.16f);
            var label=Group("Güzergâh",y.P(0,2.32f,-.095f),y.land);
            label.localRotation=y.rot;
            var text=label.gameObject.AddComponent<TextMesh>();
            text.fontSize=68;text.characterSize=.051f;
            text.color=new Color(1,.86f,.57f);
            text.anchor=TextAnchor.MiddleCenter;text.text=legend;Ink(text);
        }
        void Dusk(float daylight)
        {
            float level=1-daylight;
            windows.SetColor("_EmissionColor",new Color(1.61f,.57f,.088f)*level);
            litWick.SetColor("_EmissionColor",new Color(5.2f,1.9f,.37f)*(.24f+.9f*level));
            foreach(var light in lampsOut)light.intensity=level*6.4f+.26f;
        }
        void Chimney(Transform land,Vector3 p,int index)
        {
            var ash=Group("Ocak dumanı",p,land).gameObject.AddComponent<ParticleSystem>();
            ash.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=ash.main;
            main.loop=true;main.duration=10;main.startLifetime=new ParticleSystem.MinMaxCurve(4.6f,7.1f);
            main.simulationSpace=ParticleSystemSimulationSpace.Local;
            main.startSize=index==0?2.3f:1.18f;
            main.startSpeed=0;main.startRotation=new ParticleSystem.MinMaxCurve(0,6.2f);
            main.startColor=new Color(.64f,.61f,.59f,index==0?.39f:.28f);
            main.maxParticles=58;main.prewarm=true;
            var module=ash.emission;module.rateOverTime=5;
            var shape=ash.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.282f;
            var life=ash.colorOverLifetime;life.enabled=true;
            var gradient=new Gradient();
            gradient.SetKeys(new[]{new GradientColorKey(new Color(.36f,.32f,.31f),0),new GradientColorKey(Color.white,1)},
                new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(1,.11f),new GradientAlphaKey(.46f,.46f),new GradientAlphaKey(0,1)});
            life.color=gradient;
            var vel=ash.velocityOverLifetime;vel.enabled=true;vel.x=new ParticleSystem.MinMaxCurve(.53f,1.52f);
            vel.y=new ParticleSystem.MinMaxCurve(1.32f,2.07f);vel.z=new ParticleSystem.MinMaxCurve(.21f,.62f);
            var grow=ash.sizeOverLifetime;grow.enabled=true;
            grow.size=new ParticleSystem.MinMaxCurve(3.45f,AnimationCurve.Linear(0,.13f,1,1));
            var sprite=ash.GetComponent<ParticleSystemRenderer>();
            sprite.sharedMaterial=Custom("Haze");sprite.shadowCastingMode=ShadowCastingMode.Off;
            ash.Play();
        }
        void Streets(Yard y)
        {
            litWick=Surface("","FFBA63",.41f);litWick.EnableKeyword("_EMISSION");
            for(int s=-1;s<=1;s+=2)
            {
                foreach(float i in new[]{12.43f,30,47,71,88,103,123})
                {
                    float b=i<20?11.14f:4.28f;
                    PostLamp(y,s*i,s*b,s>0?180:0);
                    PostLamp(y,-s*b,s*i,s>0?90:-90);
                }
                for(int n=0;n<3;n++)PostLamp(y,s*4.08f,-235+(n-1)*26,s>0?-90:90);
                PostLamp(y,346+s*5.4f,294,s>0?-90:90);
            }
            PostLamp(y,-62.55f,-5.61f,0,false);
            StallFront(y,-48.76f,-5.66f,0,1);
            StallFront(y,-48.9f,5.66f,180,2);
            StallFront(y,-38.55f,5.66f,180,3);
            StallFront(y,-28.63f,-5.68f,0,0);
            StallFront(y,28.67f,5.76f,180,2);
            StallFront(y,5.66f,26.5f,-90,1);
            StallFront(y,-5.66f,-27,90,0);
            Cart(y,-54.81f,3.37f,99,true);Cart(y,-35,-3.86f,81,false);
            Cart(y,-19,7.4f,32,true);Cart(y,22,-12,169,true);
            Cart(y,3.68f,-47,7,false);Cart(y,-4.02f,73,187,true);
            Cart(y,216,84,42,true);Cart(y,-344,149,184,true);
            Cart(y,303,-162,5,true);Cart(y,-27,391,160,false);
            for(int i=0;i<stacks.Count;i++)Chimney(y.land,stacks[i],i);
            TrailSign(y,-6.34f,84,0,"DEMİR");
            TrailSign(y,-84,6.9f,-90,"BAKIR");
            TrailSign(y,82,7,90,"ÇİFTLİK");
            TrailSign(y,6.95f,-84,180,"GÜNEY");
            TrailSign(y,-78,-5.7f,90,"PAZAR");
            TrailSign(y,130,-5,90,"DEĞİRMEN");
            TrailSign(y,206,77,-36,"KALE");
            TrailSign(y,-15,-358,163,"GÖL");
            TrailSign(y,6.76f,-270,180,"CADIA");
            y.Build("Sokaklar");
        }
    }
}
