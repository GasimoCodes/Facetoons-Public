using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UIElements;

namespace Gasimo.FaceToons.Mouth.Timeline
{
    [DisplayName("Mouth Clip/Shape Extended Clip")]
    public class MouthShapeExtClip : MouthPlayableClipBase
    {

        public MouthShapExtendedePlayableBehaviour templateOverride = new MouthShapExtendedePlayableBehaviour();
        public override MouthPlayableBehaviourBase template => templateOverride;

    }


    [Serializable]
    public class MouthShapExtendedePlayableBehaviour : MouthPlayableBehaviourBase
    {
        public int MouthIndexOverride;
        public FT_FrameMouthCollection FramesOverride;

        public override int MouthIndex => MouthIndexOverride;
        public override FT_FrameMouthCollection Frames => FramesOverride;

        public override string ClipName
        {
            get {
                string name = MouthIndexOverride + (FramesOverride == null ? "" : $" ({Frames.name})");
                return name; 
            
            }

        }
    }

}
