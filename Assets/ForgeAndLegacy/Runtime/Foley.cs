using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        AudioSource effect, hearthLoop, outdoorLoop, score;
        AudioSource birds,waterLoop;
        float delay;
        AudioSource footAudio;
        bool contact, pickBlow;
        Vector3 contactPoint;
        void SoundSetup()
        {
            if(!view.GetComponent<AudioListener>())view.gameObject.AddComponent<AudioListener>();
            effect=gameObject.AddComponent<AudioSource>();
            effect.playOnAwake=false;
            footAudio=gameObject.AddComponent<AudioSource>();
            footAudio.playOnAwake=false;
            var mix=GameIdentity.Current;
            AudioSource Loop(string id,float level,GameIdentity.SoundLayer layer=null)
            {
                var a=gameObject.AddComponent<AudioSource>();
                a.clip=layer!=null && layer.clip?layer.clip:Resources.Load<AudioClip>("Cadia/"+id);
                a.volume=level*(layer?.gain??1);a.loop=true;a.Play();return a;
            }
            hearthLoop=Loop("Hearth",.15f,mix.fire);
            outdoorLoop=Loop("Wind",0,mix.wind);
            birds=Loop("Swallows",0,mix.birds);
            waterLoop=Loop("Brook",0,mix.brook);
            score=Loop("Ballad",.18f);
        }
        void Sound(string id,float volume=.55f)
        {
            if(Testing || !effect)return;
            effect.PlayOneShot(Resources.Load<AudioClip>("Cadia/"+id),volume);
        }
        void Impact(bool mine)
        {
            pickBlow=mine;
            contactPoint=mine && Physics.Raycast(view.transform.position,view.transform.forward,out var hit,3.65f)
                ? hit.point : WorkshopArt.FacePoint(Journey.strikes-1);
            contact=true;
            delay=mine?.16f:.145f;
        }
        float brookLevel, songLevel=.18f;
        void Mix(CadiaOptions o)
        {
            var mix=GameIdentity.Current;
            float ambient=o.environment*.01f;
            hearthLoop.volume=ambient*mix.fire.gain*(Outside?0:Mathf.Clamp(.41f-Vector3.Distance(Position,new Vector3(0,0,2.4f))*.054f,.05f,.37f));
            outdoorLoop.volume=ambient*mix.wind.gain*(Underground>=0?.032f:Outside?.2f:.024f);
            waterLoop.volume=ambient*mix.brook.gain*brookLevel;
            birds.volume=ambient*mix.birds.gain*(Underground>=0?0:room.Daylight*(Outside?.13f:.039f));
            score.volume=songLevel*o.music*.01f;
        }
        public void Effects(float dt)
        {
            brookLevel=Mathf.MoveTowards(brookLevel,Outside && Underground<0?room.StreamVolume(view.transform.position):0,dt*.28f);
            if(Time.time<pumpUntil && Time.time>=nextSigh && !Outside)
            {
                Sound("Bellows",.24f);
                nextSigh+=.95f;
            }
            songLevel=Mathf.MoveTowards(songLevel,intro?.25f:.042f,dt*.16f);
            Mix(options);
            if(contact && (delay-=dt)<=0)
            {
                contact=false;
                verticalKick=pickBlow?.72f:.51f; kickVelocity=-2;
                room.Burst(contactPoint);
                Sound(pickBlow?"Stone":"Strike",.76f);
            }
        }
        float pumpUntil=-1,nextSigh;
        void BreathSound()
        {
            pumpUntil=Time.time+5.32f;
            nextSigh=Time.time;
        }
        int footIndex;
        void Footstep()
        {
            if(!effect || Testing)return;
            float variation=1+.04f*Mathf.Sin(footIndex++*2.74f);
            footAudio.pitch=(Outside?.88f:1.04f)*variation;
            footAudio.PlayOneShot(Resources.Load<AudioClip>("Cadia/Step"),(.21f+Running*.12f)*(1+Ores.Bag.Weight*.000015f));
        }
    }
}
