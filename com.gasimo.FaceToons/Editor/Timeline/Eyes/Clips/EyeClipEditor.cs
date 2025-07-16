
using UnityEditor;
using Gasimo.FaceToons.Eyes.Timeline;
using Gasimo.FaceToons.Eyes;
using System.Linq;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using Gasimo.FaceToons.Shared.Editor;
using System;

namespace Gasimo.FaceToons.Eyes.Timeline.Editor
{
    [CustomEditor(typeof(EyePlayableAssetBase), editorForChildClasses: true)]
    public class EyeClipEditor : UnityEditor.Editor
    {
        IEyeController binding;
        public VisualTreeAsset template;

        public override VisualElement CreateInspectorGUI()
        {

            VisualElement root = new VisualElement();

            serializedObject.Update();

            // Set binding
            var clipo = target as EyePlayableAssetBase;
            
            binding = FindEyeController(clipo);

            // Draw the contents of the Binding.Lave


            // Draw a label
            var label = new Label($"Binding: {binding.AssetLabelFilter}");
            label.style.unityFontStyleAndWeight = FontStyle.Bold;

            root.Add(label);

            // foreach property in serializedObject and its nested properties, check fieldInfo for attribute 
            // if it has  [AssetPickerAttribute], draw a label

            // Recursively check fields for AssetPickerAttribute
            void CheckFieldsForAssetPicker(object obj, string parentPath = "")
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
                            LabelFilter = binding.AssetLabelFilter,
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
                        CheckFieldsForAssetPicker(fieldValue, fieldPath);
                    }
                }
            }

            CheckFieldsForAssetPicker(serializedObject.targetObject);



            InspectorElement.FillDefaultInspector(root, serializedObject, this);


            return root;
        }










        public static IEyeController FindEyeController(EyePlayableAssetBase clip)
        {
            if (clip == null) return null;

            var timelineAsset = TimelineEditor.inspectedAsset;
            if (timelineAsset == null) return null;

            EyeTrackAsset track = null;

            foreach (var trackAsset in timelineAsset.GetOutputTracks())
            {
                if (trackAsset is EyeTrackAsset mtrack)
                {
                    var clips = mtrack.GetClips();
                    if (clips.Any(c => c.asset == clip))
                    {
                        track = mtrack;
                        break;
                    }

                    foreach (var subTrack in mtrack.GetChildTracks())
                    {
                        if (subTrack is EyeTrackAsset subEyeTrack && subEyeTrack.GetClips().Any(c => c.asset == clip))
                        {
                            track = mtrack;
                            break;
                        }
                    }


                }
            }

            if (track == null) return null;


            var director = TimelineEditor.inspectedDirector;
            if (director == null) return null;

            var binding = director.GetGenericBinding(track);
            return binding as IEyeController;
        }
















    }

    class AssetPickerSource : IFilePicker
    {
        public string LabelFilter;

        public string AssetLabel => LabelFilter;

        public SerializedProperty UnderlyingProp;

        public SerializedProperty Property => UnderlyingProp;


    }
}
