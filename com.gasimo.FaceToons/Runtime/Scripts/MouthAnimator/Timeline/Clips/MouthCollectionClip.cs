using System;
using UnityEngine;
using Gasimo.FaceToons.Mouth;
using System.ComponentModel;

namespace Gasimo.FaceToons.Mouth.Timeline
{
    [DisplayName("Mouth Clip/Collection Clip")]
    public class MouthCollectionClip : MouthPlayableClipBase
    {

        public MouthCollectionBehaviour templateOverride = new MouthCollectionBehaviour();
        public override MouthPlayableBehaviourBase template => templateOverride;

    }


    [Serializable]
    public class MouthCollectionBehaviour : MouthPlayableBehaviourBase
    {
        [SerializeField]
        [AssetPicker(false, "Mouth Frames")]
        public FT_FrameMouthCollection frames;
        public override FT_FrameMouthCollection Frames => frames;

        // Dont override index
        public override int MouthIndex => -1;

        public override string ClipName => "Set: " + (Frames != null ? Frames.name : "None");

        public override Color GetColor()
        {
            return Color.HSVToRGB(0.2f, 0.2f, 0.2f);
        }

    }

}
