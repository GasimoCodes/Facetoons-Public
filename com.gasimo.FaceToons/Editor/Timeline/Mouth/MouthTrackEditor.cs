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
            base.OnCreate(track, copiedFrom);
        }

        public override void OnTrackChanged(TrackAsset track)
        {
            base.OnTrackChanged(track);

            TimelineEditorWindow window = TimelineEditor.GetWindow();

            double currentTime = window.playbackControls.GetCurrentTime();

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

                // Render editor drawer for the clip in the overlay
                FT_EditorOverlay.Instance.Bind(clipAsset);

            }
        }



    }

}
