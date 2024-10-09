using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gasimo.FaceToon.Eyes
{
    [CreateAssetMenu(fileName = "Eye Cover Collection", menuName = "Gasimo/Face Toons/Collections/Eye Cover Collection")]
    public class FrameCollectionEye : CA_FrameCollectionBase<CA_EyeCoverFrame>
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