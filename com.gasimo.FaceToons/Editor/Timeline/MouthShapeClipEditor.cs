using UnityEngine;
using UnityEditor;
using UnityEngine.Timeline;
using UnityEngine.UIElements;
using UnityEditor.Timeline;
using System.Linq;
using System.Collections.Generic;

namespace Gasimo.FaceToons.Mouth.Timeline.Editor
{
    [CustomEditor(typeof(MouthShapeClip))]
    public class MouthShapeClipEditor : UnityEditor.Editor
    {
        private MouthAnimatorBase mouthAnimator;
        private VisualElement rootElement;
        
        public VisualTreeAsset template; // Assign in inspector

        public void OnEnable()
        {
            FindMouthAnimator();
        }

        private void FindMouthAnimator()
        {
            var clip = target as MouthShapeClip;
            if (clip == null) return;

            var timelineAsset = TimelineEditor.inspectedAsset;
            if (timelineAsset == null) return;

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
                }                
            }

            if (track == null) return;


            var director = TimelineEditor.inspectedDirector;
            if (director == null) return;

            var binding = director.GetGenericBinding(track);
            mouthAnimator = binding as MouthAnimatorBase;
        
            // Debug.Log($"MouthAnimator found: {mouthAnimator}", mouthAnimator);
        }

        public override VisualElement CreateInspectorGUI()
        {
            rootElement = new VisualElement();

            // Add default inspector
            var defaultInspector = new IMGUIContainer(() => DrawDefaultInspector());
            rootElement.Add(defaultInspector);

            if (mouthAnimator != null)
            {
                var visualElement = template.Instantiate();
                rootElement.Add(visualElement);

                var gridContainer = visualElement.Q<VisualElement>("Container");
                gridContainer.Clear();

                FT_FrameCollectionBase collection = mouthAnimator.GetMouthCollection();

                // Debug.Log($"Collection: {collection}", collection);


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

                    var expressionElement = CreateExpressionElement(assetPreview, framesField[i].name, i);
                    gridContainer.Add(expressionElement);
                }
            }
            else
            {
                rootElement.Add(new Label("No MouthAnimator found or ExpressionMap not assigned")
                { style = { color = Color.yellow } });
            }

            return rootElement;
        }

        private VisualElement CreateExpressionElement(Texture2D tex, string name, int index)
        {
            var clip = target as MouthShapeClip;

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
                clip.ExpressionValue = index;
                EditorUtility.SetDirty(clip);
                HighlightSelectedExpression(element.parent, index);
            });

            if ((int)clip.ExpressionValue == index)
            {
                element.AddToClassList("selected");
            }

            element.Add(textureElement);
            element.Add(label);
            return element;
        }

        private void HighlightSelectedExpression(VisualElement parent, int selectedIndex)
        {
            foreach (var child in parent.Children())
            {
                child.RemoveFromClassList("selected");
            }
            parent.ElementAt(selectedIndex)?.AddToClassList("selected");
        }
    }
}