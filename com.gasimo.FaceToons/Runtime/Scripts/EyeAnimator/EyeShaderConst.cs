using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gasimo.FaceToons.Eyes
{
    /// <summary>
    /// Shader constants used by the FaceToons Eye Shader.
    /// </summary>
    public static class EyeShaderConst
    {
        public const string IrisTexture = "_IrisTex";
        
        public const string EmblemTextureLeft = "_MainTexture_L";
        public const string EmblemTextureRight = "_MainTexture_R";
        
        public const string CoverTextureArray = "_EyeCover";

        public const string EyeClosedIndexLeft = "_EyeCoverIndexL";
        public const string EyeClosedIndexRight = "_EyeCoverIndexR";

        public const string EyeDirectionVector = "_LookDir";
    }
}
