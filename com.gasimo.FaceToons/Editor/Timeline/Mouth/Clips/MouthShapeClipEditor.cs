using Gasimo.FaceToons.Mouth.Timeline.Editor;
using Gasimo.FaceToons.Mouth.Timeline;
using Gasimo.FaceToons.Mouth;
using UnityEditor;
using UnityEngine.UIElements;
using Gasimo.FaceToons.Mouth.Rhubarb;
using UnityEngine;
using System.Linq;
using UnityEditor.UIElements;

namespace Gasimo.FaceToons.Editor
{
    [CustomEditor(typeof(MouthShapeClip))]
    public class MouthShapeClipEditor : UnityEditor.Editor, IExpressionContainer
    {
        private MouthAnimatorBase mouthAnimator;
        private VisualElement rootElement;
        private ExpressionPicker expressionPicker;
        public VisualTreeAsset template;

        public int lastMouthIndex;

        public float ExpressionValue
        {
            get => (int)(target as MouthShapeClip).templateOverride.MouthShape;
            set
            {
                var clip = target as MouthShapeClip;
                clip.templateOverride.MouthShape = (RhubarbMouthShapes)(int)value;
                EditorUtility.SetDirty(clip);
            }
        }

        public FT_FrameCollectionBase ExpressionMap => mouthAnimator.GetMouthCollection();

        public void OnEnable()
        {
            expressionPicker = new ExpressionPicker();
            mouthAnimator = ExpressionPicker.FindMouthAnimator(target as MouthShapeClip);
        }

        private void RegenerateExpressionPicker()
        {
            if (mouthAnimator == null)
            return;

            Debug.Log("Regenerating expression picker");

            // Remove old expression picker if it exists
            var oldPicker = rootElement.Q<VisualElement>("expression-picker");
                if (oldPicker != null)
                {
                    rootElement.Remove(oldPicker);
                }

                // Create and add new picker
                var newPicker = expressionPicker.CreatePicker(this, target, template);
                newPicker.name = "expression-picker"; // Add name for easy querying
                rootElement.Insert(0, newPicker);
        }

        public override VisualElement CreateInspectorGUI()
        {
            rootElement = new VisualElement();
            serializedObject.Update();

            RegenerateExpressionPicker();

            // Add default inspector

            // Get clip
            SerializedProperty clip = serializedObject.FindProperty("templateOverride");

            // Add default inspector IMGUI to root element
            rootElement.Add(new IMGUIContainer(() =>
            {
                serializedObject.Update();
                EditorGUILayout.PropertyField(clip);
                serializedObject.ApplyModifiedProperties();
            
            }));

            

            
            





            return rootElement;
        }
    }
}