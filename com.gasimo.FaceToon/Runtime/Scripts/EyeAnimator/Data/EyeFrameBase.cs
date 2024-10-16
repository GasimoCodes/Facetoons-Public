using UnityEngine;

namespace Gasimo.FaceToon.Eyes
{
    public class EyeFrameBase : CA_FrameBase
    {

        public Texture2D texture;

        public override Texture2D[] GetTextures()
        {
            return new Texture2D[] { texture };
        }
    }
}
