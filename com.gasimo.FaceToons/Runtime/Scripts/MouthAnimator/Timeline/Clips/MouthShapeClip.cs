using System;
using System.Collections.Generic;
using System.ComponentModel;
using Gasimo.FaceToons.Mouth.Rhubarb;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Gasimo.FaceToons.Mouth.Timeline
{
    [DisplayName("Mouth Clip/Shape Clip")]
    [ExpressionPickerAttribute]
    public class MouthShapeClip : MouthPlayableClipBase, IExpressionContainer
    {
        public override double duration
        {
            get { return 0.5f; }
        }

        public MouthShapePlayableBehaviour templateOverride = new MouthShapePlayableBehaviour();
        
        public override MouthPlayableBehaviourBase template => templateOverride;

        public float ExpressionValue { get => (int)templateOverride.MouthShape; set => templateOverride.MouthShape = (RhubarbMouthShapes)(int)value; }

        public FT_FrameCollectionBase ExpressionMap => null;
    }


    [Serializable]
    public class MouthShapePlayableBehaviour : MouthPlayableBehaviourBase
    {
        public RhubarbMouthShapes MouthShape;
        public override int MouthIndex => (int)MouthShape;
        public override string ClipName => MouthShape.ToString();

    }
}
