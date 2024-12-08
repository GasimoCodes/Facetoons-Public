using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gasimo.FaceToons.Eyes
{
    /// <summary>
    /// Asset which contains the texture for the eye cover (eyelid/accessories) and are rendered on top of <see cref="FT_EyeIrisFrame"/> and <see cref="FT_EyeEmblemFrame"/>
    /// </summary>
    [CreateAssetMenu(fileName = "Eye Cover Collection", menuName = "Gasimo/Face Toons/Collections/Eye Cover Collection")]
    [HelpURL(FT_Const.DocsURL + "manual/Eyes/eyedata.html")]
    public class FT_EyeCoverCollection : FT_FrameCollectionBase<FT_EyeCoverFrame>
    {

    }
}