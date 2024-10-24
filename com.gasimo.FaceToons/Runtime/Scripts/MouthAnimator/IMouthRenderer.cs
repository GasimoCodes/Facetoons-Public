using System;
using UnityEngine;

namespace Gasimo.FaceToons.Mouth
{
    /// <summary>
    /// Interface for mouth renderers. Defines common methods for applying mouth textures. Used by <see cref="MouthAnimatorBase"/>.
    /// </summary>
    public interface IMouthRenderer
    {
        /// <summary>
        /// Set the mouth to be flipped or not.
        /// </summary>
        /// <remarks>Used for characters that have view-angle dependent mouth sprites or similar such as <see cref="MouthAnimatorDouble"/>.</remarks>
        /// <param name="flipped">Should the texture be flipped?</param>
        public void SetFlipped(bool flipped = false);

        /// <summary>
        /// Set the mouth collection to be used on this renderer.
        /// </summary>
        /// <param name="texArray">Array to pick expressions from</param>
        public void SetCollection(Texture2DArray texArray);

        /// <summary>
        /// Selects the **texture** to be displayed on this renderer from the <see cref="Texture2DArray"/> collection and applies it.
        /// </summary>
        /// <param name="Index">Index of **texture** to be displayed.</param>
        public void SetIndex(int Index);
    }
}
