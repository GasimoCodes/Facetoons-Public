using UnityEngine;

namespace Gasimo.FaceToons
{

    /// <summary>
    /// Base class for the frame ScriptableObject. Contains a method for getting the texture.
    /// </summary>
    [System.Serializable]
    public abstract class FT_FrameBase : ScriptableObject
    {
        /// <summary>
        /// Code to return the texture(s) of the frame. Some frames may have Editor-Only textures which are baked into the final array and may return null at runtime.
        /// </summary>
        /// <returns>Array of textures contained within this frame. Empty array if there are none.</returns>
        public abstract Texture2D[] GetTextures();

    }
}