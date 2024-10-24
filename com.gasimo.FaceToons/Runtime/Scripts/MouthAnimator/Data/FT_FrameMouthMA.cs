using UnityEngine;

namespace Gasimo.FaceToons.Mouth
{
    /// <summary>
    /// Single expression frame containing the mouth from multiple angles (front, left) 
    /// </summary>
    [CreateAssetMenu(fileName = "MouthFrameMA", menuName = "Gasimo/Face Toons/Frames/Mouth Frame Multi-Angle")]
    public class FT_FrameMouthMA : FT_FrameMouth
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
