using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering.VirtualTexturing;

namespace Gasimo.FaceToon.Mouth
{
    [CreateAssetMenu(fileName = "FrameCollectionMouthMA", menuName = "Gasimo/Face Toons/Collections/Multi-Angle Mouth Collection")]
    public class FrameCollectionMouthMA : CA_FrameCollectionBase<MouthFrameMA>
    {



#if UNITY_EDITOR
        public override List<Texture2D> GetFrames()
        {
            List<Texture2D> framesCollect = new List<Texture2D>();

            foreach (var frame in this.frames)
            {
                if (frame == null)
                {
                    framesCollect.Add(null);
                    continue;
                }

                framesCollect.Add(frame.texture);
                framesCollect.Add(frame.side);
            }

            return framesCollect;

        }










#endif





    }
}
