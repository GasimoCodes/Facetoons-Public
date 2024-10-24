using System.Collections.Generic;
using UnityEngine;

namespace Gasimo.FaceToons.Mouth
{
    /// <summary>
    /// Collection of multi-angle mouth frames.
    /// </summary>
    [CreateAssetMenu(fileName = "FrameCollectionMouthMA", menuName = "Gasimo/Face Toons/Collections/Multi-Angle Mouth Collection")]
    public class FT_FrameMouthMACollection : FT_FrameCollectionBase<FT_FrameMouthMA>
    {

#if UNITY_EDITOR
        public override List<Texture2D> CollectFramesEditor()
        {
            List<Texture2D> framesCollect = new List<Texture2D>();

            foreach (var frame in this.frames)
            {
                if (frame == null)
                {
                    framesCollect.Add(null);
                    continue;
                }

                framesCollect.AddRange(frame.GetTextures());
            }

            return framesCollect;

        }
#endif

    }
}
