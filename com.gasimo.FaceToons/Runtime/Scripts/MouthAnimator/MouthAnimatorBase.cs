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
        /// Forces an update of the mouth animator. Useful mostly to force dynamic updates in editor. 
        /// This is not necessary for most cases as the mouth animator should update automatically.
        /// </summary>
        public abstract void ForceUpdate();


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
