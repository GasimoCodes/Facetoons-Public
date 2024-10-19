using Gasimo.FaceToon.Mouth;
using Gasimo.FaceToon.Mouth.Rhubarb;
using UnityEngine;

namespace Gasimo.FaceToon.Mouth
{
    /// <summary>
    /// Interface for the mouth animator to apply rhubarb mouth shapes
    /// </summary>
    public interface IRhubarbMouth
    {
        /// <summary>
        /// Set the sprite index to be displayed
        /// </summary>
        /// <param name="index"></param>
        public abstract void SetSpriteIndex(RhubarbMouthShapes shape);
    }
}
