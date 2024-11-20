using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using Gasimo.FaceToons.Mouth.Rhubarb;

namespace Gasimo.FaceToons.Mouth.Timeline
{
    public class MouthPlayabeMixerBehaviour : PlayableBehaviour
    {
        int m_DefaultMouthShape = (int)RhubarbMouthShapes.X;
        int m_AssignedMouthShape;

        MouthAnimatorBase m_TrackBinding;

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            m_TrackBinding = playerData as MouthAnimatorBase;

            if (m_TrackBinding == null)
                return;

            int inputCount = playable.GetInputCount();

            float totalWeight = 0f;
            float greatestWeight = 0f;
            int currentInputs = 0;

            for (int i = 0; i < inputCount; i++)
            {
                float inputWeight = playable.GetInputWeight(i);
                ScriptPlayable<MouthPlayableBehaviourBase> inputPlayable = (ScriptPlayable<MouthPlayableBehaviourBase>) playable.GetInput(i);
                MouthPlayableBehaviourBase input = inputPlayable.GetBehaviour();

                totalWeight += inputWeight;

                if (inputWeight > greatestWeight)
                {
                    m_AssignedMouthShape = input.MouthIndex;
                    m_TrackBinding.SetSpriteIndex(m_AssignedMouthShape);
                    greatestWeight = inputWeight;
                }

                if (!Mathf.Approximately(inputWeight, 0f))
                    currentInputs++;
            }

            if (currentInputs != 1 && 1f - totalWeight > greatestWeight)
            {
                m_TrackBinding.SetSpriteIndex(m_DefaultMouthShape);
            }


#if UNITY_EDITOR
            // Ensure the track is updated in edit mode. In play mode this is handled by the MouthAnimator in Update().
            if (m_TrackBinding != null)
                m_TrackBinding.ForceUpdate();
#endif

        }
    }
}
