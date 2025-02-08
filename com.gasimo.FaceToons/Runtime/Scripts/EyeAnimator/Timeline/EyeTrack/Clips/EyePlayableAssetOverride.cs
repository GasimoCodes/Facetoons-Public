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
            [OverrideFloat]
            public float leftEyeClosed = -1;
            [OverrideFloat]
            public float rightEyeClosed = -1;

            // To-do: Make this appear local in editor? Add Handles?
            public Vector3 lookAtPosition_Override = new();

            public FT_EyeSet eyeSet_override;


            // Override the properties
            public override Vector3 lookAtPosition
            {
                get
                {
                    /*
                    if (binding != null)
                    {
                        // offset from binding
                        lookAtPosition_Local.WorldPositionOffset = binding.EyesWorldPosition;
                        lookAtPosition_Local.QuaternionOffset = binding.EyesWorldRotation;
                    }

                    if(lookAtPosition_Local.LocalValue == IEyeController.NO_OVERRIDE3)
                    {
                        return Vector3.zero;
                    }

                    return lookAtPosition_Local.GetFinalValue(); */
                    return lookAtPosition_Override;
                }
            }


            public override Vector2 eyeClosedAmount => new Vector2(leftEyeClosed, rightEyeClosed);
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
