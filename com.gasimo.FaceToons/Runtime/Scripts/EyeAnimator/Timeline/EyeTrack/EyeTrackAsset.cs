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
            return Playable.Null;
        }

        public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
        {
            return ScriptPlayable<EyePlayableMixerBehaviour>.Create(graph, inputCount);
        }

    }


}