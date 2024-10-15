using Gasimo.FaceToon.Eyes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;


namespace Gasimo.FaceToon.Timeline
{
    public class EyePlayableAssetOverrideDouble : EyePlayableAssetBase
    {
        [System.Serializable]
        public class EyePlayableAssetOverrideBehaviour : EyePlayableBehaviourBase
        {
            [Header("Override Both Eyes")]
            [Range(0, 8)]
            public int eyeClosedAmount_override = 0;

            public Vector3 lookAtPosition_override;

            public CA_EyeIrisFrame irisFrame_override;
            public FrameCollectionEye CoverFrameCollection_override;
            public CA_EyeEmblemFrame emblemFrame_override;


            // Override the properties
            public override Vector3 lookAtPosition => lookAtPosition_override;
            public override Vector2 eyeClosedAmount => new Vector2(eyeClosedAmount_override, eyeClosedAmount_override);
            public override CA_EyeSet eyeSet => new CA_EyeSet { EmblemL = emblemFrame_override, EmblemR = emblemFrame_override, Iris = irisFrame_override, EyeCoverL = CoverFrameCollection_override, EyeCoverR = CoverFrameCollection_override };
        }

        public EyePlayableAssetOverrideBehaviour overrideTemplate = new EyePlayableAssetOverrideBehaviour();

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var playable = ScriptPlayable<EyePlayableAssetOverrideBehaviour>.Create(graph, overrideTemplate);
            return playable;
        }
    }

}
