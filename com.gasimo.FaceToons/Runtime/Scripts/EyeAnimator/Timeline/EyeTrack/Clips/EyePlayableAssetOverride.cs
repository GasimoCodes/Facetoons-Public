using Gasimo.FaceToons.Eyes;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;


namespace Gasimo.FaceToons.Eyes.Timeline
{
    [DisplayName("Eye Override/Per-Eye Clip")]
    public class EyePlayableAssetOverride : EyePlayableAssetBase
    {
        public override string TrackName => "Eye Override (Per-Eye)";

        [System.Serializable]
        public class EyePlayableAssetOverrideBehaviour : EyePlayableBehaviourBase
        {

            [Header("Override")]
            public Vector2 eyeClosedAmount_override = Vector2.zero;

            public Vector3 lookAtPosition_override;

            public FT_EyeSet eyeSet_override;


            // Override the properties
            public override Vector3 lookAtPosition => lookAtPosition_override;
            public override Vector2 eyeClosedAmount => eyeClosedAmount_override;
            public override FT_EyeSet eyeSet => eyeSet_override;
        }

        public EyePlayableAssetOverrideBehaviour overrideTemplate = new EyePlayableAssetOverrideBehaviour();

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var playable = ScriptPlayable<EyePlayableAssetOverrideBehaviour>.Create(graph, overrideTemplate);
            return playable;
        }
    }

}
