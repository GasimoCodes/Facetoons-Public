using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UIElements;


namespace Gasimo.FaceToons.Eyes.Timeline
{
    [DisplayName("Eye Override/Both Eyes Clip")]
    public class EyePlayableAssetOverrideDouble : EyePlayableAssetBase
    {
        
        public override string TrackName => "Override (Both Eyes)";

        public string assetLabel => overrideTemplate.binding.AssetLabelFilter;

        [System.Serializable]
        public class EyePlayableAssetOverrideBehaviour : EyePlayableBehaviourBase
        {
            [Header("Override Both Eyes")]
            [OverrideFloatAttribute]
            public float eyeClosedAmount_override = (int)IEyeController.NO_OVERRIDE2.x;

            public Vector3 lookAtPosition_override;

            [AssetPickerAttribute]
            public FT_EyeIrisFrame irisFrame_override;
            [AssetPickerAttribute]
            public FT_EyeCoverCollection CoverFrameCollection_override;
            [AssetPickerAttribute]
            public FT_EyeEmblemFrame emblemFrame_override;


            // Override the properties
            public override Vector3 lookAtPosition => lookAtPosition_override;
            public override Vector2 eyeClosedAmount => new Vector2(eyeClosedAmount_override, eyeClosedAmount_override);
            public override FT_EyeSet eyeSet => new FT_EyeSet { EmblemL = emblemFrame_override, EmblemR = emblemFrame_override, Iris = irisFrame_override, EyeCover = CoverFrameCollection_override};
        }

        public EyePlayableAssetOverrideBehaviour overrideTemplate = new EyePlayableAssetOverrideBehaviour();

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var playable = ScriptPlayable<EyePlayableAssetOverrideBehaviour>.Create(graph, overrideTemplate);
            return playable;
        }
    }

}
