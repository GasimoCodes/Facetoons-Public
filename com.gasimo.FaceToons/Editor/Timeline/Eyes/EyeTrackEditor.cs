using Gasimo.FaceToons.Eyes;
using Gasimo.FaceToons.Eyes.Timeline;
using UnityEditor.Timeline;
using UnityEngine.Timeline;
using UnityEngine;
using NUnit.Framework;

namespace Gasimo.FaceToons.Editor.Timeline
{
    [CustomTimelineEditor(typeof(EyeTrackAsset))]
    public class EyeTrackEditor : TrackEditor
    {

        public override void OnCreate(TrackAsset track, TrackAsset copiedFrom)
        {
            base.OnCreate(track, copiedFrom);
        }

        /*
        public override Object GetBindingFrom(Object candidate, TrackAsset track)
        {
            UpdateBinding(track);
            return base.GetBindingFrom(candidate, track);

        }

        public override void OnTrackChanged(TrackAsset track)
        {
            base.OnTrackChanged(track);
            UpdateBinding(track);

        }
        */

        public void UpdateBinding(TrackAsset track)
        {


            TimelineEditorWindow window = TimelineEditor.GetWindow();

            double currentTime = window.playbackControls.GetCurrentTime();

            IEyeController eyeController = null;

            EyeTrackAsset eyeTrack = track as EyeTrackAsset;
            var director = TimelineEditor.inspectedDirector;


            Object binding = null;

            if (track.isSubTrack)
            {
                binding = director.GetGenericBinding(track.parent);
            }
            else
            {
                binding = director.GetGenericBinding(track);
            }

            // Get bind
            eyeController = binding as IEyeController;


            // Get clips
            foreach (var clip in track.GetClips())
            {

                var clipAsset = clip.asset as EyePlayableAssetBase;
                clipAsset.template.binding = eyeController;

                if (clip.start > currentTime || clip.end < currentTime)
                {
                    continue;
                }


                // Render editor drawer for the clip in the overlay
                // FT_EditorOverlay.Instance.Bind(clipAsset);

            }

            foreach (var subTrack in track.GetChildTracks())
            {
                if (subTrack is EyeTrackAsset subEyeTrack)
                {
                    UpdateBinding(subEyeTrack);
                }
            }
        }


    }
}
