using System;
using UnityEngine;
using UnityEngine.Rendering;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Gasimo.FaceToons.Mouth
{
    /// <summary>
    /// Single-sprite mouth animator without angle awareness.
    /// </summary>
    [HelpURL(FT_Const.DocsURL + "manual/Mouth/mouthanimator.html")]
    [AddComponentMenu(FT_Const.ScriptCategoryPath + "Mouth Animator (Single)")]
    public class MouthAnimatorSingle : MouthAnimatorBase<FT_FrameMouth>
    {
        [Header("References")]
        public Transform MouthRenderer;

        [Header("Sprite Settings")]
        public int spriteIndex;
        public FT_FrameMouthCollection sprites;

        [Header("Debug")]
        [SerializeField]
        bool UpdateInEditMode = false;

        [Header("Editor")]
        [Tooltip("Label for the asset. Used to identify the frames belonging to this character for editor pickers.")]
        public string AssetLabel;
        public override string AssetLabelFilter => AssetLabel;

        [NonSerialized]
        private IMouthRenderer target;


        private void Start()
        {
            InitializeComponents();
        }

        private void Update()
        {
            UpdateMouthSprite();
        }

        private void InitializeComponents()
        {

            if (MouthRenderer == null)
            {
                Debug.LogError("No MouthRenderer assigned in MouthAnimatorSingle. Please assign it.", this);
                return;
            }

            target = MouthRenderer.GetComponent<IMouthRenderer>();
            if (target == null)
            {
                Debug.LogError($"MouthRenderer on {MouthRenderer.name} does not implement IMouthRenderer.", this);
            }


        }

        private void UpdateMouthSprite()
        {
            if (target == null || sprites == null) return;

            target.SetCollection(sprites.TextureArray);
            target.SetIndex(spriteIndex);
        }

        public override void SetSpriteIndex(int index)
        {
            spriteIndex = index;
        }

        public override void SetMouthCollection(FT_FrameCollectionBase<FT_FrameMouth> collection)
        {
            sprites = (FT_FrameMouthCollection)collection;
            if (target != null)
            {
                target.SetCollection(sprites.TextureArray);
            }
        }

        public override void ForceUpdate()
        {
            UpdateMouthSprite();
        }

        public override FT_FrameCollectionBase GetMouthCollection()
        {
            return sprites;
        }

        private void OnDrawGizmosSelected()
        {
            if (!UpdateInEditMode)
            {
                ForceUpdate();
            }
        }

        private void OnDrawGizmos()
        {
            if (UpdateInEditMode)
            {
                    ForceUpdate();
            }
        }

    }
}
