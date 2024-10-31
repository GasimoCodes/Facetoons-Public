using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gasimo.FaceToons.Eyes
{
    /// <summary>
    /// Full implementation of the EyeAnimatorBase for use with the FaceToon Shader and Unity Materials.
    /// For custom implementations, use the <see cref="EyeAnimatorBase"/> class."/>
    /// </summary>
    [ExecuteInEditMode]
    [HelpURL(FT_Const.DocsURL + "manual/Eyes/eyeanimator.html")]
    public class EyeAnimator : EyeAnimatorBase
    {

        [Header("Setup")]
        [Tooltip("The object which will be used as eye origin to calculate the lookAt direction.")]
        public Transform EyeObjectReference;

        [SerializeField]
        [Tooltip("The renderer of the eye object.")]
        private Renderer Renderer;

        [SerializeField]
        [Tooltip("The material index of the eye material using FaceToons Eye Shader.")]
        private int materialIndex = 0;


        [Header("Runtime")]
        [SerializeField]
        private Vector3 lookAtPosition;
        [SerializeField]
        private FT_EyeSet eyeSet;
        [SerializeField]
        private Vector2Int eyeClosedAmount = Vector2Int.zero;


        // Accessors
        public override FT_EyeSet EyeSet
        {
            get
            {
                return eyeSet;
            }
            set
            {
                if (value == null || value == eyeSet)
                {
                    return;
                }

                eyeSet = eyeSet.MergeWith(value);

                eyeMaterial.SetTexture("_IrisTex", eyeSet.Iris.GetTextures()[0]);
                eyeMaterial.SetTexture("_MainTexture_L", eyeSet.EmblemL.GetTextures()[0]);
                eyeMaterial.SetTexture("_MainTexture_R", eyeSet.EmblemR.GetTextures()[0]);

                eyeMaterial.SetTexture("_EyeCover", eyeSet.EyeCover.TextureArray);
            }
        }


        public override Vector2 EyeClosedAmount
        {
            get
            {
                return eyeClosedAmount;
            }
            set
            {
                if (eyeClosedAmount == value)
                {
                    return;
                }

                eyeClosedAmount.x = (int)value.x;
                eyeClosedAmount.y = (int)value.y;

                Update();
                eyeMaterial.SetFloat("_EyeCoverIndexL", eyeClosedAmount.x);
                eyeMaterial.SetFloat("_EyeCoverIndexR", eyeClosedAmount.y);
            }
        }


        public override Vector3 LookAtPosition
        {
            get => lookAtPosition; set
            {
                if (lookAtPosition == value)
                {
                    return;
                }

                lookAtPosition = value;
                LookAtDir2D = ConvertLookAtToUV(EyeObjectReference, lookAtPosition);
                eyeMaterial.SetVector("_LookDir", LookAtDir2D);
            }
        }


        private Vector2 LookAtDir2D;

        /// <summary>
        /// Constant to clamp the eye rotation for the shader.
        /// </summary>
        const float maxEyeRotation = 0.4f;


        [ReadOnly]
        [SerializeField]
        private Material eyeMaterial;


        private void OnValidate()
        {
            UpdateMaterial();
            ForceUpdate();
        }

        /// <summary>
        /// Pulls the material from the renderer
        /// </summary>
        private void UpdateMaterial()
        {
            if (Renderer != null && Renderer.sharedMaterials.Length > materialIndex)
            {
                eyeMaterial = Renderer.sharedMaterials[materialIndex];
            }
            else
            {
                eyeMaterial = null;
            }
        }

        public void Awake()
        {
            if (!Application.isPlaying)
            {
                UpdateMaterial();
                return;
            }

            if (Renderer != null && Renderer.materials.Length > materialIndex)
            {
                eyeMaterial = Renderer.materials[materialIndex];
            }
        }

        public void Update()
        {
            Vector3 lookAtVectorFinal = Vector3.zero;

            // Apply the look at target
            lookAtVectorFinal = lookAtPosition;

            // Calculate UV offsets for both eyes
            LookAtDir2D = ConvertLookAtToUV(EyeObjectReference, lookAtPosition, maxEyeRotation);
            eyeMaterial.SetVector("_LookDir", LookAtDir2D);
        }

        public override void ForceUpdate()
        {
            Update();
        }

        private void OnDrawGizmosSelected()
        {
            Update();
            Gizmos.color = Color.red;
            Gizmos.DrawLine(EyeObjectReference.position, lookAtPosition);
            UpdateMaterial();
        }
        private void OnDrawGizmos()
        {
            Update();
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(lookAtPosition, 0.05f);
        }

    }
}