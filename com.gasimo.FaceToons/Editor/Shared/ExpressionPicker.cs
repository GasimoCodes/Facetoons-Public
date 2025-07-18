using UnityEngine;
using UnityEditor;
using UnityEngine.Timeline;
using UnityEngine.UIElements;
using UnityEditor.Timeline;
using System.Linq;
using System.Collections.Generic;
using System;
using Gasimo.FaceToons.Eyes;
using Gasimo.FaceToons.Editor;
using Gasimo.FaceToons.Eyes.Timeline;
using System.Xml;

namespace Gasimo.FaceToons.Mouth.Timeline.Editor
{
    public class ExpressionPicker
    {
        public IExpressionContainer expressions;
        private VisualElement containerParent;

        private Button clearButton;
        private Label nameLabel;

        public VisualElement CreatePicker(IExpressionContainer expressions, UnityEngine.Object clip, VisualTreeAsset template)
        {
            VisualElement rootElement = new VisualElement();
            this.expressions = expressions;

            var visualElement = template.Instantiate();
            rootElement.Add(visualElement);

            var gridContainer = visualElement.Q<VisualElement>("Container");
            gridContainer.Clear();

            clearButton = visualElement.Q<Button>("ClearButton");
            nameLabel = visualElement.Q<Label>("NameLabel");

            clearButton.visible = false;
            clearButton.style.display = DisplayStyle.None;

            nameLabel.text = expressions.ExpressionMap?.name ?? "No Expression Map";

            FT_FrameCollectionBase collection = expressions.ExpressionMap;

            if (collection == null)
            {
                rootElement.Add(new Label("Mouth collection is not derivative of a FT_FrameCollectionBase, picker is disabled.")
                { style = { color = Color.yellow } });
                return rootElement;
            }

            List<FT_FrameBase> framesField = collection.Frames;

            for (int i = 0; i < framesField.Count; i++)
            {
                if (framesField[i] == null)
                {
                    Debug.LogWarning($"FaceToons found missing frame in collection {collection.name}. Default icon will be used.", collection);
                    continue;
                }

                Texture2D assetPreview = framesField[i].GetTextures()[0];
                // Debug.Log($"AssetPreview: {assetPreview}", assetPreview);

                if (assetPreview == null)
                {
                    // Use script icon
                    assetPreview = (Texture2D)EditorGUIUtility.ObjectContent(null, framesField[i].GetType()).image;
                    Debug.LogWarning($"FaceToons found missing texture in frame {framesField[i].name}. Default icon will be used.", framesField[i]);
                }

                var expressionElement = CreateExpressionElement(assetPreview, framesField[i].name, i, clip, expressions);
                gridContainer.Add(expressionElement);
            }

            return rootElement;
        }
        private VisualElement CreateExpressionElement(Texture2D tex, string name, int index, UnityEngine.Object clip, IExpressionContainer container)
        {

            var element = new VisualElement();
            element.style.flexGrow = 0;
            element.style.width = 60;
            element.style.height = 80;

            var textureElement = new VisualElement();

            textureElement.style.flexGrow = 1;
            textureElement.style.backgroundImage = new StyleBackground(tex);

            var label = new Label(name);
            label.style.unityTextAlign = TextAnchor.UpperCenter;

            element.RegisterCallback<ClickEvent>(evt =>
            {
                Undo.RecordObject(clip, "Change Mouth Shape");
                container.ExpressionValue = index;
                EditorUtility.SetDirty(clip);
                HighlightSelectedExpression(element.parent, index);
            });

            if ((int)container.ExpressionValue == index)
            {
                element.AddToClassList("selected");
            }

            element.Add(textureElement);
            element.Add(label);
            return element;
        }
        public void HighlightSelectedExpression(VisualElement parent, int selectedIndex)
        {
            foreach (var child in parent.Children())
            {
                child.RemoveFromClassList("selected");
            }
            parent.ElementAt(selectedIndex)?.AddToClassList("selected");
        }
        
        public static MouthAnimatorBase FindMouthAnimator(MouthPlayableClipBase clip)
        {
            if (clip == null) return null;

            var timelineAsset = TimelineEditor.inspectedAsset;
            if (timelineAsset == null) return null;

            MouthPlayableTrack track = null;

            foreach (var trackAsset in timelineAsset.GetOutputTracks())
            {
                if (trackAsset is MouthPlayableTrack mtrack)
                {
                    var clips = mtrack.GetClips();
                    if (clips.Any(c => c.asset == clip))
                    {
                        track = mtrack;
                        break;
                    }

                    foreach (var subTrack in mtrack.GetChildTracks())
                    {
                        if (subTrack is MouthPlayableTrack subEyeTrack && subEyeTrack.GetClips().Any(c => c.asset == clip))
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
            return binding as MouthAnimatorBase;
        }
    }
}