using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace Gasimo.FaceToon
{

    /// <summary>
    /// Base class for the frame ScriptableObject. Contains a method for getting the texture.
    /// </summary>
    public abstract class FT_FrameBase : ScriptableObject
    {
        /// <summary>
        /// Code to return the texture(s) of the frame. Some frames may have Editor-Only textures which are baked into the final array and may return null at runtime.
        /// </summary>
        /// <returns>Array of textures contained within this frame. Empty array if there are none.</returns>
        public abstract Texture2D[] GetTextures();

    }
}