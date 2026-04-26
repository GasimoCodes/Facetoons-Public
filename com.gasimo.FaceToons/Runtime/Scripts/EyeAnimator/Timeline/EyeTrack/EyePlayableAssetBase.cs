using Gasimo.FaceToons.Eyes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using static Gasimo.FaceToons.Eyes.Timeline.EyePlayableAssetBase;

namespace Gasimo.FaceToons.Eyes.Timeline
{
    [System.Serializable]
    public abstract class EyePlayableAssetBase : PlayableAsset, ITimelineClipAsset
    {
        public virtual string TrackName => "Eye Clip";

#if UNITY_EDITOR
        public virtual Texture2D TrackIcon => (Texture2D)EditorGUIUtility.GetIconForObject(this);
#else

        public virtual Texture2D TrackIcon => null;
#endif

        public ClipCaps clipCaps => ClipCaps.Blending | ClipCaps.Extrapolation;

        public EyePlayableBehaviourBase template = new EyePlayableBehaviourBase();

        [NonSerialized] public TimelineClip clipPassthrough = null;


        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            template.owningClip = clipPassthrough;
            Debug.Log($"<color=cyan>WROTE PlayableAsset {clipPassthrough.displayName}</color>");

            var playable = ScriptPlayable<EyePlayableBehaviourBase>.Create(graph, template);
            return playable;
        }

    }

    [System.Serializable]
    public class EyePlayableBehaviourBase : PlayableBehaviour
    {

        public virtual Vector2 eyeClosedAmount => IEyeController.NO_OVERRIDE2;
        public virtual Vector3 lookAtPosition { get; }
        public virtual FT_EyeSet eyeSet { get; }
        public IEyeController binding;


        [NonSerialized] public TimelineClip owningClip;

        public virtual AnimationClip GetAnimationClip() { return null; }

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            var bind = playerData as EyeAnimator;
            if (!bind)
                return;
            binding = bind;

            binding.EyeSet = eyeSet;
            binding.EyeClosedAmount = eyeClosedAmount;
            if (lookAtPosition != Vector3.zero)
            {
                binding.LookAtPosition = lookAtPosition;
            }
        }


    }



    public class EyePlayableMixerBehaviour : PlayableBehaviour
    {
        private Vector2 defaultEyeCoverIndex = IEyeController.NO_OVERRIDE2;
        private Vector3 defaultEyePosition = Vector3.zero;
        private FT_EyeSet defaultEyeSet;
        private bool firstFrameHappened = false;

        struct EyeClipSnapshot
        {
            public Vector2 EyeClosedAmount;
            public Vector3 LookAtPosition;
            public FT_EyeSet EyeSet;
        }

        // Sorted by clip.start, parallel arrays
        private (double start, double end)[] sortedClipTimes;
        private EyeClipSnapshot[] sortedSnapshots;


        void BuildSnapshots(Playable playable)
        {

            int inputCount = playable.GetInputCount();

            var entries = new List<(double start, double end, EyePlayableBehaviourBase behaviour)>();

            for (int i = 0; i < inputCount; i++)
            {
                var input = playable.GetInput(i);
                if (!input.IsValid()) continue;

                var sp = (ScriptPlayable<EyePlayableBehaviourBase>)input;
                var behaviour = sp.GetBehaviour();

                Debug.Log($"Processing clip for snapshot at time {behaviour.owningClip.start} - {behaviour.owningClip.end}");
                
                entries.Add((behaviour.owningClip.start, behaviour.owningClip.end, behaviour));
            }

            entries.Sort((a, b) => a.start.CompareTo(b.start));

            sortedClipTimes = new (double, double)[entries.Count];
            sortedSnapshots = new EyeClipSnapshot[entries.Count];

            EyeClipSnapshot accumulated = new EyeClipSnapshot
            {
                EyeClosedAmount = IEyeController.NO_OVERRIDE2,
                LookAtPosition = IEyeController.NO_OVERRIDE3,
                EyeSet = null
            };

            for (int i = 0; i < entries.Count; i++)
            {
                var b = entries[i].behaviour;

                if (b.eyeClosedAmount != IEyeController.NO_OVERRIDE2)
                    accumulated.EyeClosedAmount = b.eyeClosedAmount;
                if (b.lookAtPosition != IEyeController.NO_OVERRIDE3)
                    accumulated.LookAtPosition = b.lookAtPosition;
                if (b.eyeSet != null)
                    accumulated.EyeSet = b.eyeSet;

                sortedClipTimes[i] = (entries[i].start, entries[i].end);
                sortedSnapshots[i] = accumulated;
            }

            Debug.Log($"Built {entries.Count} eye clip snapshots for blending");
        }

        public override void OnGraphStart(Playable playable)
        {

            //BuildSnapshots(playable);
        }

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            BuildSnapshots(playable);

            var trackBinding = playerData as EyeAnimator;
            if (!trackBinding) return;

            IEyeController controller = trackBinding;

            if (!firstFrameHappened)
            {
                defaultEyeCoverIndex = controller.EyeClosedAmount;
                defaultEyePosition = controller.LookAtPosition;
                defaultEyeSet = controller.EyeSet;
                firstFrameHappened = true;
            }

            double directorTime = -1;
            if (playable.GetGraph().GetResolver() is PlayableDirector director)
                directorTime = director.time;

            // Find last clip that fully ended before the playhead — iterate in reverse
            // since sortedClipTimes is chronological, first hit from the end is the answer
            EyeClipSnapshot? fallback = null;
            if (sortedClipTimes != null)
            {
                for (int i = sortedClipTimes.Length - 1; i >= 0; i--)
                {
                    if (sortedClipTimes[i].end <= directorTime)
                    {
                        fallback = sortedSnapshots[i];
                        break;
                    }
                }
            }

            // Active clip pass
            int inputCount = playable.GetInputCount();
            Vector3 blendedLookAt = Vector3.zero;
            Vector2 blendedEyeClosed = Vector2.zero;
            float lookAtWeight = 0f;
            float eyeClosedWeight = 0f;
            FT_EyeSet blendedEyeSet = null;

            for (int i = 0; i < inputCount; i++)
            {
                float inputWeight = playable.GetInputWeight(i);
                if (inputWeight <= 0f) continue;

                var input = ((ScriptPlayable<EyePlayableBehaviourBase>)playable.GetInput(i)).GetBehaviour();

                if (input.lookAtPosition != IEyeController.NO_OVERRIDE3)
                {
                    blendedLookAt += input.lookAtPosition * inputWeight;
                    lookAtWeight += inputWeight;
                }

                if (input.eyeClosedAmount != IEyeController.NO_OVERRIDE2)
                {
                    blendedEyeClosed += input.eyeClosedAmount * inputWeight;
                    eyeClosedWeight += inputWeight;
                }

                Debug.Log("Clip Start: " + input.owningClip.start);

                if (input.eyeSet != null)
                    blendedEyeSet = input.eyeSet;
            }

            // Apply with per-property fallback
            if (lookAtWeight > 0f)
                controller.LookAtPosition = blendedLookAt / lookAtWeight;
            else if (fallback.HasValue && fallback.Value.LookAtPosition != IEyeController.NO_OVERRIDE3)
                controller.LookAtPosition = fallback.Value.LookAtPosition;

            if (eyeClosedWeight > 0f)
                controller.EyeClosedAmount = blendedEyeClosed / eyeClosedWeight;
            else if (fallback.HasValue && fallback.Value.EyeClosedAmount != IEyeController.NO_OVERRIDE2)
                controller.EyeClosedAmount = fallback.Value.EyeClosedAmount;

            if (blendedEyeSet != null)
                controller.EyeSet = blendedEyeSet;
            else if (fallback.HasValue && fallback.Value.EyeSet != null)
                controller.EyeSet = fallback.Value.EyeSet;
        }

        public override void OnPlayableDestroy(Playable playable)
        {
            firstFrameHappened = false;

            if (playable.GetGraph().GetResolver() is PlayableDirector dir)
            {
                var trackBinding = dir.GetComponent<EyeAnimator>();
                if (!trackBinding) return;
                IEyeController controller = trackBinding;
                controller.EyeClosedAmount = defaultEyeCoverIndex;
                controller.LookAtPosition = defaultEyePosition;
                controller.EyeSet = defaultEyeSet;
            }
        }
    }
}