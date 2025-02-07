using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Gasimo.FaceToons.Mouth.Timeline
{
    [Serializable]
    public abstract class MouthPlayableClipBase : PlayableAsset, ITimelineClipAsset
    {
        public abstract MouthPlayableBehaviourBase template { get; }

#if UNITY_EDITOR
        public virtual Texture2D TrackIcon => (Texture2D)EditorGUIUtility.GetIconForObject(this);
#else
        public virtual Texture2D TrackIcon => null;
#endif

        public virtual ClipCaps clipCaps
        {
            get { return ClipCaps.Blending; }
        }

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var playable = ScriptPlayable<MouthPlayableBehaviourBase>.Create(graph, template);
            return playable;
        }


        public virtual string TrackName
        {
            get { return template.ClipName; }
        }

        public virtual Color TrackColor
        {
            get
            {
                return template.GetColor();
            }
        }
    }


    [Serializable]
    public class MouthPlayableBehaviourBase : PlayableBehaviour
    {
        public virtual FT_FrameMouthCollection Frames => null;
        public virtual int MouthIndex => -1;
        private MouthAnimatorBase binding;
        
        public virtual Color GetColor()
        {
            // Base color from mouthIndexOverride
            return Color.HSVToRGB((int)MouthIndex / 10f, 0.5f, 0.6f);
        }

        public override void OnBehaviourPlay(Playable playable, FrameData info)
        {
            base.OnBehaviourPlay(playable, info);
        }

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            base.ProcessFrame(playable, info, playerData);

            if (binding != null) {
                return;
            }

            var bind = playerData as MouthAnimatorBase;
            if (bind == null)
            {
                return;
            }

            binding = bind;
        }

        public virtual string ClipName => "Mouth Track";
    }

}





