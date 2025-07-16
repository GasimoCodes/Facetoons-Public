using System.Collections.Generic;
using UnityEngine;

namespace Gasimo.FaceToons.Mouth
{
    /// <summary>
    /// Base class for mouth animators. Contains methods to set the sprite index and the mouth collection.
    /// </summary>
    public abstract class MouthAnimatorBase : MonoBehaviour
    {
        /// <summary>
        /// The current index of the frame to be displayed
        /// </summary>
        protected int currentIndex = 0;

        /// <summary>
        /// Sets the frame index to be displayed for this mouth animator
        /// </summary>
        /// <param name="index"></param>
        public abstract void SetSpriteIndex(int index);

        /// <summary>
        /// Sets the mouth collection for this mouth animator
        /// </summary>
        /// <param name="collection"></param>
        public abstract void SetMouthCollection(FT_FrameCollectionBase collection);


        /// <summary>
        /// This method returns a list of frames in the current mouth collection. This method is used in editor tools for the selection picker.
        /// We can't do this automatically because the collection may be generic and we can't cast it to a specific type.
        /// </summary>
        /// <returns>List of frames used by the mouth</returns>
        public abstract FT_FrameCollectionBase GetMouthCollection();

        /// <summary>
        /// Forces an update of the mouth animator. Useful mostly to force dynamic updates in editor. 
        /// This is not necessary for most cases as the mouth animator should update automatically.
        /// </summary>
        public abstract void ForceUpdate();


        /// <summary>
        /// Label for the asset. Used to identify the frames belonging to this character for editor pickers.
        /// </summary>
        [Tooltip("Label for the asset. Used to identify the frames belonging to this character for editor pickers.")]
        public abstract string AssetLabelFilter { get; }


    }

    /// <summary>
    /// Generic version of the <see cref="MouthAnimatorBase"/> class to be used with a specific <see cref="FT_FrameBase"/> type.
    /// </summary>
    /// <typeparam name="T">Frame type to be used by this MouthAnimator. Must be able to cast to <see cref="FT_FrameBase"/></typeparam>
    public abstract class MouthAnimatorBase<T> : MouthAnimatorBase where T : FT_FrameBase
    {
        /// <summary>
        /// Sets mouth collection for this mouth animator.
        /// </summary>
        /// <param name="collection"></param>
        public abstract void SetMouthCollection(FT_FrameCollectionBase<T> collection);

        /// <summary>
        /// Sets mouth collection for this mouth animator. Non-generic wrapper for <see cref="SetMouthCollection(FT_FrameCollectionBase{T})"/>
        /// </summary>
        /// <param name="collection"></param>
        public override void SetMouthCollection(FT_FrameCollectionBase collection)
        {
            SetMouthCollection(collection as FT_FrameCollectionBase<T>);
        }

    }
}
