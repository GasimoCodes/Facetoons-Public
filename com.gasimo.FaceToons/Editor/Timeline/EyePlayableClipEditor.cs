using Gasimo.FaceToons.Eyes;
using Gasimo.FaceToons.Eyes.Timeline;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Timeline;


namespace Gasimo.FaceToons.Editor
{

    /// <summary>
    /// Custom Editor for the Timeline clip. Takes care of replacing the clip name and assigning duration property.
    /// </summary>
    [CustomTimelineEditor(typeof(EyePlayableAssetBase))]
    public class EyePlayableClipEditor : ClipEditor
    {
        public override ClipDrawOptions GetClipOptions(TimelineClip clip)
        {
            var options = base.GetClipOptions(clip);
            var clipo = clip.asset as EyePlayableAssetBase;

            return options;
        }

        public override void DrawBackground(TimelineClip clip, ClipBackgroundRegion region)
        {
            // Draw background of blue
            var clipRect = region.position;
            var clipColor = new Color(56f / 256, 56f / 256, 56f / 256);
            // EditorGUI.DrawRect(clipRect, clipColor);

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
