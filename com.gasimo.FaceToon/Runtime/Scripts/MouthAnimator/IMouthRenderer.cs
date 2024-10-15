using System;
using UnityEngine;

namespace Gasimo.FaceToon.Mouth
{
    public interface IMouthRenderer
    {
        public void SetFlipped(bool flipped = false);
        public void SetCollection(Texture2DArray frame);
        public void SetIndex(int Index);
    }
}
