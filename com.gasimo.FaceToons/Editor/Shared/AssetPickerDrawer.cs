using UnityEngine;
using UnityEditor;
using UnityEngine.UIElements;
using UnityEditor.Timeline;
using System.Linq;
using System.Collections.Generic;
using System;
using UnityEditor.UIElements;
using Codice.Utils;

namespace Gasimo.FaceToons.Shared.Editor
{
    public class AssetPickerDrawer
    {

        private List<UnityEngine.Object> _assets = new();
        private IFilePicker _target;

        private Button clearButton;
        private Label nameLabel;

        public VisualElement CreatePicker(IFilePicker target, VisualTreeAsset template, Type assetType, bool allowNull = true)
        {
            _target = target;

            var rootElement = new VisualElement();
            var visualElement = template.Instantiate();
            rootElement.Add(visualElement);

            var gridContainer = visualElement.Q<VisualElement>("Container");
            gridContainer.Clear();

            _assets = GetAssetsOfType(assetType, target.AssetLabel);

            clearButton = visualElement.Q<ToolbarButton>("ClearButton");
            nameLabel = visualElement.Q<Label>("NameLabel");

            // Get name of field
            nameLabel.text = target.Property.displayName;

            clearButton.SetEnabled(allowNull);
            clearButton.visible = allowNull;

            clearButton.clicked += () =>
            {
                if (_target.Property != null)
                {
                    Undo.RecordObject(_target.Property.serializedObject.targetObject, "Clear Asset Picker Selection");
                    _target.Property.objectReferenceValue = null;
                    _target.Property.serializedObject.ApplyModifiedProperties();
                    EditorUtility.SetDirty(_target.Property.serializedObject.targetObject);

                    // Also remove selection highlight from all assets
                    foreach (var child in gridContainer.Children())
                        child.RemoveFromClassList("selected");
                }
            };


            if (_assets.Count == 0)
            {
                rootElement.Add(new Label($"No assets of type '{assetType.Name}' found with label '{target.AssetLabel}'."));
                return rootElement;
            }

            for (int i = 0; i < _assets.Count; i++)
            {
                var asset = _assets[i];
                var preview = asset != null
                    ? AssetPreview.GetAssetPreview(asset) ?? (Texture2D)EditorGUIUtility.ObjectContent(null, asset.GetType()).image
                    : (Texture2D)EditorGUIUtility.IconContent("CrossIcon").image;  // Some placeholder icon

                var name = asset != null ? asset.name : "None";

                var assetElement = CreateAssetElement(preview, name, i);
                gridContainer.Add(assetElement);
            }

            return rootElement;
        }


        private VisualElement CreateAssetElement(Texture2D tex, string name, int index)
        {
            var element = new VisualElement
            {
                style = { width = 60, height = 70 }
            };

            tex.filterMode = FilterMode.Bilinear; // Ensure the texture is smooth

            var textureElement = new VisualElement
            {
                style =
        {
            flexGrow = 1,
            backgroundImage = new StyleBackground(tex),
            backgroundSize = new StyleBackgroundSize(new BackgroundSize(new Length(50), new Length(50)))
        }
            };

            var label = new Label(name)
            {
                style = { unityTextAlign = TextAnchor.UpperCenter }
            };

            element.RegisterCallback<ClickEvent>(_ =>
            {
                if (_target.Property != null && index >= 0 && index < _assets.Count)
                {
                    Undo.RecordObject(_target.Property.serializedObject.targetObject, "Change Asset Picker Selection");
                    _target.Property.objectReferenceValue = _assets[index];
                    _target.Property.serializedObject.ApplyModifiedProperties();
                    EditorUtility.SetDirty(_target.Property.serializedObject.targetObject);
                    HighlightSelected(element.parent, index);
                }
            });


            if (_target.Property?.objectReferenceValue == _assets[index])
                element.AddToClassList("selected");

            element.Add(textureElement);
            element.Add(label);

            return element;
        }

        public void HighlightSelected(VisualElement parent, int selectedIndex)
        {
            foreach (var child in parent.Children())
                child.RemoveFromClassList("selected");

            parent.ElementAt(selectedIndex)?.AddToClassList("selected");
        }

        public static List<UnityEngine.Object> GetAssetsOfType(Type type, string label)
        {
            var assets = new List<UnityEngine.Object>();
            var guids = AssetDatabase.FindAssets($"t:{type.Name} l:{label}");

            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var obj = AssetDatabase.LoadAssetAtPath(path, type);
                if (obj != null)
                    assets.Add(obj);
            }

            return assets;
        }



        public static void CheckFieldsForAssetPicker(object obj, string parentPath, VisualElement root, string assetFilterLabel, SerializedObject serializedObject, VisualTreeAsset template)
        {
            if (obj == null) return;

            var type = obj.GetType();
            foreach (var field in type.GetFields())
            {
                var assetPickerAttribute = field.GetCustomAttributes(typeof(AssetPickerAttribute), false).FirstOrDefault() as AssetPickerAttribute;
                var fieldValue = field.GetValue(obj);

                string fieldPath = string.IsNullOrEmpty(parentPath) ? field.Name : $"{parentPath}.{field.Name}";

                if (assetPickerAttribute != null)
                {
                    AssetPickerSource src = new AssetPickerSource
                    {
                        LabelFilter = assetFilterLabel,
                        UnderlyingProp = serializedObject.FindProperty(fieldPath)
                    };

                    AssetPickerDrawer assetPickerDrawer = new AssetPickerDrawer();

                    // Get property type
                    Type propertyType = field.FieldType.IsArray ? field.FieldType.GetElementType() : field.FieldType;

                    root.Add(assetPickerDrawer.CreatePicker(src, template, propertyType));
                }

                // Recursively check nested fields (skip primitives, enums, strings, and value types)
                if (fieldValue != null &&
                    !(field.FieldType.IsPrimitive || field.FieldType.IsEnum || field.FieldType == typeof(string) || field.FieldType.IsValueType))
                {
                    CheckFieldsForAssetPicker(fieldValue, fieldPath, root, assetFilterLabel, serializedObject, template);
                }
            }
        }




    }
}
