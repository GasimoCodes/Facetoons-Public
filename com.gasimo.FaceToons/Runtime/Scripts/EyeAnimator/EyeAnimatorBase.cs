using UnityEngine;

namespace Gasimo.FaceToons.Eyes
{
    /// <summary>
    /// Base class for Eye Animators. Implement this class to create a custom eye animator.
    /// </summary>
    public abstract class EyeAnimatorBase : MonoBehaviour, IEyeController
    {
        public abstract Vector2 EyeClosedAmount { get; set; }
        public abstract Vector3 LookAtPosition { get; set; }
        public abstract FT_EyeSet EyeSet { get; set; }
        public Vector3 EyesWorldPosition => this.transform.position;
        public Quaternion EyesWorldRotation => this.transform.rotation;

        public abstract string AssetLabelFilter { get; }

        public abstract void ForceUpdate();

        /// <summary>
        /// Utility method to convert a world space lookAt position to a UV offset for the eye shader.
        /// </summary>
        /// <param name="eye">Eye reference position</param>
        /// <param name="targetPosition">LookAt position</param>
        /// <param name="maxEyeRotation">Max rotation of the eye in UV space. Scales the rotation (calculatedOffset * maxEyeRotation)</param>
        /// <returns>Vector2 UV coordinate offset for the iris</returns>
        protected Vector2 ConvertLookAtToUV(Transform eye, Vector3 targetPosition, float maxEyeRotation = 0.4f)
        {
            // Calculate the direction vector from the eye to the target
            Vector3 direction = (targetPosition - eye.position).normalized;

            // Take this objects rotation into account
            direction = Quaternion.Inverse(eye.rotation) * direction;

            float xOffset = direction.x * maxEyeRotation;
            float yOffset = -direction.y * maxEyeRotation;

            return new Vector2(xOffset, yOffset);
        }
    }
}
