using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        const float Standing=1.8f, Ducking=1.12f;
        float liftSpeed;
        bool crouchHeld;
        bool Low => crouchHeld || player.height<Standing-.01f;
        bool ControlHeld => Held(KeyCode.LeftControl) || (secondaryCtrl && Input.GetKey(KeyCode.RightControl));

        void Stance(float height)
        {
            if(Mathf.Abs(player.height-height)<.001f)return;
            player.height=height;
            player.center=Vector3.up*(height*.5f);
            // Keep the silhouette and the camera inside the same clearance.
            var s=marker.transform.localScale;
            s.y=smithHeight*height/Standing;
            marker.transform.localScale=s;
        }
        float smithHeight;
        bool ClearHead(float height)
        {
            var up=Vector3.up;
            return !Physics.CheckCapsule(Position+up*(player.height-player.radius),
                Position+up*(height-player.radius),player.radius-.005f,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        }
        bool TryJump()
        {
            if(Hitched){Tell("Önce arabayı bırak   /   J");return false;}
            if(Low || !player.isGrounded || liftSpeed>0 || !ClearHead(Standing+.12f))return false;
            float power=Ores.Bag.SpeedFactor;
            float cost=14+20*(1-power);
            if(!endless && energy<cost){Tell("Biraz soluklan");return false;}
            if(!endless)energy-=cost;
            liftSpeed=5.45f*Mathf.Sqrt(power);
            return true;
        }
        void Walk(Vector3 dir,float dt)
        {
            float next=Mathf.MoveTowards(player.height,crouchHeld?Ducking:Standing,dt*4.6f);
            if(next<player.height || (next>player.height && ClearHead(next)))Stance(next);
            if(player.isGrounded && liftSpeed<=0)liftSpeed=-2;
            else liftSpeed=Mathf.Max(liftSpeed-17*dt,-32);
            float rate=Low?.49f:pace;
            float tow=Hitched?.81f-.012f*Mine.cart.items.Count:1;
            var planar=player.transform.TransformDirection(dir)*(3.3f*Ores.Bag.SpeedFactor*rate*tow);
            var flags=player.Move((planar+Vector3.up*liftSpeed)*dt);
            if((flags&CollisionFlags.Above)!=0 && liftSpeed>0)liftSpeed=0;
            if((flags&CollisionFlags.Below)!=0 && liftSpeed<0)liftSpeed=-2;
        }
    }
}