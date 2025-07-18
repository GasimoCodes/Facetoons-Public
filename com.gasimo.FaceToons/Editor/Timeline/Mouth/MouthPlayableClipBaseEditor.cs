using Gasimo.FaceToons.Mouth.Timeline.Editor;
using Gasimo.FaceToons.Mouth.Timeline;
using Gasimo.FaceToons.Mouth;
using UnityEditor;
using UnityEngine.UIElements;
using Gasimo.FaceToons.Mouth.Rhubarb;
using UnityEditor.UIElements;
using UnityEngine;
using Gasimo.FaceToons.Shared.Editor;

namespace Gasimo.FaceToons.Editor
{
    [CustomEditor(typeof(MouthPlayableClipBase), editorForChildClasses: true)]
    public class MouthPlayableClipBaseEditor : UnityEditor.Editor, IExpressionContainer
    {
        protected MouthAnimatorBase mouthAnimator;
        protected ExpressionPicker expressionPicker;
        public VisualTreeAsset template;
        public VisualTreeAsset pill;

        public virtual float ExpressionValue
        {
            get => (int)(target as IExpressionContainer).ExpressionValue;
            set => (target as IExpressionContainer).ExpressionValue = (int)value;
        }

        public virtual FT_FrameCollectionBase ExpressionMap
        {
            get
            {
                if (target is IExpressionContainer cont && cont.ExpressionMap != null)
                {
                    return cont.ExpressionMap;
                }
                else if (mouthAnimator != null)
                {
                    return mouthAnimator.GetMouthCollection();
                }
                else
                {
                    return null;
                }
            }
        }

        public void OnEnable()
        {
            mouthAnimator = ExpressionPicker.FindMouthAnimator(target as MouthPlayableClipBase);
            
            if (target is IExpressionContainer)
                expressionPicker = new ExpressionPicker();
        }



        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();

            VisualElement labelContainer = pill.CloneTree();
            var label = labelContainer.Q<Label>("CharLabel");
            label.text = mouthAnimator != null ? mouthAnimator.AssetLabelFilter : "No Mouth Animator Bound";

            var icon = labelContainer.Q<VisualElement>("Icon");
            Texture2D tex = EditorGUIUtility.IconContent("d_FilterByLabel@2x").image as Texture2D;
            tex.filterMode = FilterMode.Bilinear;
            icon.style.backgroundImage = tex;

            labelContainer.tooltip = "This filter defines which expressions are available for selection.";

            root.Add(labelContainer);

            // Check if target is castable to IExpressionContainer
            if ((target is IExpressionContainer targetObj))
            {
                if (mouthAnimator == null)
                {
                    root.Add(new HelpBox("No Mouth Animator Bound\nExpression Picker Disabled.", HelpBoxMessageType.Warning));
                }
                else
                {
                    root.Add(expressionPicker.CreatePicker(this, target, template));
                }
            }

            AssetPickerDrawer.CheckFieldsForAssetPicker(serializedObject.targetObject, "", root, mouthAnimator.AssetLabelFilter, serializedObject, template);


            // Draw properties with default inspector
            InspectorElement.FillDefaultInspector(root, serializedObject, this);
            return root;
        }
    }
}
