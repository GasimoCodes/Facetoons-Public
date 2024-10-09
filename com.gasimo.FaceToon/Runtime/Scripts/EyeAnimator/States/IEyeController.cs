using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Gasimo.FaceToon.Eyes
{
    /// <summary>
    /// States can modify this class to drive the eye animator state machine.
    /// </summary>
    public interface IEyeController
    {
        public abstract Vector2 EyeClosedAmount { get; set; }
        public abstract Vector3 LookAtPosition { get; set; }
        public abstract CA_EyeSet EyeSet { get; set; }
        public abstract void ForceUpdate();

    }
}
