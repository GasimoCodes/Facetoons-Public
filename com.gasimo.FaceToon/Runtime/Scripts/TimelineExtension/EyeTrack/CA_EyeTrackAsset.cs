using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Gasimo.FaceToon.Timeline
{
    [TrackColor(0.9f, 0.5f, 0.5f)]
    [TrackClipType(typeof(EyePlayableAssetBase))]
    [TrackBindingType(typeof(FaceToon.Eyes.EyeAnimator))]
    
    public class CA_EyeTrackAsset : TrackAsset, ILayerable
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