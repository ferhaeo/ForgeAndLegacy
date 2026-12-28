using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using ForgeAndLegacy;
using System.Reflection;
using Page=ForgeAndLegacy.Workshop.Page;

static class MiningBookProof
{
    public static void Run(Workshop w)
    {
        var flags=BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public;
        var begin=typeof(GUIUtility).GetMethod("BeginContainer",flags);
        var end=typeof(GUIUtility).GetMethod("Internal_EndContainer",flags);
        var args=Array.ConvertAll(begin.GetParameters(),p=>p.ParameterType==typeof(int)?(object)0:Activator.CreateInstance(p.ParameterType,true));
        var old=RenderTexture.active;
        var ev=Event.current;
        var cam=Camera.main;
        var money=w.GetComponent<PrototypeHud>().Purse;
        var book=w.Book;
        try
        {
            void Snap(string name,Page page,Ware id,int width=1280,int height=720,EventType kind=EventType.Repaint,Vector2 mouse=default)
            {
                if(name!=null)w.Browse(page,id);
                var hud=RenderTexture.GetTemporary(width,height,24);
                var frame=new Texture2D(width,height,TextureFormat.RGB24,false);
                if(name!=null){cam.targetTexture=hud;cam.Render();}
                RenderTexture.active=hud;
                GL.PushMatrix();
                GL.LoadPixelMatrix(0,width,height,0);
                var evGUI=new Event{type=kind,mousePosition=mouse};
                Event.current=evGUI;

                begin.Invoke(null,args);
                try
                {
                    Event.current=evGUI;GUI.skin=null;
                    float scale=Mathf.Min(height/720f,width/1100f);
                    float k=scale/EditorGUIUtility.pixelsPerPoint;
                    GUI.matrix=Matrix4x4.Scale(new Vector3(k,k,1));
                    GUI.BeginGroup(new Rect(-mouse.x,-mouse.y,width/scale,height/scale));
                    w.LedgerView(width/scale,height/scale);
                    GUI.EndGroup();
                }
                finally {end.Invoke(null,null);}
                GL.PopMatrix();
                RenderTexture.active=hud;
                if(name!=null) { frame.ReadPixels(new Rect(0,0,width,height),0,0);frame.Apply();
                File.WriteAllBytes("Logs/Book"+name+".png",frame.EncodeToPNG()); }
                cam.targetTexture=null;RenderTexture.active=old;
                RenderTexture.ReleaseTemporary(hud);UnityEngine.Object.Destroy(frame);
            }
            void Click(float x,float y)
            {
                var mouse=new Vector2(x,y);
                foreach(var kind in new[]{EventType.MouseDown,EventType.MouseUp,EventType.Repaint})
                    Snap(null,Page.Store,Ware.Hammer,1280,720,kind,mouse);
            }
            void Verify(bool ok,string step)
            {
                if(!ok)throw new Exception("Book click failed "+step+" k "+EditorGUIUtility.pixelsPerPoint+" active "+GUIUtility.hotControl);
                File.AppendAllText("Logs/WorkshopChecks.txt","click "+step+" OK\n");
            }
            w.Warp(new Vector3(0,.03f,-2.65f),0,12);
            var pack=w.Ores.Bag;
            pack.Restore(0,0,0,false);
            pack.Pack(new Parcel(Ware.Iron,2430));
            pack.Pack(new Parcel(Ware.Copper,2010));
            pack.Pack(new Parcel(Ware.Iron,1500));
            w.Mine.durability[1]=0;
            w.Mine.active=0;
            w.OpenLedger(true);
            w.Browse(Page.Catalog,Ware.Hammer);
            Click(1060,118);
            Verify((Page)typeof(Workshop).GetField("page",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(w)==Page.Mining,"open mining");
            Snap("Mining",Page.Mining,Ware.Iron);
            Snap("Mining1080",Page.Mining,Ware.Iron,1920,1080);
            Click(208,285);
            Verify(w.Mine.active==1,"equip spare");
            long before=money.Balance;
            Click(211,356);
            Verify(w.Mine.Life==18 && money.Balance==before-6,"repair spare");
            Click(1032,435);
            Verify(pack.Cargo.Peek(Ware.Iron).grams==1965 && pack.Cargo.Peek(Ware.Iron,1).grams==1965,"blend");
            Click(520,339);
            Click(875,437);
            Verify(pack.Cargo.items[0].ore==Ware.Copper,"prioritize");
            int was=book.Count(Ware.Copper);
            Click(1045,575);
            Verify(book.Count(Ware.Copper)==was+1 && pack.Copper==0 && book.Valid(),"transfer");
            Click(711,183);
            Snap("OreStore",Page.Mining,Ware.Iron);
            Click(867,530);
            Verify(pack.Weight==9000 && book.Valid(),"withdraw");
            Click(231,538);
            Verify(!w.AtlasOpen && w.LedgerOpen &&
                (int)typeof(Workshop).GetField("headingIndex",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(w)==3,
                "set waypoint");
            w.OpenLedger(false);
        }
        finally {cam.targetTexture=null;RenderTexture.active=old;Event.current=ev;}
    }
}
