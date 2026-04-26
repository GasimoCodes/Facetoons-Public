using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Gasimo.FaceToons.Eyes.Timeline
{
    [TrackColor(0.95f, 0.76f, 0.16f)]
    [TrackClipType(typeof(EyePlayableAssetBase))]
    [TrackBindingType(typeof(FaceToons.Eyes.EyeAnimatorBase))]
    [DisplayName("FaceToons/Eye Track")]
    public class EyeTrackAsset : TrackAsset, ILayerable
    {
        public Playable CreateLayerMixer(PlayableGraph graph, GameObject go, int inputCount)
        {
            WriteTimings();
            return Playable.Null;
        }

        protected override void OnCreateClip(TimelineClip clip)
        {
            clip.SetPostExtrapolationMode(TimelineClip.ClipExtrapolation.Hold);
        }


        public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
        {

            WriteTimings();
            Debug.Log($"<color=cyan>WROTE TRACK TIMING");

            return ScriptPlayable<EyePlayableMixerBehaviour>.Create(graph, inputCount);
        }


        public override void GatherProperties(PlayableDirector director, IPropertyCollector driver)
        {
            base.GatherProperties(director, driver);

            var binding = director.GetGenericBinding(this) as EyeAnimatorBase;
            if (binding)
            {
                // For preview support on the scene object
                driver.AddFromName<EyeAnimator>(binding.gameObject, "lookAtPosition");
                driver.AddFromName<EyeAnimator>(binding.gameObject, "eyeSet");
                driver.AddFromName<EyeAnimator>(binding.gameObject, "eyeClosedAmount");

                // For curves to show up
                foreach (var clip in GetClips())
                {
                    if (clip.curves != null)
                    {
                        driver.AddFromClip(clip.curves);
                    }
                }
            }
        }

        public void WriteTimings()
        {
            foreach (var clip in GetClips())
            {
                var asset = clip.asset as EyePlayableAssetBase;
                if (asset != null && asset.template != null)
                {
                    /*
                    asset.template.clipStart = clip.start;
                    asset.template.clipEnd = clip.end;
                    */
                    asset.clipPassthrough = clip;
                }
            }

            foreach (var TrackAsset in this.GetChildTracks())
            {
                var eyeTrack = TrackAsset as EyeTrackAsset;
                if (eyeTrack != null)
                {
                    foreach (var clip in eyeTrack.GetClips())
                    {
                        var asset = clip.asset as EyePlayableAssetBase;
                        if (asset != null && asset.template != null)
                        {
                            /*
                            asset.template.clipStart = clip.start;
                            asset.template.clipEnd = clip.end;
                            */

                            asset.clipPassthrough = clip;
                        }
                    }
                }
            }
        }

    }


}