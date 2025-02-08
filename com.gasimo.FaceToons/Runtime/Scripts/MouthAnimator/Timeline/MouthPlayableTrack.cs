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
#if UNITY_EDITOR
            MouthAnimatorBase trackBinding = director.GetGenericBinding(this) as MouthAnimatorBase;
            if (trackBinding == null)
                return;

            // These field names are procedurally generated estimations based on the associated property names.
            // If any of the names are incorrect you will get a DrivenPropertyManager error saying it has failed to register the name.
            // In this case you will need to find the correct backing field name.
            // The suggested way of finding the field name is to:
            // 1. Make sure your scene is serialized to text.
            // 2. Search the text for the track binding component type.
            // 3. Look through the field names until you see one that looks correct.
            //driver.AddFromName<RhubarbSprite>(trackBinding.gameObject, "m_MouthShape");
#endif
            base.GatherProperties(director, driver);
        }
    }
}