using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gasimo.FaceToon
{
    [CreateAssetMenu(fileName = "Mouth Frame", menuName = "Gasimo/Face Toons/Frames/Mouth")]
    public class CA_MouthFrame : CA_FrameBase
    {

#if UNITY_EDITOR
        [SerializeField]
        protected Texture2D front;
#endif

        public override Texture2D[] GetTextures()
        {

#if UNITY_EDITOR
            return new Texture2D[] { front };
#else
            return new Texture2D[] {};
#endif

        }


        public float mouthOpen = 0;

    }
}