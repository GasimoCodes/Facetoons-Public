using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Timeline;
using static UnityEngine.GraphicsBuffer;
using Gasimo.FaceToon.Mouth.Rhubarb;

namespace Gasimo.FaceToon.Editor
{
    /// <summary>
    /// Custom Editor for the Timeline clip. Takes care of replacing the clip name and assigning duration property.
    /// </summary>
    [CustomTimelineEditor(typeof(MouthPlayableClipBase))]
    public class MouthPlayableClipEditor : ClipEditor
    {

        public override void DrawBackground(TimelineClip clip, ClipBackgroundRegion region)
        {
            // Draw background of blue
            var clipRect = region.position;
            
            var clipObj = clip.asset as MouthPlayableClipBase;

            // Set different color for each mouth shape using math, no need for switch case
            Color clipColor = Color.white;

            if (clipObj != null)
            {
                clipColor = clipObj.TrackColor;
            }

            // Draw the background of the clip
            EditorGUI.DrawRect(clipRect, clipColor);


            base.DrawBackground(clip, region);
        }



        // Called when a clip value, it's attached PlayableAsset, or an animation curve on a template is changed from the TimelineEditor.
        // This is used to keep the displayName of the clip matching the text of the PlayableAsset.
        public override void OnClipChanged(TimelineClip clip)
        {
            var textPlayableasset = clip.asset as MouthPlayableClipBase;

            if (textPlayableasset != null)
            {
                clip.displayName = textPlayableasset.TrackName;
            }
        }

    }
}
