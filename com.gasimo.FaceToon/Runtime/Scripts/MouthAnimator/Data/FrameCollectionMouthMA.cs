using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gasimo.FaceToon.Mouth
{
    [CreateAssetMenu(fileName = "Multi-Angle Mouth Collection", menuName = "Gasimo/Face Toons/Collections/Multi-Angled Mouth Collection")]
    public class FrameCollectionMouthMA : CA_FrameCollectionBase<CA_MouthMAFrame>
    {

#if UNITY_EDITOR
        [ContextMenu("Create Add Frame")]
        public override void CreateAddFrame()
        {
            base.CreateAddFrame();
        }

        [ContextMenu("Remove Dereferenced Frames")]
        public override void RemoveDereferencedFrames()
        {
            base.RemoveDereferencedFrames();
        }
#endif

    }
}