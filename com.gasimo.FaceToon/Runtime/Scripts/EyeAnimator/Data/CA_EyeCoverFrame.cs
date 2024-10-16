using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gasimo.FaceToon.Eyes
{
    [CreateAssetMenu(fileName = "Eye Cover", menuName = "Gasimo/Face Toons/Frames/Eye Cover")]
    public class CA_EyeCoverFrame : CA_FrameBase
    {

        public Texture2D texture;

        public override Texture2D[] GetTextures()
        {

#if UNITY_EDITOR 
            return new Texture2D[] { texture };
#else
            return new Texture2D[] { };
#endif

        }
    }
}