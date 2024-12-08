using UnityEngine;

namespace Gasimo.FaceToons.Mouth
{
    [HelpURL(FT_Const.DocsURL + "manual/Mouth/mouthrenderer.html")]
    [AddComponentMenu(FT_Const.ScriptCategoryPath + "Mouth Renderer (Material)")]
    public class MouthMaterialRenderer : MonoBehaviour, IMouthRenderer
    {
        [SerializeField]
        private Material material;

        public void SetCollection(Texture2DArray texArray)
        {
            material.SetTexture(MouthShaderConst.MouthTextureArray, texArray);
        }

        public void SetFlipped(bool flipped = false)
        {
            float localScaleX = Mathf.Abs(this.transform.localScale.x);

            this.transform.localScale = new Vector3(flipped ? -localScaleX : localScaleX, this.transform.localScale.y, this.transform.localScale.z);
        }

        public void SetIndex(int Index)
        {
            material.SetInt(MouthShaderConst.MouthIndex, Index);
        }
    }
}
