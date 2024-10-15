using System;
using UnityEngine;

namespace Gasimo.FaceToon.Mouth
{
    public interface IMouthRenderer
    {
        public void SetFlipped(bool flipped = false);
        public void SetTexture(Texture2DArray frame, bool left = false);
    }
}
