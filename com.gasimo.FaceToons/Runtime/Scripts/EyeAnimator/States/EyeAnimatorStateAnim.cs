using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Gasimo.FaceToons.Eyes.States
{
    /// <summary>
    /// Drives the eye animator state machine with a custom keyframe animation.
    /// </summary>
    [Serializable]
    [CreateAssetMenu(fileName = "EyeAnimatorStateKeyframe", menuName = "Gasimo/Face Toons/States/Eyes/Keyframe")]
    public class EyeAnimatorStateAnim : EyeAnimatorStateBase
    {
        [Serializable]
        public struct EyeKeyframe
        {
            public FT_EyeSet EyeSet;
            public float Duration;

            public EyeKeyframe(FT_EyeSet eyeSet, float duration = 1)
            {
                EyeSet = eyeSet;
                Duration = duration;
            }
        }

        [Header("Animation Settings")]
        public List<EyeKeyframe> Keyframes;

        [Header("Playback Options")]
        public bool loopAnimation = true;
        public bool randomizeStartFrame = false;

        private float timeElapsed;
        private int currentKeyframeIndex;

        public override void OnStateEnter(IEyeController eyeAnimator)
        {
            ResetTimers();

            // Optional: Randomize start frame if enabled
            if (randomizeStartFrame)
            {
                currentKeyframeIndex = Random.Range(0, Keyframes.Count);
            }

            // Set initial eye set and look position
            if (Keyframes.Count > 0)
            {
                ApplyCurrentKeyframe(eyeAnimator);
            }
        }

        public override void OnStateUpdate(IEyeController eyeAnimator, Vector3 lookAtPosition)
        {
            eyeAnimator.LookAtPosition = lookAtPosition;

            if (Keyframes == null || Keyframes.Count == 0) return;

            timeElapsed += Time.deltaTime;

            // Check if current keyframe duration is exceeded
            if (timeElapsed >= Keyframes[currentKeyframeIndex].Duration)
            {
                // Move to next keyframe
                currentKeyframeIndex++;
                timeElapsed = 0;

                // Handle loop or reset
                if (currentKeyframeIndex >= Keyframes.Count)
                {
                    if (loopAnimation)
                    {
                        currentKeyframeIndex = 0;
                    }
                    else
                    {
                        // Optional: You might want to trigger a state exit or stay on last frame
                        return;
                    }
                }

                // Apply new keyframe
                ApplyCurrentKeyframe(eyeAnimator);
            }
        }

        public override void OnStateExit(IEyeController eyeAnimator)
        {
            ResetTimers();
        }

        private void ApplyCurrentKeyframe(IEyeController eyeAnimator)
        {
            var currentKeyframe = Keyframes[currentKeyframeIndex];
            // Set eye set
            eyeAnimator.EyeSet = currentKeyframe.EyeSet;
        }

        void ResetTimers()
        {
            timeElapsed = 0;
            currentKeyframeIndex = 0;
        }
    }
}