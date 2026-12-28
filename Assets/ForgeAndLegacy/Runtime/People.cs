using UnityEngine;
using System.IO;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        Transform[] playerBones;
        Transform buyerHead,buyerTorso,smithTorso,buyerHips,smithHips;
        SkinnedMeshRenderer beard;
        readonly List<Avatar> avatars=new();
        static readonly string[] jointNames = {
            "Hips","Spine","Chest","Neck","Head",
            "LeftShoulder","LeftUpperArm","LeftLowerArm","LeftHand","LeftUpperLeg","LeftLowerLeg","LeftFoot","LeftToes",
            "RightShoulder","RightUpperArm","RightLowerArm","RightHand","RightUpperLeg","RightLowerLeg","RightFoot","RightToes"
        };
        SkinnedMeshRenderer Hand(Transform holder,bool left,float grip)
        {
            var palm=Shape(holder,"Palm",Read("Hand"),skin,Vector3.zero);
            palm.localScale=new Vector3(left?-.91f:.91f,.91f,.91f);
            var renderer=palm.GetComponent<SkinnedMeshRenderer>();
            renderer.SetBlendShapeWeight(0,grip);
            return renderer;
        }

        // The clothing was bound in a neutral pose. Build Unity's shared humanoid
        // mapping in a T-pose, then restore the rest pose before computing bind matrices.
        Transform[] Skeleton(Transform root,bool guest=false)
        {
            var joints=new Transform[jointNames.Length];
            var definition=new List<SkeletonBone>();
            var mapping=new HumanBone[joints.Length];
            void Record(Transform t) => definition.Add(new SkeletonBone {
                name=t.name, position=t.localPosition, rotation=t.localRotation, scale=Vector3.one });
            Record(root);
            void Bone(int k,int p,Vector3 position)
            {
                var b=joints[k]=Group(jointNames[k],position,p<0?root:joints[p]);
                mapping[k]=new HumanBone {humanName=b.name,boneName=b.name,limit=new HumanLimit{useDefaultValues=true}};
                if(k==6||k==14)b.localRotation=Quaternion.Euler(0,0,k==6?-90:90);
                Record(b);
            }
            Bone(0,-1,U(0,.99f,0));
            Bone(1,0,U(0,.083f,0)); Bone(2,1,U(0,.198f,0));
            Bone(3,2,U(0,.203f,.016f)); Bone(4,3,U(0,.068f,.007f));
            for(int i=0;i<2;i++)
            {
                int s=2*i-1,k=5+8*i;
                Bone(k,2,U(.057f*s,.133f,0)); Bone(k+1,k,U(.148f*s,0,0));
                Bone(k+2,k+1,U(0,-.303f,0)); Bone(k+3,k+2,U(0,-.274f,0));
                Bone(k+4,0,U(.103f*s,-.051f,0)); Bone(k+5,k+4,U(0,-.427f,0));
                Bone(k+6,k+5,U(0,-.427f,0)); Bone(k+7,k+6,U(0,-.043f,.132f));
            }
            if(guest)
            {
                joints[6].localRotation=joints[14].localRotation=Quaternion.identity;
                return joints;
            }
            var description=new HumanDescription{human=mapping,skeleton=definition.ToArray(),upperArmTwist=.5f,
                lowerArmTwist=.5f,upperLegTwist=.5f,lowerLegTwist=.5f,armStretch=.02f,legStretch=.02f};
            var original=root.parent;
            root.SetParent(null,false);
            Avatar avatar;
            try {avatar=AvatarBuilder.BuildHumanAvatar(root.gameObject,description);}
            finally {root.SetParent(original,false);}
            avatars.Add(avatar);
            avatar.name="Cadia "+root.name;
            var animator=root.gameObject.AddComponent<Animator>();
            animator.avatar=avatar; animator.applyRootMotion=false;
            joints[6].localRotation=joints[14].localRotation=Quaternion.identity;
            return joints;
        }

        void Tailor(Transform root,Transform[] joints,string id,Material cloth)
        {
            var mesh=Read(id);
            if(mesh.bindposeCount==0)
            {
                using var reader=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Cadia/"+id).bytes));
                int count=reader.ReadInt32(),indices=reader.ReadInt32();
                reader.BaseStream.Position=12+count*20+indices*4;
                var weights=new BoneWeight[count];
                for(int i=0;i<count;i++)
                    weights[i]=new BoneWeight{boneIndex0=reader.ReadByte(),boneIndex1=reader.ReadByte(),
                        boneIndex2=reader.ReadByte(),boneIndex3=reader.ReadByte()};
                for(int i=0;i<count;i++)
                {
                    weights[i].weight0=reader.ReadSingle(); weights[i].weight1=reader.ReadSingle();
                    weights[i].weight2=reader.ReadSingle(); weights[i].weight3=reader.ReadSingle();
                }
                var bind=new Matrix4x4[joints.Length];
                for(int i=0;i<bind.Length;i++)bind[i]=joints[i].worldToLocalMatrix*root.localToWorldMatrix;
                mesh.bindposes=bind;mesh.boneWeights=weights;
            }
            var renderer=Group(id,Vector3.zero,root).gameObject.AddComponent<SkinnedMeshRenderer>();
            renderer.bones=joints;renderer.rootBone=joints[0];renderer.sharedMesh=mesh;renderer.sharedMaterial=cloth;
            renderer.quality=SkinQuality.Bone4;
            renderer.localBounds=new Bounds(Vector3.zero,new Vector3(2.1f,2.2f,1.8f));
        }

        public GameObject Smith(Transform t)
        {
            bool hunter=t.name=="Avcı";
            if(hunter)visitor=t;
            var root=Group(hunter?"Eren":"Demirci",Vector3.zero,t);
            var bones=Skeleton(root);
            var coat=hunter?Surface("Wool","577573",.14f,0,3):Surface("P7","F7DBAD",.13f,0,8);
            var trousers=Surface("P7",hunter?"918679":"806959",.11f,0,6);
            Tailor(root,bones,hunter?"MantleCoat":"FieldCoat",coat);
            Tailor(root,bones,"Breeches",trousers);
            var body=Group("Harness",Vector3.down*.281f,bones[2]);
            var neck=bones[4];
            if(hunter){buyerHead=neck;buyerTorso=bones[2];buyerHips=bones[0];}
            else{playerBones=bones;smithTorso=bones[2];smithHips=bones[0];}
            var offset=U(0,-1.542f,-.023f);
            if(!hunter)neck.localScale=U(1.085f,1.032f,1.045f);
            var head=Shape(neck,"Portrait",Read(hunter?"ErenFace":"Head"),Surface("Skin",hunter?"F0D5C5":"DDBEAA",.21f),offset);
            if(hunter) expression=head.GetComponent<SkinnedMeshRenderer>();
            var skinTone=head.GetComponent<Renderer>().sharedMaterial;
            skinTone.SetColor("_EmissionColor",skinTone.color.linear*.38f);
            foreach(var id in new[]{"Hair","Brows","Eyes"})
            {
                var part=Shape(neck,id,Read(id),Surface(id,id=="Hair"?"644738":id=="Brows"?"503A2E":"FFFFFF",id=="Eyes"?.56f:.16f),offset);
                if(id=="Eyes")part.localScale=U(1.035f,1,1);
                if(id=="Hair"){part.localScale=U(1.026f,1.016f,1.017f);part.localPosition+=Vector3.down*.026f;}
                if(hunter && id=="Brows")eyebrows=part;
            }
            var whiskers=Shape(neck,"Beard",Read(hunter?"Tracker":"Master"),Surface("P4",hunter?"966C51":"B08158",.09f),offset);
            if(hunter)beard=whiskers.GetComponent<SkinnedMeshRenderer>();
            for(int i=0;i<2;i++)
            {
                int k=5+i*8;
                var arm=bones[k+1];var forearm=bones[k+2];
                var hand=bones[k+3];
                var fingers=Hand(hand,i==0,24);
                hand.localRotation=Quaternion.Euler(90,0,0);
                arms[(hunter?0:2)+i]=new Limb{upper=arm,lower=forearm,palm=hand,grip=fingers};
                if(hunter){thighs[i]=bones[k+4];boots[i]=bones[k+5];}
                Boots(bones[k+5],bones[k+6],i*2-1);
                Bracer(forearm,i*2-1,hunter);
            }
            Outfit(body,bones[0],neck,hunter);
            return root.gameObject;
        }
    }
}
