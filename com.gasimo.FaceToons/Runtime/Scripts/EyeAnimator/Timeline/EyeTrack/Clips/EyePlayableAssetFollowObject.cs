using Gasimo.FaceToons.Eyes;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;


namespace Gasimo.FaceToons.Eyes.Timeline
{
    [DisplayName("Eye LookAt/Follow Object Clip")]
    public class EyePlayableAssetFollowObject : EyePlayableAssetBase
    {
        public override string TrackName => "Eye Follow: " + (overrideTemplate.FollowObject != null ? overrideTemplate.FollowObject.name : "None");

        public ExposedReference<GameObject> FollowObject;

        [System.Serializable]
        public class EyePlayableAssetOverrideBehaviour : EyePlayableBehaviourBase
        {
            public GameObject FollowObject;

            // Override the properties
            public override Vector3 lookAtPosition => (FollowObject != null) ? FollowObject.transform.position : Vector3.zero;
        }

        [HideInInspector]
        public EyePlayableAssetOverrideBehaviour overrideTemplate = new EyePlayableAssetOverrideBehaviour();

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            overrideTemplate.FollowObject = FollowObject.Resolve(graph.GetResolver());
            var playable = ScriptPlayable<EyePlayableAssetOverrideBehaviour>.Create(graph, overrideTemplate);
            return playable;
        }
    }

}
