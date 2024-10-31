using System;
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

        /// <summary>
        /// How often the eyes will blink.
        /// </summary>
        public Vector2 minMaxBlinkTime = new Vector2(5, 12);

        /// <summary>
        /// How often the eyes will look around.
        /// </summary>
        [SerializeField]
        public Vector2 minMaxLookTime = new Vector2(5, 12);

        public Vector2 minMaxLookDistanceChange = new Vector2(-1, 1);

        [SerializeField]
        private FT_EyeSet eyeSet;

        public int openIndex = 1;
        public int blinkIndex = 4;

        private float blinkTime;
        private float lookTime;

        /// <summary>
        /// Set eye set
        /// </summary>
        /// <param name="eyeAnimator"></param>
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
                blinkTime = UnityEngine.Random.Range(minMaxBlinkTime.x, minMaxBlinkTime.y);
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

        /// <summary>
        /// Moves the iris to simulate looking at something
        /// </summary>
        /// <param name="eyeAnimator">THe object to send the anim to</param>
        /// <param name="lookAtPosition">The FOCUS position the eyes are approximately looking at. If (0,0,0) the position is assumed to be few meters in front of eyes</param>
        /// <returns></returns>
        private void DoMoveIris(IEyeController eyeAnimator, Vector3 lookAtPosition)
        {
            eyeAnimator.LookAtPosition = lookAtPosition + new Vector3(Random.Range(minMaxLookDistanceChange.x, minMaxLookDistanceChange.y), Random.Range(minMaxLookDistanceChange.x, minMaxLookDistanceChange.y), Random.Range(minMaxLookDistanceChange.x, minMaxLookDistanceChange.y));
        }

        /// <summary>
        /// Makes a blink animation
        /// </summary>
        /// <param name="eyeAnimator"></param>
        /// <returns></returns>
        private async Task DoBlink(IEyeController eyeAnimator)
        {

            if (eyeAnimator.EyeClosedAmount.x > 2)
            {
                eyeAnimator.EyeClosedAmount = new Vector2(openIndex + 1, openIndex + 1);
                await Task.Delay(10);
            }

            eyeAnimator.EyeClosedAmount = new Vector2(blinkIndex, blinkIndex);
            eyeAnimator.ForceUpdate();

            await Task.Delay(Random.Range(50, 200));

            eyeAnimator.EyeClosedAmount = new Vector2(openIndex + 1, openIndex);
            await Task.Delay(10);

            eyeAnimator.EyeClosedAmount = new Vector2(openIndex, openIndex);
            eyeAnimator.ForceUpdate();
        }
    }
}