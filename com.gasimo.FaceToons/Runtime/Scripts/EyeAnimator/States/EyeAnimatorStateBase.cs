using System;
using UnityEngine;

namespace Gasimo.FaceToons.Eyes.States
{
    /// <summary>
    /// Drives the eye animator state machine. Implement this to create new Eye Animator States to be used by either the timeline or 
    /// other eye state machine players.
    /// </summary>
    [Serializable]
    public abstract class EyeAnimatorStateBase : ScriptableObject
    {
        /// <summary>
        /// When the state is entered.
        /// </summary>
        /// <param name="eyeAnimator"></param>
        public virtual void OnStateEnter(IEyeController eyeAnimator)
        {
        }

        /// <summary>
        /// When the state is updated.
        /// </summary>
        /// <param name="eyeAnimator"></param>
        /// <param name="lookAtPosition">Desired LookAt position</param>
        public virtual void OnStateUpdate(IEyeController eyeAnimator, Vector3 lookAtPosition)
        {
        }

        /// <summary>
        /// When the state is exited.
        /// </summary>
        /// <param name="eyeAnimator"></param>
        public virtual void OnStateExit(IEyeController eyeAnimator)
        {
        }
    }
}