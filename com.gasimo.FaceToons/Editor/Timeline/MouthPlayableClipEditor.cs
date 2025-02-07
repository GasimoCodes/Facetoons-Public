using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Timeline;
using Gasimo.FaceToons.Mouth.Timeline;
using Gasimo.FaceToons.Eyes.Timeline;

namespace Gasimo.FaceToons.Editor
{
    /// <summary>
    /// Custom Editor for the Timeline clip. Takes care of replacing the clip name and assigning duration property.
    /// </summary>
    [CustomTimelineEditor(typeof(MouthPlayableClipBase))]
    public class MouthPlayableClipEditor : ClipEditor
    {

        Color BgColor = new Color(0.0f, 0.0f, 0.0f, 0.1f);
        Color MainTint = Color.white; // new Color(0.95f, 0.75f, 0.16f, 1f);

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




            var clipo = clip.asset as MouthPlayableClipBase;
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

            var textPlayableasset = clip.asset as MouthPlayableClipBase;

            if (textPlayableasset != null)
            {
                clip.displayName = textPlayableasset.TrackName;
            }
        }

    }
}
