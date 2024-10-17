using UnityEngine;
using UnityEditor;
using static UnityEngine.GraphicsBuffer;

namespace Gasimo.FaceToon.Editor
{
    /// <summary>
    /// Custom property drawer for Vector3 fields with the DraggablePointAttribute
    /// </summary>
    [CustomPropertyDrawer(typeof(DraggablePointAttribute))]
    public class PositionHandleDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            // Draw the default Vector3 field
            EditorGUI.PropertyField(position, property, label, true);

            if (property.propertyType == SerializedPropertyType.Vector3)
            {
                // Add a button to focus on the position handle in the scene view
                Rect buttonRect = new Rect(position.x + position.width - 60, position.y, 60, EditorGUIUtility.singleLineHeight);
                if (GUI.Button(buttonRect, "Edit"))
                {
                    SceneView.lastActiveSceneView.Focus();
                    SceneView.RepaintAll();
                }
            }

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }
    }

    [CustomEditor(typeof(MonoBehaviour), true)]
    public class PositionHandleEditor : UnityEditor.Editor
    {
        protected virtual void OnSceneGUI()
        {
            var targetMono = target as MonoBehaviour;
            if (targetMono == null) return;

            var serializedObject = new SerializedObject(targetMono);
            var iterator = serializedObject.GetIterator();

            while (iterator.NextVisible(true))
            {
                if (iterator.propertyType == SerializedPropertyType.Vector3)
                {
                    var field = targetMono.GetType().GetField(iterator.name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                    if (field == null) continue;

                    var positionHandleAttributes = field.GetCustomAttributes(typeof(DraggablePointAttribute), false);
                    if (positionHandleAttributes.Length > 0)
                    {
                        DrawPositionHandleForProperty(iterator, targetMono);
                    }
                }
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawPositionHandleForProperty(SerializedProperty property, MonoBehaviour targetMono)
        {
            Vector3 worldPosition = targetMono.transform.TransformPoint(property.vector3Value);

            Handles.Label(worldPosition, property.name);

            EditorGUI.BeginChangeCheck();
            Vector3 newPosition = Handles.PositionHandle(worldPosition, Quaternion.identity);
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(targetMono, "Change Position Handle");
                property.vector3Value = targetMono.transform.InverseTransformPoint(newPosition);
                property.serializedObject.ApplyModifiedProperties();
            }
        }
    }
}