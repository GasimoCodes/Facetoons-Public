using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gasimo.FaceToons.Eyes
{
    /// <summary>
    /// Full implementation of the EyeAnimatorBase for use with the FaceToon Shader and Unity Materials.
    /// For custom implementations, use the <see cref="EyeAnimatorBase"/> class."/>
    /// </summary>
    [HelpURL(FT_Const.DocsURL + "manual/Eyes/eyeanimator.html")]
    [AddComponentMenu(FT_Const.ScriptCategoryPath + "Eye Animator")]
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
        private Vector2 eyeClosedAmount = Vector2Int.zero;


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

                eyeMaterial.SetTexture(EyeShaderConst.IrisTexture, eyeSet.Iris.GetTextures()[0]);
                eyeMaterial.SetTexture(EyeShaderConst.EmblemTextureLeft, eyeSet.EmblemL.GetTextures()[0]);
                eyeMaterial.SetTexture(EyeShaderConst.EmblemTextureRight, eyeSet.EmblemR.GetTextures()[0]);

                eyeMaterial.SetTexture(EyeShaderConst.CoverTextureArray, eyeSet.EyeCover.TextureArray);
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

                eyeClosedAmount.x = value.x;
                eyeClosedAmount.y = value.y;


                Vector3 lookAtVectorFinal = Vector3.zero;
                // Apply the look at target
                lookAtVectorFinal = lookAtPosition;
                // Calculate UV offsets for both eyes
                LookAtDir2D = ConvertLookAtToUV(EyeObjectReference, lookAtPosition, maxEyeRotation);
                eyeMaterial.SetVector(EyeShaderConst.EyeDirectionVector, LookAtDir2D);


                // Convert 0-1 range to the nearest Texture Array index

                Vector2Int indexes = new Vector2Int(
                    Mathf.RoundToInt(eyeSet.EyeCover.TextureArray.depth * eyeClosedAmount.x),
                    Mathf.RoundToInt(eyeSet.EyeCover.TextureArray.depth * eyeClosedAmount.y)
                );

                eyeMaterial.SetFloat(EyeShaderConst.EyeClosedIndexLeft, indexes.x);
                eyeMaterial.SetFloat(EyeShaderConst.EyeClosedIndexRight, indexes.y);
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
                eyeMaterial.SetVector(EyeShaderConst.EyeDirectionVector, LookAtDir2D);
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


        [Header("Editor")]
        /// <summary>
        /// Label for the asset. Used to identify the frames belonging to this character for editor pickers.
        /// </summary>
        [Tooltip("Label for the asset. Used to identify the frames belonging to this character for editor pickers.")]
        public string AssetLabel;

        public override string AssetLabelFilter => AssetLabel;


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

            // Apply the initial eye set
            eyeMaterial.SetTexture(EyeShaderConst.IrisTexture, eyeSet.Iris.GetTextures()[0]);
            eyeMaterial.SetTexture(EyeShaderConst.EmblemTextureLeft, eyeSet.EmblemL.GetTextures()[0]);
            eyeMaterial.SetTexture(EyeShaderConst.EmblemTextureRight, eyeSet.EmblemR.GetTextures()[0]);
            eyeMaterial.SetTexture(EyeShaderConst.CoverTextureArray, eyeSet.EyeCover.TextureArray);

        }


        public override void ForceUpdate()
        {
            Vector3 lookAtVectorFinal = Vector3.zero;

            // Apply the look at target
            lookAtVectorFinal = lookAtPosition;

            // Calculate UV offsets for both eyes
            LookAtDir2D = ConvertLookAtToUV(EyeObjectReference, lookAtPosition, maxEyeRotation);
            eyeMaterial.SetVector(EyeShaderConst.EyeDirectionVector, LookAtDir2D);

            
            // Apply the eye closed amount
            eyeMaterial.SetFloat(EyeShaderConst.EyeClosedIndexLeft, eyeClosedAmount.x);
            eyeMaterial.SetFloat(EyeShaderConst.EyeClosedIndexRight, eyeClosedAmount.y);

            // Apply Tex
            eyeMaterial.SetTexture(EyeShaderConst.IrisTexture, eyeSet.Iris.GetTextures()[0]);
            eyeMaterial.SetTexture(EyeShaderConst.EmblemTextureLeft, eyeSet.EmblemL.GetTextures()[0]);
            eyeMaterial.SetTexture(EyeShaderConst.EmblemTextureRight, eyeSet.EmblemR.GetTextures()[0]);
            eyeMaterial.SetTexture(EyeShaderConst.CoverTextureArray, eyeSet.EyeCover.TextureArray);
            
        }

        private void OnDrawGizmosSelected()
        {
            UpdateMaterial();

            Gizmos.color = Color.red;
            Gizmos.DrawLine(EyeObjectReference.position, lookAtPosition);
        }
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(lookAtPosition, 0.05f);
        }

    }
}