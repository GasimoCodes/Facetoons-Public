using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Gasimo.FaceToons;

namespace Gasimo.FaceToons.Mouth
{
    /// <summary>
    /// Version of <see cref="IMouthRenderer"/> that uses a <see cref="DecalProjector"/> to render the mouth. Used by <see cref="MouthAnimatorBase"/>.
    /// </summary>
    [RequireComponent(typeof(DecalProjector))]
    [HelpURL(FT_Const.DocsURL + "manual/Mouth/mouthrenderer.html")]
    [AddComponentMenu(FT_Const.ScriptCategoryPath + "Mouth Renderer (URP Decal)")]
    public class MouthDecalRenderer : MonoBehaviour, IMouthRenderer
    {
        [SerializeField]
        private DecalProjector mouthProjector;

        public void SetFlipped(bool flipped = false)
        {
            if (!flipped)
            {
                // mouthProjector.transform.localScale = new Vector3(Mathf.Abs(mouthProjector.transform.localScale.x), mouthProjector.transform.localScale.y, mouthProjector.transform.localScale.z);
                mouthProjector.uvScale = new Vector3(1, 1, 1);
                mouthProjector.uvBias = new Vector2(0, 0);
            }
            else
            {
                // mouthProjector.transform.localScale = new Vector3(Mathf.Abs(mouthProjector.transform.localScale.x) * -1, mouthProjector.transform.localScale.y, mouthProjector.transform.localScale.z);
                mouthProjector.uvScale = new Vector3(-1, 1, 1);
                mouthProjector.uvBias = new Vector2(1, 0);
            }
        }


        public void SetIndex(int Index)
        {
            mouthProjector.material.SetInt(MouthShaderConst.MouthIndex, Index);
        }

        public void SetCollection(Texture2DArray frame)
        {
            mouthProjector.material.SetTexture(MouthShaderConst.MouthTextureArray, frame);   
        }
    }
}
