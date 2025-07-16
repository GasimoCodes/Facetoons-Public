using Gasimo.FaceToons.Mouth.Timeline;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine;
using System.ComponentModel;
using UnityEditor;

namespace Gasimo.FaceToons.Mouth.Timeline
{
    [TrackColor(0.95f, 0.46f, 0.16f)]
    [TrackClipType(typeof(MouthPlayableClipBase))]
    [TrackBindingType(typeof(MouthAnimatorBase))]
    [DisplayName("FaceToons/Mouth Track")]
    public class MouthPlayableTrack : TrackAsset, ILayerable
    {
        public Playable CreateLayerMixer(PlayableGraph graph, GameObject go, int inputCount)
        {
            return Playable.Null;
        }

        public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
        {
            return ScriptPlayable<MouthPlayabeMixerBehaviour>.Create(graph, inputCount);
        }


        // Please note this assumes only one component of type MouthShapeSetter on the same gameobject.
        public override void GatherProperties(PlayableDirector director, IPropertyCollector driver)
        {
            base.GatherProperties(director, driver);

            var binding = director.GetGenericBinding(this) as MouthAnimatorBase;
            if (binding)
            {
                driver.AddFromName<MouthAnimatorBase>(binding.gameObject, "spriteIndex");
                driver.AddFromName<MouthAnimatorBase>(binding.gameObject, "sprites");
            }

        }
    }
}