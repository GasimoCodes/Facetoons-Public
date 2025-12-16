using Gasimo.FaceToons.Eyes;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using static Gasimo.FaceToons.Eyes.Timeline.EyePlayableAssetBase;

namespace Gasimo.FaceToons.Eyes.Timeline
{
    public abstract class EyePlayableAssetBase : PlayableAsset, ITimelineClipAsset
    {
        public virtual string TrackName => "Eye Clip";

#if UNITY_EDITOR
        public virtual Texture2D TrackIcon => (Texture2D)EditorGUIUtility.GetIconForObject(this);
#else

        public virtual Texture2D TrackIcon => null;
#endif

        public ClipCaps clipCaps => ClipCaps.Blending | ClipCaps.Extrapolation;


        [System.Serializable]
        public class EyePlayableBehaviourBase : PlayableBehaviour
        {

            public virtual Vector2 eyeClosedAmount => IEyeController.NO_OVERRIDE2;
            public virtual Vector3 lookAtPosition { get; }
            public virtual FT_EyeSet eyeSet { get; }
            public IEyeController binding;

            public virtual AnimationClip GetAnimationClip() { return null; }

            public override void ProcessFrame(Playable playable, FrameData info, object playerData)
            {
                var bind = playerData as EyeAnimator;
                if (!bind)
                    return;
                binding = bind;

                binding.EyeSet = eyeSet;
                binding.EyeClosedAmount = eyeClosedAmount;
                if (lookAtPosition != Vector3.zero)
                {
                    binding.LookAtPosition = lookAtPosition;
                }
            }
        }

        public EyePlayableBehaviourBase template;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var playable = ScriptPlayable<EyePlayableBehaviourBase>.Create(graph, template);
            return playable;
        }

    }



    public class EyePlayableMixerBehaviour : PlayableBehaviour
    {
        private Vector2 defaultEyeCoverIndex = IEyeController.NO_OVERRIDE2;
        private Vector3 defaultEyePosition = Vector3.zero;

        private FT_EyeSet defaultEyeSet;
        private bool firstFrameHappened = false;

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            var trackBinding = playerData as EyeAnimator;
            if (!trackBinding)
                return;

            IEyeController controller = trackBinding;
            if (!firstFrameHappened)
            {
                defaultEyeCoverIndex = controller.EyeClosedAmount;
                defaultEyePosition = controller.LookAtPosition;
                defaultEyeSet = controller.EyeSet;
                firstFrameHappened = true;
            }

            int inputCount = playable.GetInputCount();

            // Separate accumulators for each property
            Vector3 blendedLookAtPosition = Vector3.zero;
            Vector2 blendedEyeClosed = Vector2.zero;
            float lookAtWeight = 0f;
            float eyeClosedWeight = 0f;
            FT_EyeSet lastValidEyeSet = defaultEyeSet;

            // Process all input playables
            for (int i = 0; i < inputCount; i++)
            {
                float inputWeight = playable.GetInputWeight(i);
                if (inputWeight <= 0f)
                    continue;

                if(inputWeight == 1)
                {
                    lastValidEyeSet = defaultEyeSet;
                }

                var inputPlayable = (ScriptPlayable<EyePlayableBehaviourBase>)playable.GetInput(i);
                var input = inputPlayable.GetBehaviour();

                var animationClip = input.GetAnimationClip();

                // Process LookAtPosition independently
                if (input.lookAtPosition != Vector3.zero)
                {
                    if (inputWeight == 1)
                    {
                        blendedLookAtPosition = Vector3.zero;
                        lookAtWeight = 0f;
                    }

                    blendedLookAtPosition = input.lookAtPosition;
                    lookAtWeight = 1;
                }

                // Process EyeClosedAmount independently
                if (input.eyeClosedAmount != IEyeController.NO_OVERRIDE2)
                {
                    if (inputWeight == 1)
                    {
                        blendedEyeClosed = Vector2.zero;
                        eyeClosedWeight = 0f;
                    }

                    blendedEyeClosed += input.eyeClosedAmount * inputWeight;
                    eyeClosedWeight += inputWeight;
                }

                // Debug.Log("EyeSet: " + input.eyeClosedAmount + " for " + input.ToString() + "W " + inputWeight);

                // For EyeSet, use the last valid one based on weight
                if (input.eyeSet != null)
                {
                    lastValidEyeSet = input.eyeSet;
                }
            }

            // Apply the final blended values
            if (lookAtWeight > 0f)
            {
                controller.LookAtPosition = blendedLookAtPosition / lookAtWeight;
            }

            if (eyeClosedWeight > 0f)
            {
                controller.EyeClosedAmount = blendedEyeClosed / eyeClosedWeight;
            }

            // Apply the last valid eye set
            controller.EyeSet = lastValidEyeSet;
        }


        public override void OnPlayableDestroy(Playable playable)
        {
            firstFrameHappened = false;
            var trackBinding = (EyeAnimator)playable.GetGraph().GetResolver() as EyeAnimator;
            if (!trackBinding)
                return;

            IEyeController controller = trackBinding;
            controller.EyeClosedAmount = defaultEyeCoverIndex;
            controller.LookAtPosition = defaultEyePosition;
            controller.EyeSet = defaultEyeSet;
        }
    }
}