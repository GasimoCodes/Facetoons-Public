using UnityEngine;

namespace Gasimo.FaceToons.Eyes
{
    /// <summary>
    /// Base class for eye frames. Contains one texture.
    /// </summary>
    public class FT_EyeFrameBase : FT_FrameBase
    {

        public Texture2D texture;

        public override Texture2D[] GetTextures()
        {
            return new Texture2D[] { texture };
        }
    }
}
