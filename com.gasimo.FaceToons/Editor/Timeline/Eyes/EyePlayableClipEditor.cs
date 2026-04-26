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

        Color BgColor = new Color(0.0f, 0.0f, 0.0f, 0.1f);
        Color MainTint = Color.white; // new Color(0.95f, 0.75f, 0.16f, 1f);

        public override ClipDrawOptions GetClipOptions(TimelineClip clip)
        {
            var options = base.GetClipOptions(clip);
            var clipo = clip.asset as EyePlayableAssetBase;

            return options;
        }

        public override void DrawBackground(TimelineClip clip, ClipBackgroundRegion region)
        {

            var clipo = clip.asset as EyePlayableAssetBase;

            // Draw background of blue
            var clipRect = region.position;
            var clipIcon = clipo.TrackIcon;

            // Add Icon
            var icon = clipIcon;

            // Render icon into rect
            var iconRect = new Rect(clipRect.x + 2, clipRect.y + 2, 16, 16);
            GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit, true, 0, MainTint, 0, 0);

            // Draw background to left bottom corner with icon being only halfway visible (half of it is under the clip)
            iconRect = new Rect { x = (float)region.startTime, y = clipRect.y + clipRect.height - 84, width = 100, height = 100 };
            GUI.DrawTexture(iconRect, icon, ScaleMode.StretchToFill, true, 0, BgColor, 0, 0);


            base.DrawBackground(clip, region);
        }



        // Called when a clip value, it's attached PlayableAsset, or an animation curve on a template is changed from the TimelineEditor.
        // This is used to keep the displayName of the clip matching the text of the PlayableAsset.
        public override void OnClipChanged(TimelineClip clip)
        {
            var textPlayableasset = clip.asset as EyePlayableAssetBase;

            string textTime = "";
            var asset = clip.asset as EyePlayableAssetBase;
            if (asset != null && asset.template != null)
            {
                // textTime = "s: " + asset.template.owningClip.start + " e: " + asset.template.owningClip.end;
            }

            if (textPlayableasset != null && !string.IsNullOrEmpty(textPlayableasset.TrackName))
                clip.displayName = textPlayableasset.TrackName + " (" + textTime + "s)";
        }

    }
}
