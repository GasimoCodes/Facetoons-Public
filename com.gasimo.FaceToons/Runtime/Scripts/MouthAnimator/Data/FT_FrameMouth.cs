using UnityEngine;

namespace Gasimo.FaceToons
{
    /// <summary>
    /// Contains a single texture for the mouth.
    /// </summary>
    [CreateAssetMenu(fileName = "Mouth Frame", menuName = "Gasimo/Face Toons/Frames/Mouth")]
    public class FT_FrameMouth : FT_FrameBase
    {

#if UNITY_EDITOR
        // Prevents this texture from being used in builds as mouths are solely used to be compiled into TextureArrays.
        [SerializeField]
        protected Texture2D front;
        public Texture2D Front
        {
            get => front;
            set => front = value;
        }
#endif

        public override Texture2D[] GetTextures()
        {

#if UNITY_EDITOR
            return new Texture2D[] { front };
#else
            return new Texture2D[] {};
#endif

        }

        /// <summary>
        /// The amount the mouth is open. 0 is closed, 1 is fully open. Can be used by MouthAnimators to manage
        /// shape-keys or bone-driven animations.
        /// </summary>
        [Tooltip("The amount the mouth is open. 0 is closed, 1 is fully open. Can be used by MouthAnimators to manage shape-keys or bone-driven animations.")]
        public float mouthOpen = 0;

    }
}