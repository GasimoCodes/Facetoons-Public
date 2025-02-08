using UnityEngine;
using UnityEngine.Timeline;
using UnityEditor.Timeline;
using UnityEngine.Playables;
using System.Collections.Generic;
using UnityEditor;
using Gasimo.FaceToons.Mouth.Timeline;
using UnityEngine.UIElements;
using UnityEditor.Search;
using UnityEditor.UIElements;

namespace Gasimo.FaceToons.Editor
{

    [CustomTimelineEditor(typeof(MouthPlayableTrack))]
    public class MouthTrackEditor : TrackEditor
    {
        public override void OnCreate(TrackAsset track, TrackAsset copiedFrom)
        {
            Debug.Log("Track changed");
            base.OnCreate(track, copiedFrom);
        }

        public override void OnTrackChanged(TrackAsset track)
        {
            base.OnTrackChanged(track);

            // Show new overlay
            var overlay = FT_EditorOverlay.Instance.root;


            TimelineEditorWindow window = TimelineEditor.GetWindow();

            double currentTime = window.playbackControls.GetCurrentTime();

            Debug.Log($"Current time: {currentTime}");

            // Get the current clip

            foreach (var clip in track.GetClips())
            {
                // Get the clip's asset which is under the play head
                var clipAsset = clip.asset as MouthPlayableClipBase;

                // Debug.Log($"Clip: {clipAsset} time {clip.start} - {clip.end} current {currentTime}");
                // IF clip start/End time is not within current time, skip
                if (clip.start > currentTime || clip.end < currentTime)
                {
                    continue;
                }

                Debug.Log("Track found");

                SerializedObject serializedObject = new SerializedObject(clipAsset);

                // Render editor drawer for the clip in the overlay
                UnityEditor.Editor customWindow = UnityEditor.Editor.CreateEditor(clipAsset);
                FT_EditorOverlay.Instance.AddRigBind(customWindow);

                // overlay.Add(customWindow.CreateInspectorGUI());
                overlay.Add(new Label("Hello " + clip.start));

            }
        }



    }

    /*
    [CustomTimelineEditor(typeof(MouthPlayableTrack))]
    public class LipSyncTrackEditorWindow : UnityEditor.Editor
        {
        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();

            var clip = target as MouthPlayableClipBase;

            if (clip == null)
            {
                return root;
            }

            var serializedObject = new SerializedObject(clip);

            var expressionProperty = serializedObject.FindProperty("expression");

            var expressionField = new PropertyField(expressionProperty);

            root.Add(expressionField);

            return root;
        }
    }*/

}
