using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gasimo.FaceToon.Eyes.States
{
    /// <summary>
    /// Drives the eye animator state machine.
    /// </summary>
    [Serializable]
    public abstract class EyeAnimatorStateBase : ScriptableObject
    {

        public virtual void OnStateEnter(IEyeController eyeAnimator)
        {
        }

        public virtual void OnStateUpdate(IEyeController eyeAnimator, Vector3 lookAtPosition)
        {
        }

        public virtual void OnStateExit(IEyeController eyeAnimator)
        {
        }



    }
}