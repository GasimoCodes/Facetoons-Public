using Gasimo.FaceToons.Mouth.Timeline.Editor;
using Gasimo.FaceToons.Mouth.Timeline;
using Gasimo.FaceToons.Mouth;
using UnityEditor;
using UnityEngine.UIElements;
using Gasimo.FaceToons.Mouth.Rhubarb;

namespace Gasimo.FaceToons.Editor
{
    [CustomEditor(typeof(MouthShapeExtClip))]
    public class MouthShapeClipExtEditor : UnityEditor.Editor, IExpressionContainer
    {
        private MouthAnimatorBase mouthAnimator;
        private VisualElement rootElement;
        private ExpressionPicker expressionPicker = new ExpressionPicker();

        public VisualTreeAsset template;

        public float ExpressionValue {
            get => (int)(target as MouthShapeExtClip).templateOverride.MouthIndexOverride;
            set => (target as MouthShapeExtClip).templateOverride.MouthIndexOverride = (int)value;
        }

        public FT_FrameCollectionBase ExpressionMap => mouthAnimator.GetMouthCollection();



        public void OnEnable()
        {
            expressionPicker = new ExpressionPicker();
            mouthAnimator = ExpressionPicker.FindMouthAnimator(target as MouthShapeExtClip);
        }


        public override VisualElement CreateInspectorGUI()
        {
            rootElement = new VisualElement();

            if (mouthAnimator != null)
            {
                rootElement.Add(expressionPicker.CreatePicker(this, target, template));
            }

            // Add default inspector
            var defaultInspector = new IMGUIContainer(() => DrawDefaultInspector());
            rootElement.Add(defaultInspector);

            return rootElement;
        }
    }
}
