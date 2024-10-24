using UnityEngine;
using UnityEngine.Timeline;
using UnityEditor.Timeline;
using UnityEngine.Playables;
using System.Collections.Generic;
using UnityEditor;
using Gasimo.FaceToons.Mouth.Timeline;

namespace Gasimo.FaceToons.Editor
{

    [CustomTimelineEditor(typeof(MouthPlayableTrack))]
    public class LipSyncTrackEditor : TrackEditor
    {
        public override void OnCreate(TrackAsset track, TrackAsset copiedFrom)
        {
            base.OnCreate(track, copiedFrom);
        }

        public override void OnTrackChanged(TrackAsset track)
        {
            base.OnTrackChanged(track);
        }
        /*
        public override void GetSubTimelines(TrackAsset track, PlayableDirector director, List<PlayableDirector> subTimelines)
        {
            base.GetSubTimelines(track, director, subTimelines);
        }

        

        // Override this method to handle drag and drop
        public override void OnDropAsset(TrackAsset track, UnityEngine.Object asset, int rowIndex)
        {
            if (asset is AudioClip audioClip)
            {
                // Show conversion window
                if (EditorUtility.DisplayDialog("Convert to LipSync",
                    "Do you want to convert this AudioClip to a LipSync clip?", "Yes", "No"))
                {
                    CreateLipSyncClip(track as LipSyncTrack, audioClip);
                }
            }
            else
            {
                base.OnDropAsset(track, asset, rowIndex);
            }
        }

        private void CreateLipSyncClip(LipSyncTrack track, AudioClip audioClip)
        {
            // Create a new LipSyncClip
            var lipSyncClip = ScriptableObject.CreateInstance<LipSyncClip>();
            lipSyncClip.audioClip = audioClip;

            // Add the clip to the track
            TimelineEditor.AddClipToTrack(lipSyncClip, track, TimelineEditor.GetPlayHeadTime());
        }*/
    }
}