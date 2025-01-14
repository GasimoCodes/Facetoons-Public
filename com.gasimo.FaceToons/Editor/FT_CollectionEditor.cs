using UnityEngine;
using UnityEditor;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using System;

namespace Gasimo.FaceToons.Editor
{
    [CustomEditor(typeof(FT_FrameCollectionBase), true)]
    public class FT_FrameCollectionEditor : UnityEditor.Editor
    {
        [SerializeField]
        private VisualTreeAsset m_VisualTreeAsset = default;

        private VisualElement root;
        private Button convertButton;
        private Button removeButton;
        private VisualElement previewPanel;
        private VisualElement previewImage;
        private Label nameLabel, infoLabel;
        private FT_FrameCollectionBase collectionBase;

        HelpBox infoBox;

        public override VisualElement CreateInspectorGUI()
        {
            root = new VisualElement();
            collectionBase = target as FT_FrameCollectionBase;

            // Add default inspector
            InspectorElement.FillDefaultInspector(root, serializedObject, this);

            root.Add(m_VisualTreeAsset.CloneTree());

            // Button to convert frames to TextureArray
            convertButton = root.Q<Button>("RebakeButton");
            removeButton = root.Q<Button>("RemoveButton");
            convertButton.clickable.clicked += ConvertToTextureArray;
            removeButton.clickable.clicked += RemoveTex;
            // Create preview panel
            BindPreviewPanel();

            infoBox = new HelpBox("This collection is not a TextureArray. Click the button to convert it.", HelpBoxMessageType.Warning);
            root.Q<VisualElement>("TexArrayContainer").Insert(0, infoBox);

            // Initialize the preview panel with the current TextureArray (if any)
            UpdateTextureArrayPreview();

            return root;
        }

        private void RemoveTex()
        {
            collectionBase.DeleteTextureArrayEditor();
            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.AssetDatabase.SaveAssets();

            UpdateTextureArrayPreview();

        }

        private void BindPreviewPanel()
        {
            previewPanel = root.Q<VisualElement>("TexArrayInfo");
            previewImage = previewPanel.Q<VisualElement>("PreviewElement");
            nameLabel = previewPanel.Q<Label>("NameLabel");
            infoLabel = previewPanel.Q<Label>("InfoLabel");


            previewImage.RegisterCallback<MouseUpEvent>(e => PingIfExists());
        }


        public override void OnInspectorGUI()
        {
            EditorGUI.BeginChangeCheck();
            base.OnInspectorGUI();
            if (EditorGUI.EndChangeCheck())
            {
                UpdateTextureArrayPreview();
            }
        }

        private void ConvertToTextureArray()
        {
            var method = target.GetType().GetMethod("CreateUpdateTextureArray", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (method != null)
            {
                method.Invoke(target, null);
                UpdateTextureArrayPreview();
                EditorUtility.SetDirty(target);
                AssetDatabase.SaveAssets();
            }
            else
            {
                Debug.LogError("CreateUpdateTextureArray method not found on the target object.");
            }
        }

        private void UpdateTextureArrayPreview()
        {
            Texture2DArray texture2DArray = collectionBase.TextureArray;

            if (texture2DArray != null)
            {
                // Texture array exists, show the preview and info

                previewImage.style.backgroundImage = AssetPreview.GetMiniThumbnail(texture2DArray);


                nameLabel.text = texture2DArray.name;
                string formatInfo = "";
                formatInfo += $"<b>Resolution:</b> {texture2DArray.width}x{texture2DArray.height}x{texture2DArray.depth}" + "\n";
                formatInfo += $"<b>Format:</b> {texture2DArray.format}" + "\n";

                infoLabel.text = formatInfo;

                // Show preview panel, hide the warning
                previewPanel.style.display = DisplayStyle.Flex;
                infoBox.style.display = DisplayStyle.None;
            }
            else
            {
                // Texture array is not generated, hide preview and show the warning

                string info = collectionBase.CheckFramesValidityEditor();
                if (!string.IsNullOrEmpty(info))
                {
                    infoBox.text = "TextureArray cannot be generated.\n" + info;
                }
                else
                {
                    infoBox.text = "TextureArray has not yet been created.\n" + "Please press the button bellow to create one from the provided frames.";
                }

                previewPanel.style.display = DisplayStyle.None;
                infoBox.style.display = DisplayStyle.Flex;
            }
        }


        void PingIfExists()
        {
            if (collectionBase.TextureArray != null)
            {
                EditorGUIUtility.PingObject(collectionBase.TextureArray);
            }
        }
    }
}
