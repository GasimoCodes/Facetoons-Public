using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Gasimo.FaceToons.Eyes
{
    /// <summary>
    /// Contains a set of frames for the eyes. This format is used to define the look of the eyes.
    /// </summary>
    [System.Serializable]
    public class FT_EyeSet : ICloneable
    {
        public FT_EyeCoverCollection EyeCover;
        public FT_EyeEmblemFrame EmblemL;
        public FT_EyeEmblemFrame EmblemR;
        public FT_EyeIrisFrame Iris;



        public object Clone()
        {
            return new FT_EyeSet
            {
                EyeCover = EyeCover,
                EmblemL = EmblemL,
                EmblemR = EmblemR,
                Iris = Iris
            };
        }

        /// <summary>
        /// Creates a new eye set by merging the other eye set with this one. Ignores null values.
        /// </summary>
        /// <param name="other">Set to merge this set with</param>
        /// <returns>Created Set</returns>
        public FT_EyeSet MergeWith(FT_EyeSet other)
        {
            // Create a new eye set
            FT_EyeSet newSet = (FT_EyeSet)Clone();

            // Merge the other eye set
            newSet.EyeCover = other.EyeCover != null ? other.EyeCover : newSet.EyeCover;
            newSet.EmblemL = other.EmblemL != null ? other.EmblemL : newSet.EmblemL;
            newSet.EmblemR = other.EmblemR != null ? other.EmblemR : newSet.EmblemR;
            newSet.Iris = other.Iris != null ? other.Iris : newSet.Iris;
            return newSet;
        }



        /// <summary>
        /// Use this set to create an asset for a single set of eyes. Common use is for defining different eye sets for different moods or situations.
        /// </summary>
        [CreateAssetMenu(fileName = "Eye Set", menuName = "Gasimo/Face Toons/Sets/Eye Set")]
        public class FT_EyeSetAsset : ScriptableObject
        {
            public FT_EyeSet EyeSet;

            // Cast to eyeSet
            public static implicit operator FT_EyeSet(FT_EyeSetAsset asset)
            {
                return asset.EyeSet;
            }
        }


    }
}