using Gasimo.FaceToon.Timeline;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Timeline;
using static UnityEngine.GraphicsBuffer;


namespace Gasimo.FaceToon.Editor
{
    /// <summary>
    /// Custom Editor for the Timeline clip. Takes care of replacing the clip name and assigning duration property.
    /// </summary>
    [CustomTimelineEditor(typeof(EyePlayableAssetBase))]
    public class EyePlayableClipEditor : ClipEditor
    {


        public override void DrawBackground(TimelineClip clip, ClipBackgroundRegion region)
        {
            // Draw background of blue
            var clipRect = region.position;
            var clipColor = new Color(0.0f, 0.0f, 1.0f, 0.5f);
            EditorGUI.DrawRect(clipRect, clipColor);


            base.DrawBackground(clip, region);
        }



        // Called when a clip value, it's attached PlayableAsset, or an animation curve on a template is changed from the TimelineEditor.
        // This is used to keep the displayName of the clip matching the text of the PlayableAsset.
        public override void OnClipChanged(TimelineClip clip)
        {
            var textPlayableasset = clip.asset as EyePlayableAssetBase;

            if (textPlayableasset != null && !string.IsNullOrEmpty(textPlayableasset.TrackName))
                clip.displayName = textPlayableasset.TrackName;
        }

    }
}
