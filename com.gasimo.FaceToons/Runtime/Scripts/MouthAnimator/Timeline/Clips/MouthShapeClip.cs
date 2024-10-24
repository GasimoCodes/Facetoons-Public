using System;
using System.Collections.Generic;
using System.ComponentModel;
using Gasimo.FaceToons.Mouth.Rhubarb;

namespace Gasimo.FaceToons.Mouth.Timeline
{
    [DisplayName("Mouth Clip/Shape Clip")]
    public class MouthShapeClip : MouthPlayableClipBase
    {
        public override double duration
        {
            get { return 0.5f; }
        }

        public MouthShapePlayableBehaviour templateOverride = new MouthShapePlayableBehaviour();
        public override MouthPlayableBehaviourBase template => templateOverride;

    }


    [Serializable]
    public class MouthShapePlayableBehaviour : MouthPlayableBehaviourBase
    {
        public RhubarbMouthShapes MouthShape;
        public override int MouthIndex => (int)MouthShape;

        public override string ClipName => MouthShape.ToString();

    }

}
