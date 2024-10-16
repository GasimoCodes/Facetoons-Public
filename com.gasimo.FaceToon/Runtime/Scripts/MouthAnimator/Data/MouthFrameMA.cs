using UnityEngine;

namespace Gasimo.FaceToon.Mouth
{
    [CreateAssetMenu(fileName = "MouthFrameMA", menuName = "Gasimo/Face Toons/Frames/Mouth Frame Multi-Angle")]
    public class MouthFrameMA : CA_MouthFrame
    {

#if UNITY_EDITOR
        [SerializeField]
        protected Texture2D side;
#endif

        public override Texture2D[] GetTextures()
        {
#if UNITY_EDITOR
            return new Texture2D[] { base.front, side };
#else

            return base.GetTextures();
#endif
        }

    }
}
