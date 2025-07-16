using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Gasimo.FaceToons.Eyes
{
    /// <summary>
    /// Interface for Eye Animators. Contains all the necessary properties used by FaceToons to animate the eyes.
    /// </summary>
    public interface IEyeController
    {
        /// <summary>
        /// How much should the left/right eye be closed. 0 is the index of the open eye (first frame). 1 is mapped to the index of the most closed eye frame.
        /// </summary>
        /// <remarks>
        /// When implementing this property, ignore negatives values and larger than 1 values. Those are used to denote that the eye should not be modified.
        /// </remarks>
        public abstract Vector2 EyeClosedAmount { get; set; }

        /// <summary>
        /// LookAt position for the eyes in world space.
        /// </summary>
        /// <remarks>
        /// Ignores (0,0,0) values. Those are used to denote that the LookAt position should not be modified.
        /// </remarks>
        public abstract Vector3 LookAtPosition { get; set; }

        /// <summary>
        /// The Eye Set to be used for the Eye. Modify this property to change the eye set.
        /// </summary>
        /// <remarks>
        /// When implementing this property, ignore any null fields manually. EyeSet may be null or contain null fields. Those
        /// denote values which should not be changed. It is recommended to use the  <see cref="FT_EyeSet.MergeWith(FT_EyeSet)"/> method to merge the new eye set with the current one."/>
        /// </remarks>
        public abstract FT_EyeSet EyeSet { get; set; }

        /// <summary>
        /// World position of the eyes. Used mostly in editor to convert local space vectors to world space for easier editing.
        /// </summary>
        public abstract Vector3 EyesWorldPosition { get; }

        /// <summary>
        /// World rotation of the eyes. Used mostly in editor to convert local space vectors to world space for easier editing.
        /// </summary>
        public abstract Quaternion EyesWorldRotation { get; }

        /// <summary>
        /// Forces the eye to update immediately. 
        /// </summary>
        /// <remarks>
        /// Hook this code to your Material Update code to force the eye to update immediately.
        /// </remarks>
        public abstract void ForceUpdate();

        public static Vector2 NO_OVERRIDE2 = new Vector2(-1, -1);
        public static Vector3 NO_OVERRIDE3 = new Vector3(-1, -1, -1);


        /// <summary>
        /// Label for the asset. Used to identify the frames belonging to this character for editor pickers.
        /// </summary>
        public string AssetLabelFilter { get; }

    }
}
