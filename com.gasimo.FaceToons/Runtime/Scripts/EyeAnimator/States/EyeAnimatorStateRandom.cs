using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Gasimo.FaceToons.Eyes.States
{
    /// <summary>
    /// Drives the eye animator state machine with random eye movements and blinks.
    /// </summary>
    [Serializable]
    [CreateAssetMenu(fileName = "EyeAnimatorStateRandom", menuName = "Gasimo/Face Toons/States/Eyes/Random")]
    public class EyeAnimatorStateRandom : EyeAnimatorStateBase
    {
        [Header("Setup")]
        /// <summary>
        /// How often the eyes will blink.
        /// </summary>
        public Vector2 minMaxBlinkTime = new Vector2(5, 12);

        /// <summary>
        /// How often the eyes will look around.
        /// </summary>
        public Vector2 minMaxLookTime = new Vector2(5, 12);

        public Vector2 minMaxLookDistanceChange = new Vector2(-1, 1);

        [Header("Frames")]
        [SerializeField]
        private FT_EyeSet eyeSet;

        public int openIndex = 1;
        public int blinkIndex = 4;

        [Header("Animation Timing")]
        public float blinkAnimationSpeed = 0.1f;
        public float closedEyeHoldTime = 0.1f;

        private float blinkTime;
        private float lookTime;

        /// <summary>
        /// The type of blink animation.
        /// </summary>
        public BlinkType blinkType = BlinkType.Smooth;

        public enum BlinkType
        {
            Smooth,
            Cartoony,
            NoTransition
        }

        public override void OnStateEnter(IEyeController eyeAnimator)
        {
            blinkTime = Random.Range(minMaxBlinkTime.x, minMaxBlinkTime.y);
            lookTime = 0;
            eyeAnimator.EyeSet = eyeSet;
        }

        public override void OnStateUpdate(IEyeController eyeAnimator, Vector3 lookAtPosition)
        {
            float d = Time.deltaTime;

            if (blinkTime <= 0)
            {
                _ = DoBlink(eyeAnimator);
                blinkTime = Random.Range(minMaxBlinkTime.x, minMaxBlinkTime.y);
            }

            if (lookTime <= 0)
            {
                DoMoveIris(eyeAnimator, lookAtPosition);
                lookTime = Random.Range(minMaxLookTime.x, minMaxLookTime.y);
            }

            blinkTime -= d;
            lookTime -= d;
        }

        public override void OnStateExit(IEyeController eyeAnimator)
        {
        }

        private void DoMoveIris(IEyeController eyeAnimator, Vector3 lookAtPosition)
        {
            eyeAnimator.LookAtPosition = lookAtPosition + new Vector3(Random.Range(minMaxLookDistanceChange.x, minMaxLookDistanceChange.y), Random.Range(minMaxLookDistanceChange.x, minMaxLookDistanceChange.y), Random.Range(minMaxLookDistanceChange.x, minMaxLookDistanceChange.y));
        }

        private async Task DoBlink(IEyeController eyeAnimator)
        {
            // Generate frame sequence based on blink type
            List<int> frames = GenerateBlinkFrames();

            // Calculate frame time for smooth animation
            float frameTime = blinkAnimationSpeed / frames.Count;

            // Animate through frames (closing eyes)
            foreach (int frame in frames)
            {
                eyeAnimator.EyeClosedAmount = new Vector2(frame, frame);
                eyeAnimator.ForceUpdate();
                await Task.Delay(Mathf.RoundToInt(frameTime * 1000)); // Convert to milliseconds
            }

            // Hold eyes closed
            await Task.Delay(Mathf.RoundToInt(closedEyeHoldTime * 1000));

            // Animate through frames in reverse (opening eyes)
            frames.Reverse();
            foreach (int frame in frames)
            {
                eyeAnimator.EyeClosedAmount = new Vector2(frame, frame);
                eyeAnimator.ForceUpdate();
                await Task.Delay(Mathf.RoundToInt(frameTime * 1000)); // Convert to milliseconds
            }
        }

        private List<int> GenerateBlinkFrames()
        {
            List<int> frames = new List<int>();

            switch (blinkType)
            {
                case BlinkType.Smooth:
                    // Include all indices from openIndex to blinkIndex
                    for (int i = openIndex; i <= blinkIndex; i++)
                    {
                        frames.Add(i);
                    }
                    break;

                case BlinkType.Cartoony:
                    // Include first two and last two frames only
                    frames.Add(openIndex);
                    frames.Add(openIndex + 1);
                    frames.Add(blinkIndex - 1);
                    frames.Add(blinkIndex);
                    break;
                case BlinkType.NoTransition:
                    // Include only the blinkIndex
                    frames.Add(openIndex);
                    frames.Add(blinkIndex);
                    break;
            }

            return frames;
        }
    }
}
