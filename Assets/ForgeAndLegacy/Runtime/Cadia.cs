using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace ForgeAndLegacy
{
    // All design coordinates are metres from the fountain. The workshop scene
    // remains at the original origin, in a separate physics space from the valley.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Cadia
    {
        public const float Origin=2000, Water=6, Half=500;
        public const string Build="0.7.0";
        public static Vector3 Point(float x,float y,float z)=>new Vector3(x+Origin,y,z);
        public static Vector3 Door=>Point(-61,17,-5.7f);
        public static Vector3 Start=>Point(-61,17.08f,-3.15f);
        public static bool Inside(float x,float z)=>Mathf.Abs(x-Origin)<=Half && Mathf.Abs(z)<=Half;
        public static bool Deck(float x,float z)
        {
            x-=Origin;
            return Mathf.Abs(x)<4.05f && Mathf.Abs(z+235)<31.6f ||
                   Mathf.Abs(x-370)<2.64f && Mathf.Abs(z+230)<31.6f;
        }
        public readonly struct Deposit
        {
            public readonly string id;
            public readonly Ware mineral;
            public readonly float x,z;
            public Deposit(string key,Ware ore,float x,float z)
            {id=key; mineral=ore; this.x=x; this.z=z;}
        }
        // Preserve IDs across world edits. Only the v1 importer uses the original order.
        public static readonly Deposit[] Mines={
            new("brook-1",Ware.Copper,-350,155),new("brook-2",Ware.Copper,-355.5f,154),new("brook-3",Ware.Copper,-344,157),
            new("ridge-1",Ware.Iron,-35,398),new("ridge-2",Ware.Iron,-41,397),new("ridge-3",Ware.Iron,-29,397),
            new("brook-east",Ware.Silver,-341,151),new("ridge-west",Ware.Gold,-44,390),
            new("deep-1",Ware.Diamond,268,226),new("deep-2",Ware.Gold,263,227),
            new("deep-3",Ware.Silver,272,228),new("ridge-cu",Ware.Copper,-26,390),
            new("adit-brook-1",Ware.Copper,0,0),new("adit-brook-2",Ware.Silver,0,0),new("adit-brook-3",Ware.Copper,0,0),new("adit-brook-4",Ware.Copper,0,0),new("adit-brook-5",Ware.Silver,0,0),new("adit-brook-6",Ware.Copper,0,0),
            new("adit-ridge-1",Ware.Iron,0,0),new("adit-ridge-2",Ware.Copper,0,0),new("adit-ridge-3",Ware.Iron,0,0),new("adit-ridge-4",Ware.Iron,0,0),new("adit-ridge-5",Ware.Copper,0,0),new("adit-ridge-6",Ware.Iron,0,0),
            new("adit-deep-1",Ware.Silver,0,0),new("adit-deep-2",Ware.Gold,0,0),new("adit-deep-3",Ware.Silver,0,0),new("adit-deep-4",Ware.Diamond,0,0),new("adit-deep-5",Ware.Gold,0,0),new("adit-deep-6",Ware.Diamond,0,0)
        };
        public static readonly string[] Legacy={"brook-1","brook-2","brook-3","ridge-1","ridge-2","ridge-3"};
        public static readonly string[] Names={"Atölye","Pazar","Bakır Madeni","Demir Madeni","Kale","Çiftlikler","Değirmen","Taş Köprü","Göl Kıyısı","Derin Maden"};
        public static readonly Vector2[] Places={
            new(-61,-3.15f),new(0,0),new(-350,152),new(-35,395),new(346,316),
            new(209,72),new(294,-174),new(0,-235),new(-246,-330),new(274,223)
        };
    }

    public sealed partial class WorkshopArt
    {
        TerrainData relief;
        TerrainLayer[] soils;
        Material oldSky,sky;
        byte[] field;
        const int Grid=1024;
        const int MaskStart=(Grid+1)*(Grid+1)*2;
        public Vector3[] Sites {get;}=new Vector3[Cadia.Mines.Length];
        public float Height(float x,float z)=>relief.GetInterpolatedHeight(Mathf.Clamp01(.5f+x*.001f),Mathf.Clamp01(.5f+z*.001f));
        float Weight(float x,float z,int layer)
        {
            int index=Mathf.Clamp((int)((x+500)*1.024f),0,1023)+Grid*Mathf.Clamp((int)((z+500)*1.024f),0,1023);
            return field[MaskStart+index*4+layer]*(1f/255);
        }
        void Ground(Transform land)
        {
            field=Resources.Load<TextAsset>("Cadia/Relief").bytes;
            if(field.Length!=MaskStart+Grid*Grid*4) throw new InvalidOperationException("Cadia relief size");
            relief=new TerrainData{name="Cadia | 1000 m",heightmapResolution=1025,alphamapResolution=1024,baseMapResolution=1024};
            relief.size=U(1000,256,1000);
            var heights=new float[Grid+1,Grid+1];
            int q=0;
            for(int z=0;z<=Grid;z++)for(int x=0;x<=Grid;x++)
            {
                heights[z,x]=(field[q]+256*field[q+1])*(1f/65536);
                q+=2;
            }
            relief.SetHeights(0,0,heights);
            soils=new TerrainLayer[4];
            int[] ids={11,12,10,8};
            float[] scales={4.4f,3.1f,2.15f,5.7f};
            for(int j=0;j<4;j++)
            {
                var key="Cadia/P"+ids[j];
                soils[j]=new TerrainLayer{
                    name=key,diffuseTexture=Resources.Load<Texture2D>(key),
                    normalMapTexture=Resources.Load<Texture2D>(key+"Normal"),
                    tileSize=Vector2.one*scales[j],smoothness=.11f,normalScale=.83f
                };
            }
            soils[0].diffuseRemapMax=new Vector4(.54f,1.16f,.54f,1); soils[3].diffuseRemapMax=new Vector4(.84f,.98f,1.21f,1);relief.terrainLayers=soils;
            var weights=new float[Grid,Grid,4];
            for(int z=0;z<Grid;z++)for(int x=0;x<Grid;x++)
            {
                float inv=1f/Mathf.Max(1,field[q]+field[q+1]+field[q+2]+field[q+3]);
                for(int j=0;j<4;j++) weights[z,x,j]=field[q++]*inv;
            }
            relief.SetAlphamaps(0,0,weights);
            var ground=Terrain.CreateTerrainGameObject(relief);
            ground.name="Cadia Highlands";
            ground.transform.SetParent(land,false);
            ground.transform.localPosition=U(-500,0,-500);
            var terrain=ground.GetComponent<Terrain>();
            terrain.materialTemplate=Resources.Load<Material>("CadiaTerrain");
            terrain.heightmapPixelError=3;
            terrain.basemapDistance=285;
            terrain.drawInstanced=false;
            terrain.allowAutoConnect=false;
            terrain.shadowCastingMode=ShadowCastingMode.TwoSided;
            terrain.Flush();
            oldSky=RenderSettings.skybox;
            sky=Custom("HighSkies");
            for(int i=0;i<Sites.Length;i++)
            {
                var site=Cadia.Mines[i];
                if(i<Gallery.First)Sites[i]=U(site.x,Height(site.x,site.z),site.z);
                else
                {
                    int n=(i-Gallery.First)/Gallery.Slots;
                    Sites[i]=Gallery.Origin(n)+Gallery.Site(n,(i-Gallery.First)%Gallery.Slots)-Vector3.right*Cadia.Origin;
                }
            }
            var river=Group("Deren • river and lake",U(0,Cadia.Water,0),land);
            var surface=new Mesh { name="Water", vertices=new[]{U(-500,0,-500),U(-500,0,500),U(500,0,500),U(500,0,-500)},triangles=new[]{0,1,2,0,2,3} };
            generated.Add(surface);
            var water=Custom("River");
            water.SetTexture("_Ripples",Resources.Load<Texture2D>("Cadia/P8Normal"));
            Shape(river,"Current",surface,water,Vector3.zero).GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        }
        public void ChangeSky(bool outdoors)
        {
            RenderSettings.skybox=outdoors?sky:oldSky;
            RenderSettings.fogMode=FogMode.ExponentialSquared;
            RenderSettings.fogDensity=.00151f;
        }
        void DisposeLand()
        {
            if(RenderSettings.skybox==sky) RenderSettings.skybox=oldSky;
            foreach(var leaf in fronds)Object.Destroy(leaf); if(relief) Object.Destroy(relief);
            if(soils!=null)foreach(var layer in soils) if(layer)Object.Destroy(layer);
        }
    }
}
