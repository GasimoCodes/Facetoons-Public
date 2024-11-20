using Gasimo.FaceToons.Eyes.States;
using UnityEngine;

namespace Gasimo.FaceToons.Eyes
{
    [RequireComponent(typeof(EyeAnimator))]
    [HelpURL(FT_Const.DocsURL + "manual/Eyes/eyestatemachine.html")]
    [AddComponentMenu(FT_Const.ScriptCategoryPath + "Eye State Machine Driver")]
    public class EyeStateMachineDriver : MonoBehaviour
    {

        IEyeController eyeController;

        public EyeAnimatorStateBase EyeAnimator
        {
            get
            {
                return state;
            }
            set
            {
                
                state.OnStateExit(eyeController);

                state = value;

                if (state != null)
                {
                    state.OnStateEnter(eyeController);
                }

            }

        }

        private void Awake()
        {
            if (eyeController == null)
            {
                eyeController = GetComponent<IEyeController>();
            }
        }

        [SerializeField]
        private EyeAnimatorStateBase state;

        public void Update()
        {
            if (state != null)
            {
                state.OnStateUpdate(eyeController, eyeController.LookAtPosition);
            }
        }

    }
}
