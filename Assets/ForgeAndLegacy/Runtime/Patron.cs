using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        public Vector3 BuyerPosition=>room.HunterPosition;
        public void StepVisitor(float dt)
        {
            if(!Outside && !Resting && !Intro && !menu)
                room.Visit(Position,shop.open || Journey.stage!=Stage.Empty || Ores.Bag.Copper>0,dt);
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
            // Finish setting the piece down before turning to the player.
            bool atRack=browsing && Vector3.SqrMagnitude(visitor.position-shelfSpot)<.0001f;
            if(atRack && !talking && !order && waitAtSpot>2.96f &&
                Vector3.Dot(visitor.forward,Vector3.right)>.994f)
                inspectSample=Mathf.MoveTowards(inspectSample,1,dt*1.09f);
            else inspectSample=Mathf.MoveTowards(inspectSample,0,dt*1.44f);
            if(inspectSample>0 && (talking || order))return;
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
            strideAngle+=advance*2*Mathf.PI/1.475f;
            float speed=advance/dt;
            walkWeight=Mathf.MoveTowards(walkWeight,speed>.01f?1:0,dt*6);
            if(walkWeight<=0 && legsAtRest)return;
            legsAtRest=walkWeight<=0;
            walkMotion??=new Motion("LaneWalk");
            float f=walkMotion.Cycle(strideAngle/(Mathf.PI*2));
            float stance=.947f;
            for(int i=0;i<2;i++)
            {
                float sign=i==0?-1:1;
                Vector3 upper=Vector3.Lerp(U(0,-1,.115f),walkMotion.Sample(f,i*5+2),walkWeight);
                Vector3 lower=Vector3.Lerp(U(0,-1,-.115f),walkMotion.Sample(f,i*5+3),walkWeight);
                upper.x*=.4f;lower.x*=.4f;
                upper.Normalize();lower.Normalize();
                var hip=Quaternion.FromToRotation(Vector3.down,upper);
                var shin=Quaternion.FromToRotation(Vector3.down,lower);
                thighs[i].localPosition=U(sign*.103f,-.051f,sign*.033f*(1-walkWeight));
                thighs[i].localRotation=hip;
                boots[i].localRotation=Quaternion.Inverse(hip)*shin;
                var toe=walkMotion.Sample(f,i*5+4);
                float pitch=walkWeight*Mathf.Clamp(-Mathf.Atan2(toe.y,toe.z)*Mathf.Rad2Deg-17,-12,57);
                boots[i].GetChild(0).localRotation=Quaternion.Inverse(shin)*Quaternion.Euler(pitch,sign*5,0);
                stance=Mathf.Max(stance,.14f-.427f*(upper.y+lower.y)+.11f*Mathf.Max(0,Mathf.Sin(pitch*Mathf.Deg2Rad)));
            }
            footHeight=stance;
        }
        bool legsAtRest;
        float footHeight=.99f;
        void WalkRhythm()
        {
            if(walkWeight<=0)return;
            float f=walkMotion.Cycle(strideAngle/(Mathf.PI*2));
            buyerHips.localPosition+=U(.016f*Mathf.Cos(strideAngle)*walkWeight,(footHeight-.988f)*walkWeight,0);
            var trunk=walkMotion.Sample(f,10);
            buyerTorso.localRotation=Quaternion.Slerp(buyerTorso.localRotation,
                Quaternion.Euler(4,trunk.y,-1.8f*Mathf.Sin(strideAngle)),walkWeight);
            for(int i=0;i<2;i++)
            {
                var forearm=walkMotion.Sample(f,i*5+1);
                var upper=walkMotion.Sample(f,i*5);
                upper.x=(i*2-1)*Mathf.Max(.195f,Mathf.Abs(upper.x));
                var q=Quaternion.FromToRotation(Vector3.down,upper);
                var arm=arms[i];
                arm.upper.localRotation=Quaternion.Slerp(arm.upper.localRotation,Quaternion.Inverse(buyerTorso.localRotation)*q,walkWeight);
                arm.lower.localRotation=Quaternion.Slerp(arm.lower.localRotation,Quaternion.Inverse(q)*Quaternion.FromToRotation(Vector3.down,forearm),walkWeight);
            }
        }
    }
}
