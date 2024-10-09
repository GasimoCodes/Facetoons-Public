using Gasimo.FaceToon.Mouth;
using UnityEngine;

namespace Gasimo.FaceToon.MouthAnimator
{
    public interface IMouthAnimator
    {
        public abstract void SetSpriteIndex(int index);
        public abstract void SetMouthFrameCollection(FrameCollectionMouthMA collection);

    }
}
