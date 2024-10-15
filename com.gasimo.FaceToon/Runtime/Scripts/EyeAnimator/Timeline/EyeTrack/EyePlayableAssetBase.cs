using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using Gasimo.FaceToon.Eyes;

namespace Gasimo.FaceToon.Timeline
{
    public abstract class EyePlayableAssetBase : PlayableAsset
    {
        public virtual string trackName => "Eye Track";

        /// <summary>
        /// Behaviour of the Eye Track. Sets Eye Sets.
        /// </summary>
        [System.Serializable]
        public class EyePlayableBehaviourBase : PlayableBehaviour
        {
            public virtual Vector2 eyeClosedAmount { get; }
            public virtual Vector3 lookAtPosition { get;}
            public virtual CA_EyeSet eyeSet { get; }


            protected IEyeController binding;

            public override void ProcessFrame(Playable playable, FrameData info, object playerData)
            {

                var bind = playerData as EyeAnimator;

                if (!bind)
                    return;

                binding = bind;
                
                binding.EyeSet = eyeSet;
                binding.EyeClosedAmount = eyeClosedAmount;

                if (lookAtPosition != null)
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

    /// <summary>
    /// Blends multiple eye track clips together. Controls the final eye cover index and look at position.
    /// </summary>
    public class EyePlayableMixerBehaviour : PlayableBehaviour
    {
        // Default values
        private Vector2 defaultEyeCoverIndex;
        private Vector3 defaultEyePosition;
        private CA_EyeSet defaultEyeSet;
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

            // Initialize accumulators for blending
            Vector2 blendedEyeClosedAmount = Vector2.zero;
            Vector3 blendedLookAtPosition = Vector3.zero;
            CA_EyeSet blendedEyeSet = null;
            float totalWeight = 0f;

            // Loop through all inputs (clips) on the track
            int inputCount = playable.GetInputCount();
            for (int i = 0; i < inputCount; i++)
            {
                float inputWeight = playable.GetInputWeight(i);
                if (inputWeight > 0f)
                {
                    var inputPlayable = (ScriptPlayable<EyePlayableAssetBase.EyePlayableBehaviourBase>)playable.GetInput(i);
                    var behaviour = inputPlayable.GetBehaviour();

                    // Blend EyeClosedAmount and LookAtPosition with weighted values
                    blendedEyeClosedAmount += behaviour.eyeClosedAmount * inputWeight;
                    blendedLookAtPosition += behaviour.lookAtPosition * inputWeight;

                    // If blending EyeSets, handle it (assuming simple override, or you can implement custom blending logic)
                    if (blendedEyeSet == null || inputWeight > totalWeight)
                    {
                        blendedEyeSet = behaviour.eyeSet;
                    }

                    totalWeight += inputWeight;
                }
            }

            // Apply the blended values to the binding
            if (totalWeight > 0f)
            {
                controller.EyeClosedAmount = blendedEyeClosedAmount;
                controller.LookAtPosition = blendedLookAtPosition;
                controller.EyeSet = blendedEyeSet;
            }
            else
            {
                // Revert to default values when no clip is active
                controller.EyeClosedAmount = defaultEyeCoverIndex;
                controller.LookAtPosition = defaultEyePosition;
                controller.EyeSet = defaultEyeSet;
            }
        }

        public override void OnPlayableDestroy(Playable playable)
        {
            firstFrameHappened = false;

            var trackBinding = (EyeAnimator)playable.GetGraph().GetResolver() as EyeAnimator;

            if (!trackBinding)
                return;

            Debug.Log($"Resetting eye track values: {defaultEyeCoverIndex}");

            IEyeController controller = trackBinding;

            controller.EyeClosedAmount = defaultEyeCoverIndex;
            controller.LookAtPosition = defaultEyePosition;
            controller.EyeSet = defaultEyeSet;
        }
    }
}
