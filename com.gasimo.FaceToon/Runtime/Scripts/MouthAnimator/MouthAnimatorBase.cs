using Gasimo.FaceToon.Mouth.Rhubarb;
using UnityEngine;

namespace Gasimo.FaceToon.Mouth
{
    public abstract class MouthAnimatorBase<T> : MonoBehaviour, IRhubarbMouth where T : CA_Frame
    {

        private int currentIndex = 0;
        

        public abstract void SetSpriteIndex(int index);
        public abstract void SetMouthCollection(CA_FrameCollectionBase<T> collection);

        public void SetSpriteIndex(RhubarbMouthShapes shape)
        {
            SetSpriteIndex((int)shape);
        }
    }
}
