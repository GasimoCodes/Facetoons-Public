using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Timeline;
using Gasimo.FaceToon.Mouth.Rhubarb;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using Gasimo.FaceToon.Mouth.Rhubarb.Editor;
using System.Collections.Generic;

namespace Gasimo.FaceToon.Editor
{
    /// <summary>
    /// Custom Editor for the Timeline clip. Takes care of replacing the clip name and assigning duration property.
    /// </summary>
    [CustomTimelineEditor(typeof(MouthLipSyncClip))]
    public class MouthLipSyncClipEditor : ClipEditor
    {

        private Texture2D AudioWaveformPreview;

        public override void DrawBackground(TimelineClip clip, ClipBackgroundRegion region)
        {
            // Draw background of blue
            var clipRect = region.position;

            var clipObj = clip.asset as MouthLipSyncClip;

            // Draw the audio preview
            Color clipColor = new Color(0.5f, 0.2f, 0.2f);

            if (AudioWaveformPreview)
            {
                EditorGUI.DrawPreviewTexture(clipRect, AudioWaveformPreview, null, ScaleMode.StretchToFill);
            }
            else
            {
                EditorGUI.DrawRect(clipRect, clipColor);
            }

            base.DrawBackground(clip, region);
        }

        public async void RenderAudioWave(AudioClip clip)
        {

            if (clip == null)
            {
                AudioWaveformPreview = null;
                return;
            }

            // Get asset preview from the audio clip
            AudioWaveformPreview = AssetPreview.GetAssetPreview(clip);
        }

        // Called when a clip value, it's attached PlayableAsset, or an animation curve on a template is changed from the TimelineEditor.
        // This is used to keep the displayName of the clip matching the text of the PlayableAsset.
        public override void OnClipChanged(TimelineClip clip)
        {
            if (clip.asset is MouthLipSyncClip lipSyncClip)
            {
                if (lipSyncClip.templateOverride.AudioClip != null)
                {
                    RenderAudioWave(lipSyncClip.templateOverride.AudioClip);
                    return;
                }

                clip.displayName = lipSyncClip.templateOverride.ClipName;


            }

            AudioWaveformPreview = null;
        }

        public override void OnCreate(TimelineClip clip, TrackAsset track, TimelineClip clonedFrom)
        {
            base.OnCreate(clip, track, clonedFrom);
        }

    }


    [CustomEditor(typeof(MouthLipSyncClip))]
    public class MouthLipSyncAssetEditor : UnityEditor.Editor
    {

        public override VisualElement CreateInspectorGUI()
        {

            var root = new VisualElement();

            // Render the default inspector

            InspectorElement.FillDefaultInspector(root, serializedObject, this);
            var clip = target as MouthLipSyncClip;


            // Add UIToolkit button

            Button button = new Button(() =>
            {

                TimelineAsset timeline = TimelineEditor.inspectedAsset;
                var (clipT, track) = GetClipAndTrack(clip);






                if (clipT == null)
                {
                    Debug.LogError("clipT is null. Try saving and refreshing the timeline.");
                    return;
                }

                if (track == null)
                {
                    Debug.LogError("trackRef is null. Try saving and refreshing the timeline.");
                    return;
                }


                // Open the Rhubarb window

                RhubarbTimelineWindow.OpenWindow(clip.templateOverride, clipT, track);

            });

            button.text = "Open LipSync Baker";

            root.Add(button);

            serializedObject.ApplyModifiedProperties();


            return root;

        }



        private (TimelineClip, MouthPlayableTrack) GetClipAndTrack(MouthLipSyncClip clipToCompare)
        {
            TimelineAsset timeline = TimelineEditor.inspectedAsset;

            List<TrackAsset> tracks = new();

            foreach (var t in timeline.GetRootTracks())
            {
                if (t is MouthPlayableTrack)
                {
                    tracks.Add(t);
                    tracks.AddRange(t.GetChildTracks());
                }
            }


            foreach (var t in tracks)
            {
                if (t is MouthPlayableTrack)
                {
                    foreach (var clip in t.GetClips())
                    {
                        if (clip.asset is MouthLipSyncClip cl && cl == clipToCompare)
                        {
                            return (clip, t as MouthPlayableTrack);
                        }
                    }
                }
            }

            return (null, null);
        }



    }






}
