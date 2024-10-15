using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gasimo.FaceToon.Mouth
{
    [RequireComponent(typeof(DecalProjector))]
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



        public void SetTexture(MouthFrameMA frame, bool left = false)
        {
            if (!left)
            {
                mouthProjector.material.mainTexture = frame.texture;
            }
            else
            {
                mouthProjector.material.mainTexture = frame.side;
            }
        }

        public void SetTexture(Texture2DArray frame, bool left = false)
        {
            
        }
    }
}
