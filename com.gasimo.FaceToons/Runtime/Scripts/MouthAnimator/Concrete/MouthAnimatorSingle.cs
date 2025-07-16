using System.Collections.Generic;
using UnityEngine;

namespace Gasimo.FaceToons.Mouth
{
    /// <summary>
    /// Basic mouth animator that uses a single texture frame variants for mouth expressions.
    /// </summary>
    /// 
    [HelpURL(FT_Const.DocsURL + "manual/Mouth/mouthanimator.html")]
    [AddComponentMenu(FT_Const.ScriptCategoryPath + "Mouth Animator")]
    public class MouthAnimatorSingle : MouthAnimatorBase<FT_FrameMouth>
    {

        [SerializeField]
        private GameObject mouthRendererGO;
        IMouthRenderer mouthRenderer;
        private FT_FrameMouthCollection mouthCollection;


        [Header("Editor")]
        /// <summary>
        /// Label for the asset. Used to identify the frames belonging to this character for editor pickers.
        /// </summary>
        [Tooltip("Label for the asset. Used to identify the frames belonging to this character for editor pickers.")]
        public string AssetLabel;
        public override string AssetLabelFilter => AssetLabel;

        
        
        private void Awake()
        {
            mouthRenderer = mouthRendererGO.GetComponent<IMouthRenderer>();

            if (mouthRenderer == null)
            {
                Debug.LogError("MouthRenderer not found on GameObject", this);
            }
        }

        public override void SetMouthCollection(FT_FrameCollectionBase<FT_FrameMouth> collection)
        {
            // If collection is single-angle mouth, cast and use
            if (collection is FT_FrameMouthCollection singleAngle)
            {
                mouthCollection = singleAngle;

                // Set the mouth collection
                mouthRenderer.SetCollection(singleAngle.TextureArray);
            }
        }

        public override void SetSpriteIndex(int index)
        {
            mouthRenderer.SetIndex(index);
        }

        public override void ForceUpdate()
        {
        }

        public override FT_FrameCollectionBase GetMouthCollection()
        {
            return mouthCollection;
        }
    }
}
