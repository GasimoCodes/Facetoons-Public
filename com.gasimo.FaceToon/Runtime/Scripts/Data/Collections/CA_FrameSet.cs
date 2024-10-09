using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gasimo.FaceToon
{
    [System.Serializable]
    // [CreateAssetMenu(fileName = "MouthFrameCollection", menuName = "Gasimo/Character Animator/Frame Collection")]
    public class CA_FrameSet<T> where T : CA_Frame
    {
        // Annotate message about the field having first 8 frames reserved
        [SerializeField]
        public List<T> frames = new();
    }
}