using Gasimo.FaceToon.Mouth.Rhubarb;
using UnityEngine;

namespace Gasimo.FaceToon.Mouth
{

    public abstract class MouthAnimatorBase : MonoBehaviour, IRhubarbMouth
    {

        private int currentIndex = 0;


        public abstract void SetSpriteIndex(int index);
        public abstract void SetMouthCollection(CA_FrameCollectionBase collection);

        public void SetSpriteIndex(RhubarbMouthShapes shape)
        {
            SetSpriteIndex((int)shape);
        }
    }

    public abstract class MouthAnimatorBase<T> : MouthAnimatorBase where T : CA_FrameBase
    {

        private int currentIndex = 0;
        public abstract void SetMouthCollection(CA_FrameCollectionBase<T> collection);

        public override void SetMouthCollection(CA_FrameCollectionBase collection)
        {
            SetMouthCollection(collection as CA_FrameCollectionBase<T>);
        }

    }
}
