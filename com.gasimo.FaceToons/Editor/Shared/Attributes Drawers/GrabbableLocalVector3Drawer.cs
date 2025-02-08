using UnityEngine;
using UnityEditor;

namespace Gasimo.FaceToons.Editor
{
    [CustomPropertyDrawer(typeof(EyeVectorOverride))]
    public class GrabbableLocalVector3Drawer : PropertyDrawer
    {
        private const float toggleWidth = 20f;
        private const float buttonWidth = 60f;
        private bool isDragging;
        private int controlID;
        private Vector3 lastDragValue;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            var worldOffsetProp = property.FindPropertyRelative("WorldPositionOffset");
            var localValueProp = property.FindPropertyRelative("LocalValue");
            var rotationValueProp = property.FindPropertyRelative("QuaternionOffset");

            // Layout
            Rect toggleRect = new Rect(position.x, position.y, toggleWidth, position.height);
            Rect labelRect = new Rect(position.x + toggleWidth, position.y, EditorGUIUtility.labelWidth - toggleWidth, position.height);
            float remainingWidth = position.width - EditorGUIUtility.labelWidth;
            Rect vectorRect = new Rect(position.x + EditorGUIUtility.labelWidth, position.y, remainingWidth - buttonWidth, position.height);
            Rect buttonRect = new Rect(vectorRect.xMax, position.y, buttonWidth, position.height);

            // Override toggle
            bool isEnabled = localValueProp.vector3Value != new Vector3(-1, -1, -1);
            EditorGUI.BeginChangeCheck();
            isEnabled = EditorGUI.Toggle(toggleRect, isEnabled);
            if (EditorGUI.EndChangeCheck())
            {
                if (!isEnabled)
                {
                    localValueProp.vector3Value = new Vector3(-1, -1, -1);
                }
                else if (localValueProp.vector3Value == new Vector3(-1, -1, -1))
                {
                    localValueProp.vector3Value =  rotationValueProp.quaternionValue * new Vector3(0, 0, 0.3f);
                }
            }

            // Label
            EditorGUI.LabelField(labelRect, label);

            // Disable GUI if override is off
            EditorGUI.BeginDisabledGroup(!isEnabled);

            // Vector3 field
            EditorGUI.BeginChangeCheck();
            Vector3 newLocalValue = EditorGUI.Vector3Field(vectorRect, GUIContent.none, localValueProp.vector3Value);
            if (EditorGUI.EndChangeCheck())
            {
                localValueProp.vector3Value = newLocalValue;
            }

            // Focus button
            if (GUI.Button(buttonRect, "Focus"))
            {
                Vector3 worldPos = localValueProp.vector3Value + worldOffsetProp.vector3Value;
                SceneView.lastActiveSceneView.LookAt(worldPos);
                SceneView.lastActiveSceneView.Repaint();
            }

            EditorGUI.EndDisabledGroup();
            EditorGUI.EndProperty();

            // Handle scene view manipulation
            if (Event.current.type == EventType.MouseDown && isEnabled)
            {
                controlID = GUIUtility.GetControlID(FocusType.Passive);
            }

            // Ensure the scene view is updated
            if (SceneView.lastActiveSceneView != null)
            {
                SceneView.lastActiveSceneView.Repaint();
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight;
        }

        [DrawGizmo(GizmoType.Selected | GizmoType.Active)]
        static void DrawGizmo(Transform transform, GizmoType gizmoType)
        {
            // Find all GrabbableLocalVector3 properties in the selected object
            var component = transform.GetComponent<MonoBehaviour>();
            if (component == null) return;

            var serializedObject = new SerializedObject(component);
            var iterator = serializedObject.GetIterator();
            bool enterChildren = true;

            while (iterator.NextVisible(enterChildren))
            {
                enterChildren = false;

                if (iterator.type.ToString().Contains("GrabbableLocalVector3"))
                {
                    var worldOffsetProp = iterator.FindPropertyRelative("WorldPositionOffset");
                    var localValueProp = iterator.FindPropertyRelative("LocalValue");

                    if (worldOffsetProp != null && localValueProp != null)
                    {
                        Vector3 worldOffset = worldOffsetProp.vector3Value;
                        Vector3 localValue = localValueProp.vector3Value;

                        // Only draw if not disabled (-1, -1, -1)
                        if (localValue != new Vector3(-1, -1, -1))
                        {
                            Vector3 worldPos = localValue + worldOffset;

                            // Draw position handle
                            EditorGUI.BeginChangeCheck();
                            Vector3 newWorldPos = Handles.PositionHandle(worldPos, Quaternion.identity);
                            if (EditorGUI.EndChangeCheck())
                            {
                                Undo.RecordObject(component, "Modified GrabbableLocalVector3");
                                localValueProp.vector3Value = newWorldPos - worldOffset;
                                serializedObject.ApplyModifiedProperties();
                            }

                            // Draw visual elements
                            Handles.color = Color.yellow;
                            Handles.SphereHandleCap(0, worldPos, Quaternion.identity, 0.1f, EventType.Repaint);
                            Handles.color = Color.white;
                        }
                    }
                }
            }
        }
    }
}