using System;
using UnityEngine;

namespace Gasimo.FaceToon.MouthAnimator
{
    public interface IMouthRenderer
    {
        public void SetFlipped(bool flipped = false);
        public void SetTexture(CA_MouthMAFrame frame, bool left = false);
    }
}
