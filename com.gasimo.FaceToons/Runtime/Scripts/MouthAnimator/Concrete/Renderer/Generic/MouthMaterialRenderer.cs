using UnityEngine;

namespace Gasimo.FaceToons.Mouth
{
    public class MouthMaterialRenderer : MonoBehaviour, IMouthRenderer
    {
        [SerializeField]
        private Material material;

        public void SetCollection(Texture2DArray texArray)
        {
            material.SetTexture("_MainTex", texArray);
        }

        public void SetFlipped(bool flipped = false)
        {
            float localScaleX = Mathf.Abs(this.transform.localScale.x);

            this.transform.localScale = new Vector3(flipped ? -localScaleX : localScaleX, this.transform.localScale.y, this.transform.localScale.z);
        }

        public void SetIndex(int Index)
        {
            material.SetInt("_Index", Index);
        }
    }
}
