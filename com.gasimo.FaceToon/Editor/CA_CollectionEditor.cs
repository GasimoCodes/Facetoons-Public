using UnityEngine;
using UnityEditor;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using System.Collections.Generic;
using System.Linq;

namespace Gasimo.FaceToon.Editor
{
    [CustomEditor(typeof(CA_FrameCollectionBase), true)] // Target the non-generic base class
    public class CA_FrameCollectionEditor : UnityEditor.Editor
    {
        private VisualElement root;
        private MultiColumnListView frameListView;
        private Button addFrameButton, convertButton;
        private ObjectField textureArrayPreviewField;


        public override VisualElement CreateInspectorGUI()
        {
            root = new VisualElement();

            SerializedObject serializedObject = new SerializedObject(target);


            

            InspectorElement.FillDefaultInspector(root, serializedObject, this);

            // Button to convert frames to TextureArray
            convertButton = new Button(ConvertToTextureArray) { text = "Convert to Texture Array" };
            root.Add(convertButton);

            // ObjectField to preview the TextureArray
            textureArrayPreviewField = new ObjectField("TextureArray Preview")
            {
                objectType = typeof(Texture2DArray),
                allowSceneObjects = false
            };
            root.Add(textureArrayPreviewField);

           
            return root;
        }

        private void ConvertToTextureArray()
        {
            var method = target.GetType().GetMethod("CreateUpdateTextureArray", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (method != null)
            {
                method.Invoke(target, null);

                var textureArrayField = target.GetType().GetField("generatedTextureArray", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (textureArrayField != null)
                {
                    var textureArray = textureArrayField.GetValue(target) as Texture2DArray;
                    textureArrayPreviewField.value = textureArray;

                    // Update the asset database
                    EditorUtility.SetDirty(target);
                    AssetDatabase.SaveAssets();
                }
            }
            else
            {
                Debug.LogError("CreateUpdateTextureArray method not found on the target object.");
            }
        }


        

    }
}
