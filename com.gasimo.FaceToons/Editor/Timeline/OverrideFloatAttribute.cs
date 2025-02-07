using UnityEngine;
using UnityEditor;

namespace Gasimo.FaceToons.Editor
{
    [CustomPropertyDrawer(typeof(OverrideFloatAttribute))]
    public class OverrideFloatDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.Float)
            {
                EditorGUI.LabelField(position, label.text, "Use OverrideFloat with float.");
                return;
            }

            EditorGUI.BeginProperty(position, label, property);

            // Layout calculations
            float toggleWidth = 20f;
            float remainingWidth = position.width - toggleWidth;
            Rect toggleRect = new Rect(position.x, position.y, toggleWidth, position.height);
            Rect contentRect = new Rect(position.x + toggleWidth, position.y, remainingWidth, position.height);

            // Determine if override is enabled
            bool overrideEnabled = property.floatValue != -1;
            overrideEnabled = EditorGUI.Toggle(toggleRect, overrideEnabled);

            // Disable controls if override is not enabled
            EditorGUI.BeginDisabledGroup(!overrideEnabled);

            // Get or default the slider value
            float sliderValue = overrideEnabled ? Mathf.Clamp01(property.floatValue) : 0f;

            // Slider and field in the remaining space
            sliderValue = EditorGUI.Slider(contentRect, label, sliderValue, 0f, 1f);

            // Update property value
            property.floatValue = overrideEnabled ? Mathf.Clamp01(sliderValue) : -1f;

            EditorGUI.EndDisabledGroup();
            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight;
        }
    }

    [CustomPropertyDrawer(typeof(OverrideVector2Attribute))]
    public class OverrideVector2Drawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.Vector2)
            {
                EditorGUI.LabelField(position, label.text, "Use OverrideVector2 with Vector2.");
                return;
            }

            EditorGUI.BeginProperty(position, label, property);

            // Layout calculations
            float toggleWidth = 20f;
            float sliderWidth = (position.width - EditorGUIUtility.labelWidth - 100f) / 2f;
            float floatFieldWidth = 50f;

            // Rects
            Rect labelRect = new Rect(position.x, position.y, EditorGUIUtility.labelWidth, position.height);
            Rect lToggleRect = new Rect(labelRect.xMax, position.y, toggleWidth, position.height);
            Rect lSliderRect = new Rect(lToggleRect.xMax, position.y, sliderWidth, position.height);
            Rect rToggleRect = new Rect(lSliderRect.xMax, position.y, toggleWidth, position.height);
            Rect rSliderRect = new Rect(rToggleRect.xMax, position.y, sliderWidth, position.height);
            Rect lFieldRect = new Rect(rSliderRect.xMax, position.y, floatFieldWidth, position.height);
            Rect rFieldRect = new Rect(lFieldRect.xMax, position.y, floatFieldWidth, position.height);

            // Label
            EditorGUI.LabelField(labelRect, label);

            // L Component
            bool lOverrideEnabled = property.vector2Value.x != -1;
            lOverrideEnabled = EditorGUI.Toggle(lToggleRect, lOverrideEnabled);

            EditorGUI.BeginDisabledGroup(!lOverrideEnabled);
            float lSliderValue = lOverrideEnabled ? Mathf.Clamp01(property.vector2Value.x) : 0f;
            lSliderValue = EditorGUI.Slider(lSliderRect, "L", lSliderValue, 0f, 1f);
            EditorGUI.EndDisabledGroup();

            // R Component
            bool rOverrideEnabled = property.vector2Value.y != -1;
            rOverrideEnabled = EditorGUI.Toggle(rToggleRect, rOverrideEnabled);

            EditorGUI.BeginDisabledGroup(!rOverrideEnabled);
            float rSliderValue = rOverrideEnabled ? Mathf.Clamp01(property.vector2Value.y) : 0f;
            rSliderValue = EditorGUI.Slider(rSliderRect, "R", rSliderValue, 0f, 1f);
            EditorGUI.EndDisabledGroup();


            // Update property value
            property.vector2Value = new Vector2(
                lOverrideEnabled ? Mathf.Clamp01(lSliderValue) : -1f,
                rOverrideEnabled ? Mathf.Clamp01(rSliderValue) : -1f
            );

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight;
        }
    }
}