using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UIElements;

namespace Gasimo.FaceToons.Mouth.Timeline
{
    [DisplayName("LipSync Clip/Mouth LipSync Clip")]
    public class MouthLipSyncClip : MouthPlayableClipBase
    {

        public override ClipCaps clipCaps
        {
            get { return ClipCaps.None; }
        }

        public MouthLipSyncPlayableBehaviour templateOverride = new MouthLipSyncPlayableBehaviour();
        public override MouthPlayableBehaviourBase template => templateOverride;

        public override double duration => (templateOverride.AudioClip == null) ? 0 : templateOverride.AudioClip.length;        

    }


    [Serializable]
    public class MouthLipSyncPlayableBehaviour : MouthPlayableBehaviourBase
    {
        public AudioClip AudioClip;

        public override Color GetColor()
        {
            // Orange
            return new Color(1, 0.5f, 0);
        }

        public override string ClipName => "Unbaked LipSync Track " + ((AudioClip == null) ? "" : AudioClip.name);


    }

}
