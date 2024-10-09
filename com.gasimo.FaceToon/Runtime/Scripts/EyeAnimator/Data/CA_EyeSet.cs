using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Gasimo.FaceToon.Eyes
{
    /// <summary>
    /// Use this is a quickstart to create a new eye skin set per mood.
    /// </summary>
    [System.Serializable]
    public class CA_EyeSet
    {
        public FrameCollectionEye EyeCoverL;
        public FrameCollectionEye EyeCoverR;
        public CA_EyeEmblemFrame EmblemL;
        public CA_EyeEmblemFrame EmblemR;

        public CA_EyeIrisFrame Iris;
       
    }


    [ CreateAssetMenu(fileName = "Eye Set", menuName = "Gasimo/Face Toons/Sets/Eye Set")]
    public class  CA_EyeSetAsset : ScriptableObject
    {
        public CA_EyeSet EyeSet;

        // Cast to eyeSet
        public static implicit operator CA_EyeSet(CA_EyeSetAsset asset)
        {
            return asset.EyeSet;
        }
    }


}