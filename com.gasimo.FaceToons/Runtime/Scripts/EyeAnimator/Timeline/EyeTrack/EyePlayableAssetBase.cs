using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using Gasimo.FaceToons.Eyes;

namespace Gasimo.FaceToons.Eyes.Timeline
{
    public abstract class EyePlayableAssetBase : PlayableAsset
    {
        public virtual string TrackName => "Eye Clip";

        /// <summary>
        /// Behaviour of the Eye Track. Sets Eye Sets.
        /// </summary>
        [System.Serializable]
        public class EyePlayableBehaviourBase : PlayableBehaviour
        {
            public virtual Vector2 eyeClosedAmount { get; }
            public virtual Vector3 lookAtPosition { get;}
            public virtual FT_EyeSet eyeSet { get; }


            protected IEyeController binding;

            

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

    /// <summary>
    /// Blends multiple eye track clips together. Controls the final eye cover index and look at position.
    /// </summary>
    public class EyePlayableMixerBehaviour : PlayableBehaviour
    {
        // Default values
        private Vector2 defaultEyeCoverIndex;
        private Vector3 defaultEyePosition;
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
        }

        public override void OnPlayableDestroy(Playable playable)
        {
            firstFrameHappened = false;

            var trackBinding = (EyeAnimator)playable.GetGraph().GetResolver() as EyeAnimator;

            if (!trackBinding)
                return;

            // Debug.Log($"Resetting eye track values: {defaultEyeCoverIndex}");

            IEyeController controller = trackBinding;

            controller.EyeClosedAmount = defaultEyeCoverIndex;
            controller.LookAtPosition = defaultEyePosition;
            controller.EyeSet = defaultEyeSet;
        }
    }
}
