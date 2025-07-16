using Gasimo.FaceToons.Eyes;
using Gasimo.FaceToons.Eyes.States;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.Properties;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;


namespace Gasimo.FaceToons.Eyes.Timeline
{
    [DisplayName("Eye State Machine/State Machine Clip")]
    public class EyePlayableAssetStateRandom : EyePlayableAssetBase
    {
        public override string TrackName => overrideTemplate.clipName;



        [Serializable]
        public class EyePlayableAssetStateRandomBehaviour : EyePlayableBehaviourBase, IEyeController
        {
            [SerializeField]
            private EyeAnimatorStateBase stateBase;

            private EyeAnimatorStateBase stateInstance;

            public string clipName
            {
                get
                {
                    if (stateBase == null)
                    {
                        return "<color=gray>No State</color>";
                    }
                    else
                    {
                        return stateBase.name;
                    }

                }
            }

            public Vector3 LookAtPositionTemplate;

            // Set properties for the override
            private Vector2 eyeClosedAmount_override = IEyeController.NO_OVERRIDE2;
            private Vector3 lookAtPosition_override;
            private FT_EyeSet eyeSet_override;

            public EyeAnimatorStateBase StateBase { get => stateBase;}


            // Override the properties
            public override Vector3 lookAtPosition => lookAtPosition_override;
            public override Vector2 eyeClosedAmount => eyeClosedAmount_override;
            public override FT_EyeSet eyeSet => eyeSet_override;


            /// <summary>
            /// Mapping for the eye set
            /// </summary>
            Vector2 IEyeController.EyeClosedAmount { get => eyeClosedAmount_override; set => eyeClosedAmount_override = value; }
            public Vector3 LookAtPosition
            {
                get => lookAtPosition_override;
                set
                {
                    lookAtPosition_override = value;
                }
            }
            public FT_EyeSet EyeSet { get => eyeSet_override; set => eyeSet_override = value; }

            public Vector3 EyesWorldPosition => binding.EyesWorldPosition;
            public Quaternion EyesWorldRotation => binding.EyesWorldRotation;
            public string AssetLabelFilter => binding.AssetLabelFilter;

            public override void ProcessFrame(Playable playable, FrameData info, object playerData)
            {
                // Update state
                stateInstance.OnStateUpdate(this, LookAtPositionTemplate);
                base.ProcessFrame(playable, info, playerData);
            }

            public override void OnBehaviourPlay(Playable playable, FrameData info)
            {
                stateInstance.OnStateEnter(this);
            }

            public override void OnPlayableCreate(Playable playable)
            {
                // Create copy of scriptableObject state to prevent changes to the original
                if (stateBase != null)
                {
                    stateInstance = Instantiate(stateBase);
                }

                base.OnPlayableCreate(playable);
            }

            public override void OnPlayableDestroy(Playable playable)
            {
                base.OnPlayableDestroy(playable);
                DestroyImmediate(stateInstance);
            }

            public void ForceUpdate()
            {

            }


        }

        public EyePlayableAssetStateRandomBehaviour overrideTemplate = new EyePlayableAssetStateRandomBehaviour();


        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var playable = ScriptPlayable<EyePlayableAssetStateRandomBehaviour>.Create(graph, overrideTemplate);
            return playable;
        }




    }
}
