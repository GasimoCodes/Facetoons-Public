using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gasimo.FaceToon.Eyes
{
    [ExecuteInEditMode]
    public class EyeAnimator : MonoBehaviour, IEyeController
    {

        [Header("Setup")]
        public Transform EyeObjectReference;

        [SerializeField]
        private int materialIndex = 0;
        [SerializeField]
        private Renderer Renderer;


        [Header("Runtime")]


        [SerializeField]
        private Transform lookAt;
        [SerializeField]
        private Vector3 lookAtPosition;
        [SerializeField]
        private CA_EyeSet eyeSet;
        [SerializeField]
        private Vector2Int eyeClosedAmount = Vector2Int.zero;


        // Accessors
        CA_EyeSet IEyeController.EyeSet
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

                // Set only not null values
                if (value.Iris != null)
                {
                    eyeSet.Iris = value.Iris;
                }

                if (value.EmblemL != null)
                {
                    eyeSet.EmblemL = value.EmblemL;
                }

                if (value.EmblemR != null)
                {
                    eyeSet.EmblemR = value.EmblemR;
                }

                if (value.EyeCoverL != null)
                {
                    eyeSet.EyeCoverL = value.EyeCoverL;
                }

                if (value.EyeCoverR != null)
                {
                    eyeSet.EyeCoverR = value.EyeCoverR;
                }

                eyeMaterial.SetTexture("_IrisTex", eyeSet.Iris.GetTexture());
                eyeMaterial.SetTexture("_MainTexture_L", eyeSet.EmblemL.GetTexture());
                eyeMaterial.SetTexture("_MainTexture_R", eyeSet.EmblemR.GetTexture());

                eyeMaterial.SetTexture("_EyeCover_L", eyeSet.EyeCoverL[eyeClosedAmount.x].GetTexture());
                eyeMaterial.SetTexture("_EyeCover_R", eyeSet.EyeCoverR[eyeClosedAmount.y].GetTexture());
            }
        }
        Vector2 IEyeController.EyeClosedAmount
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
                eyeMaterial.SetTexture("_EyeCover_L", eyeSet.EyeCoverL[eyeClosedAmount.x].GetTexture());
                eyeMaterial.SetTexture("_EyeCover_R", eyeSet.EyeCoverR[eyeClosedAmount.y].GetTexture());
            }
        }
        Vector3 IEyeController.LookAtPosition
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
        const float maxEyeRotation = 0.4f;

        [EditorReadOnly]
        private Material eyeMaterial;


        private void OnValidate()
        {
            UpdateMaterial();
        }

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

        private Vector2 ConvertLookAtToUV(Transform eye, Vector3 targetPosition)
        {
            // Calculate the direction vector from the eye to the target
            Vector3 direction = (targetPosition - eye.position).normalized;

            // Take this objects rotation into account
            direction = Quaternion.Inverse(eye.rotation) * direction;

            float xOffset = direction.x * maxEyeRotation;
            float yOffset = -direction.y * maxEyeRotation;

            return new Vector2(xOffset, yOffset);
        }

        public void SetLookAtTarget(Transform transform)
        {
            lookAt = transform;
        }


        public void Update()
        {
            Vector3 lookAtVectorFinal = Vector3.zero;

            // Apply the look at target
            if (lookAt != null)
            {
                lookAtVectorFinal = lookAt.position;
            }
            else
            {
                lookAtVectorFinal = lookAtPosition;
            }


            // Debug.Log("LookAtVectorFinal: " + lookAtVectorFinal);

            // Calculate UV offsets for both eyes
            LookAtDir2D = ConvertLookAtToUV(EyeObjectReference, lookAtPosition);
            eyeMaterial.SetVector("_LookDir", LookAtDir2D);
        }

        private void OnDrawGizmosSelected()
        {

            // Draw ray from eyes to look at target
            if (lookAt != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(EyeObjectReference.position, lookAt.position);
            }
            else
            {
                Update();
                Gizmos.color = Color.red;
                Gizmos.DrawLine(EyeObjectReference.position, lookAtPosition);
            }

        }


        private void OnDrawGizmos()
        {

            // Draw ray from eyes to look at target
            if (lookAt != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(lookAt.position, 0.05f);
            }
            else
            {
                Update();
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(lookAtPosition, 0.05f);
            }

        }

        public void ForceUpdate()
        {
            UpdateMaterial();
            Update();
        }


    }
}