using Codice.Utils;
using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Gasimo.FaceToon.Mouth.Rhubarb
{
    [Serializable]
    public abstract class MouthPlayableClipBase : PlayableAsset, ITimelineClipAsset
    {
        public abstract MouthPlayableBehaviourBase template { get; }

        public ClipCaps clipCaps
        {
            get { return ClipCaps.Blending; }
        }

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var playable = ScriptPlayable<MouthPlayableBehaviourBase>.Create(graph, template);
            return playable;
        }

        public virtual string TrackName
        {
            get { return template.ClipName; }
        }

        public virtual Color TrackColor
        {
            get
            {
                return template.GetColor();
            }
        }
    }


    [Serializable]
    public class MouthPlayableBehaviourBase : PlayableBehaviour
    {
        public virtual FrameCollectionMouth Frames => null;
        public virtual int MouthIndex => -1;


        public virtual Color GetColor()
        {
            // Base color from mouthIndexOverride
            return Color.HSVToRGB((int)MouthIndex / 10f, 0.5f, 0.6f);

        }

        public virtual string ClipName => "Mouth Track";
    }

}





