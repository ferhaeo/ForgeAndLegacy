using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        Transform dispatch;
        GameObject broadsheet;
        public Vector3 PostPoint=>dispatch.position;
        public bool PaperVisible=>broadsheet && broadsheet.activeInHierarchy;
        // A separate transform keeps the paper out of the batch of permanent shop fixtures.
        void PostBoard(Yard y,float b)
        {
            var timber=Surface("Timber","73452D",.12f);
            for(int side=-1;side<=1;side+=2)
                y.Box(ironBand,2.024f+.401f*side,1.99f,b+.85f,.05f,.074f,.794f);
            outerSign=ShopBoard(y.land,y.P(2.024f,1.70f,b+1.23f),y.rot);
            float x=-1.94f,z=b+.46f;
            y.Box(timber,x,1.52f,z,1.19f,1.54f,.12f);
            for(int s=-1;s<=1;s+=2)
            {
                y.Box(ironBand,x+s*.56f,1.52f,z+.061f,.04f,1.59f,.054f);
                y.Box(timber,x,1.52f+s*.752f,z+.045f,1.26f,.092f,.114f);
            }
            dispatch=Group("Sabah ilanı",y.P(x,1.52f,z+.09f),y.land);
            dispatch.localRotation=y.rot;
            var sheet=Group("Günlük havadis",Vector3.zero,dispatch);
            broadsheet=sheet.gameObject;
            var id=GameIdentity.Current;
            var parchment=new Material(Surface("","FFFFFF",.025f));
            paints.Add("PostedEdition",parchment);
            parchment.mainTexture=id.newspaper?id.newspaper:Resources.Load<Texture2D>("Cadia/MorningPost");
            var drawing=PostInk("PostedDrawing",id.engravings?id.engravings:Resources.Load<Texture2D>("Cadia/Woodcuts"));
            var title=Resources.Load<Font>("Cadia/PirataOne");
            var prose=Resources.Load<Font>("Cadia/Caudex");
            var type=PostInk("PostedTitle",title.material.mainTexture);
            var body=PostInk("PostedText",prose.material.mainTexture);
            var page=PrintQuad(sheet,parchment,0,0,.88f,1.2f);
            page.uv=PrintUV(new Rect(811f/1672,92f/941,524f/1672,769f/941));
            woodcut=PrintQuad(sheet,drawing,.147f,.007f,.39f,.26f);
            printName=SetType(sheet,title,type,.45f,.016f);
            printDay=SetType(sheet,prose,body,.335f,.0069f);
            printHeadline=SetType(sheet,title,type,-.052f,.0105f);
            printStory=SetType(sheet,prose,body,-.239f,.0069f);
            printHeadline.color=Tint("7B2417");
            printStory.lineSpacing=.91f;
            for(int i=0;i<2;i++)Rod(sheet,U(i==0?-.39f:.39f,.56f,0),U(i==0?-.39f:.39f,.56f,.033f),.021f,ironBand);
            foreach(var part in sheet.GetComponentsInChildren<Renderer>())
                part.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            broadsheet.SetActive(false);
        }
        TextMesh printName,printDay,printHeadline,printStory;
        WorldEvents printedWorld;
        long printedDay;
        Mesh woodcut;
        Material PostInk(string key,Texture tex)
        {
            var mat=new Material(Custom("Lettering")){mainTexture=tex};
            paints.Add(key,mat);
            return mat;
        }
        static Vector2[] PrintUV(Rect a)=>new[]{a.min,new Vector2(a.xMax,a.yMin),a.max,new Vector2(a.xMin,a.yMax)};
        Mesh PrintQuad(Transform sheet,Material material,float y,float z,float width,float height)
        {
            var t=Group("Baskı",U(0,y,z),sheet);
            var mesh=new Mesh{name="Duvar ilanı"};
            float a=width/2,b=height/2;
            mesh.vertices=new[]{U(a,-b,0),U(-a,-b,0),U(-a,b,0),U(a,b,0)};
            mesh.triangles=new[]{0,2,1,0,3,2};
            mesh.normals=new[]{Vector3.forward,Vector3.forward,Vector3.forward,Vector3.forward};
            var dye=Tint("442611");
            mesh.colors=new[]{dye,dye,dye,dye};
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;
            generated.Add(mesh);
            return mesh;
        }
        TextMesh SetType(Transform sheet,Font font,Material material,float y,float size)
        {
            var t=Group("Dizgi",U(0,y,.009f),sheet);
            t.localRotation=Quaternion.Euler(0,180,0);
            var line=t.gameObject.AddComponent<TextMesh>();
            line.font=font;
            line.fontSize=64;
            line.characterSize=size;
            line.anchor=TextAnchor.MiddleCenter;
            line.alignment=TextAlignment.Center;
            line.color=Tint("391D10");
            line.GetComponent<MeshRenderer>().sharedMaterial=material;
            return line;
        }
        static void Typeset(TextMesh line,string text,float width,float height)
        {
            line.text=text;
            var size=line.GetComponent<MeshRenderer>().localBounds.size;
            float scale=Mathf.Min(1,width/Mathf.Max(.001f,size.x),height/Mathf.Max(.001f,size.y));
            line.transform.localScale=Vector3.one*scale;
        }
        public void DisplayPost(WorldEvents world)
        {
            if(!broadsheet)return;
            long issue=CityCalendar.IssueAt(world.Minute);
            if(world==printedWorld && issue==printedDay)return;
            printedWorld=world;printedDay=issue;
            broadsheet.SetActive(issue>0);
            if(issue==0)return;
            var g=new Gazette(world,issue);
            int n=g.Art;
            woodcut.uv=PrintUV(new Rect((n%3+.004f)/3,1-(n/3+1-.006f)/3,.992f/3,.988f/3));
            Typeset(printName,GameIdentity.Current.gazetteName,.75f,.166f);
            Typeset(printDay,CityCalendar.Date(issue),.74f,.069f);
            Typeset(printHeadline,g.Head,.76f,.095f);
            string description="";
            int count=0;
            foreach(string word in g.Body.Split(' '))
            {
                if(count+word.Length>34){description+="\n";count=0;}
                if(count!=0){description+=" ";count++;}
                description+=word;count+=word.Length;
            }
            Typeset(printStory,description,.74f,.263f);
        }
        public bool FacingPost(Vector3 eye,Vector3 look)
        {
            if(!dispatch || !dispatch.gameObject.activeInHierarchy)return false;
            Vector3 delta=PostPoint-eye;
            return delta.sqrMagnitude<8.41f && Vector3.Dot(delta,dispatch.forward)<-.12f &&
                Vector3.Dot(delta.normalized,look)>.86f &&
                !Physics.Linecast(eye,PostPoint,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        }
    }
    public sealed partial class Workshop
    {
        bool LookingAtPost=>Outside && Underground<0 && !Isometric && captured && !flying &&
            room.FacingPost(view.transform.position,view.transform.forward);
        long LatestIssue=>CityCalendar.IssueAt(hud.Clock.Events.Minute);
        bool seekPost;
        Gazette edition;
        void ReadPost()
        {
            if(LatestIssue==0){Tell("Kâtip çırağı ilk ilanı sabah yedide asacak.");return;}
            seekPost=false;
            tale.lastIssue=LatestIssue;
            edition=new Gazette(hud.Clock.Events,LatestIssue);
            ShowSheet(Sheet.Press);
        }
        void GuideToPost()
        {
            seekPost=true;tale.tracking=0;headingIndex=0;
            ShowSheet(Sheet.None);
            Tell(Outside?"Atölyenin kapısındaki kâğıda bak ve R ile oku.":"R ile dışarı çık. Kapıya dönüp asılı ilana bak.");
        }
    }
}
