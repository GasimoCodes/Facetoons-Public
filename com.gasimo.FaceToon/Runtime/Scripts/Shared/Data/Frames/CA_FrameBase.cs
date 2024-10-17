using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace Gasimo.FaceToon
{

    /// <summary>
    /// Base class for the frame. Contains a method for getting the texture.
    /// </summary>
    public abstract class CA_FrameBase : ScriptableObject
    {
        /// <summary>
        /// Code to return the texture(s) of the frame. Some frames may have Editor-Only textures which are baked into the final array and may return null at runtime.
        /// </summary>
        /// <returns></returns>
        public abstract Texture2D[] GetTextures();

    }
}