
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
        public VisualTreeAsset pill;

        public override VisualElement CreateInspectorGUI()
        {

            VisualElement root = new VisualElement();

            serializedObject.Update();

            // Set binding
            var clipo = target as EyePlayableAssetBase;
            
            binding = FindEyeController(clipo);

            // Draw the contents of the Binding.Lave



            // Draw a label
            
            VisualElement labelContainer = pill.CloneTree();
            var label = labelContainer.Q<Label>("CharLabel");
            label.text = binding != null ? binding.AssetLabelFilter : "No Eye Controller Bound";

            VisualElement icon = labelContainer.Q<VisualElement>("Icon");
            
            // Get editor icon. Ensure the icon is filtered
            Texture2D tex = EditorGUIUtility.IconContent("d_FilterByLabel@2x").image as Texture2D;
            tex.filterMode = FilterMode.Bilinear; // Ensure the texture is smooth
            icon.style.backgroundImage = tex;

            labelContainer.tooltip = "The asset label filter used to query which options appear in the quick-selection clip UI. To add a filter, set it up in the FaceToons Animator Component setup in the binding.";

            root.Add(labelContainer);

            // foreach property in serializedObject and its nested properties, check fieldInfo for attribute 
            // if it has  [AssetPickerAttribute], draw a label

            // Recursively check fields for AssetPickerAttribute


            if (binding == null)
            {
                HelpBox hb = new HelpBox("<b>No Eye Controller Bound</b>\nExpression Picker Disabled.", HelpBoxMessageType.Warning);
                root.Add(hb);

            }
            else
            {
                AssetPickerDrawer.CheckFieldsForAssetPicker(serializedObject.targetObject, "", root, binding.AssetLabelFilter, serializedObject, template);
            }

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
