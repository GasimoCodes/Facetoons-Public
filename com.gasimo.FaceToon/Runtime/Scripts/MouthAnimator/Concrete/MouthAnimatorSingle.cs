using UnityEngine;

namespace Gasimo.FaceToon.Mouth
{
    public class MouthAnimatorSingle : MouthAnimatorBase<CA_MouthFrame>
    {

        [SerializeField]
        private GameObject mouthRendererGO;
        IMouthRenderer mouthRenderer;

        private void Awake()
        {
            mouthRenderer = mouthRendererGO.GetComponent<IMouthRenderer>();
        }

        public override void SetMouthCollection(CA_FrameCollectionBase<CA_MouthFrame> collection)
        {
            // If collection is single-angle mouth, cast and use
            if (collection is FrameCollectionMouth singleAngle)
            {
                // Set the mouth collection
                
            }
        }

        public override void SetSpriteIndex(int index)
        {
            mouthRenderer.SetIndex(index);
        }

    }
}
