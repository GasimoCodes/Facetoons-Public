using FriendlyMonster.RhubarbTimeline;
using UnityEngine;

namespace Gasimo.FaceToon.MouthAnimator
{
    public interface IRhubarbMouthSet
    {
        public CA_MouthMAFrame GetSprite(MouthShape mouthShape);
    }
}
