using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        public Vector3 BuyerPosition=>room.HunterPosition;
        public void StepVisitor(float dt)
        {
            if(!Outside && !Resting && !Intro && !menu)
                room.Visit(Position,Journey.stage!=Stage.Empty || Ores.Bag.Copper>0,dt);
        }
    }

    public sealed partial class WorkshopArt
    {
        readonly Transform[] thighs=new Transform[2],boots=new Transform[2];
        Transform visitor;
        public Vector3 HunterPosition=>visitor.position;
        readonly Vector3 doorSpot=new Vector3(2.32f,0,-1.42f);
        readonly Vector3 shelfSpot=new Vector3(2.32f,0,.594f);
        bool browsing;
        float waitAtSpot=8.1f, strideAngle, walkWeight;
        public void Visit(Vector3 viewer,bool order,float dt)
        {
            if(dt<=0)return;
            Vector3 delta=viewer-visitor.position;delta.y=0;
            float distance=delta.magnitude;
            bool talking=distance<1.75f;
            if(order)browsing=false;
            if(talking)waitAtSpot=5.5f;
            else if(!order && (waitAtSpot-=dt)<=0)
            {
                browsing=!browsing;
                waitAtSpot=browsing?8.75f:15.2f;
            }
            var target=browsing?shelfSpot:doorSpot;
            Vector3 toGoal=target-visitor.position;
            bool move=!talking && toGoal.sqrMagnitude>.00001f;
            var facing=move?toGoal:talking?delta:browsing?Vector3.right:U(-1,0,.28f);
            if(facing.sqrMagnitude>.000001f)
                visitor.rotation=Quaternion.RotateTowards(visitor.rotation,Quaternion.LookRotation(facing),dt*166);
            var prior=visitor.position;
            if(move && Vector3.Dot(toGoal.normalized,visitor.forward)>.98f)
                visitor.position=Vector3.MoveTowards(prior,target,.946f*dt);
            float advance=Vector3.Distance(prior,visitor.position);
            strideAngle+=advance*Mathf.PI/.504f;
            float speed=advance/dt;
            walkWeight=Mathf.MoveTowards(walkWeight,speed>.01f?1:0,dt*6);
            // Solve the knee angle from the hip and the planted heel.
            float bob=-.027f*walkWeight*Mathf.Pow(Mathf.Sin(strideAngle),2);
            for(int i=0;i<2;i++)
            {
                float s=i==0?-1:1;
                float step=strideAngle+i*Mathf.PI;
                float reach=Mathf.Sin(step)*.198f*walkWeight;
                float lift=Mathf.Pow(Mathf.Max(0,Mathf.Cos(step)),2)*.093f*walkWeight;
                const float len=.427f;
                float length=.847f+bob-lift;
                float knee=Mathf.Acos(Mathf.Clamp(Mathf.Sqrt(length*length+reach*reach)/(2*len),0,1));
                float bend=-Mathf.Atan2(reach,length)-knee;
                thighs[i].localPosition=U(s*.113f,.939f+bob,s*.048f*(1-walkWeight));
                thighs[i].localRotation=Quaternion.Euler(Mathf.Rad2Deg*bend,0,0);
                var shin=boots[i];
                shin.localRotation=Quaternion.Euler(Mathf.Rad2Deg*2*knee,0,0);
                shin.Find("Boot").localRotation=Quaternion.Euler(-Mathf.Rad2Deg*(bend+2*knee)+lift*116,0,0);
            }
        }
        void WalkingLeg(Transform root,int side,Material pants,Material leather)
        {
            int i=(side+1)/2;
            var thigh=thighs[i]=Group("Hip",U(.113f*side,.939f,.048f*side),root);
            Form(thigh,pants,Vector3.zero,new[]{R(-.47f,.054f,.061f),R(-.42f,.082f,.083f),R(-.382f,.09f,.1f),
                R(-.201f,.101f,.116f),R(.013f,.106f,.124f)},28,1,.024f);
            var shin=boots[i]=Group("Knee",U(0,-.427f,0),thigh);
            Form(shin,pants,Vector3.zero,new[]{R(-.235f,.066f,.068f),R(-.103f,.084f,.089f),
                R(-.065f,.076f,.078f),R(.018f,.082f,.089f),R(.054f,.04f,.054f)},28,1,.022f);
            Form(shin,leather,Vector3.zero,new[]{R(-.437f,.064f,.069f),R(-.34f,.069f,.078f),R(-.20f,.086f,.095f),R(-.122f,.092f,.098f)},26,.8f);
            Band(shin,hide,U(0,-.142f,0),.05f,.095f,.102f);
            var foot=Group("Boot",U(0,-.427f,0),shin);
            Form(foot,leather,Vector3.zero,new[]{R(-.067f,.079f,.156f,0,.058f),R(-.004f,.08f,.152f,0,.055f),
                R(.044f,.073f,.107f,0,.028f),R(.098f,.067f,.079f)},28,.75f);
            Band(foot,black,U(0,-.069f,.056f),.037f,.084f,.159f,.64f);
        }
        void WalkRhythm()
        {
            if(walkWeight<=0)return;
            float swing=Mathf.Sin(strideAngle)*walkWeight;
            buyerTorso.localPosition+=U(.019f*Mathf.Cos(strideAngle)*walkWeight,-.027f*swing*swing,0);
            buyerTorso.localRotation*=Quaternion.Euler(3*walkWeight,6*swing,-2.1f*swing);
            for(int i=0;i<2;i++)
            {
                arms[i].upper.localRotation*=Quaternion.Euler((i==0?1:-1)*swing*25,0,0);
            }
        }
    }
}
