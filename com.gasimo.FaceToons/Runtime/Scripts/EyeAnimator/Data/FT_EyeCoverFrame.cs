using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gasimo.FaceToons.Eyes
{
    /// <summary>
    /// Contains the texture for the eye cover (eyelid/accessories) and are rendered on top.
    /// </summary>
    [CreateAssetMenu(fileName = "Eye Cover", menuName = "Gasimo/Face Toons/Frames/Eye Cover")]
    [HelpURL(FT_Const.DocsURL + "manual/Eyes/eyedata.html")]
    [System.Serializable]
    public class FT_EyeCoverFrame : FT_FrameBase
    {

        // Prevents this texture from being used in builds.
#if UNITY_EDITOR
        public Texture2D texture;
#endif
        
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