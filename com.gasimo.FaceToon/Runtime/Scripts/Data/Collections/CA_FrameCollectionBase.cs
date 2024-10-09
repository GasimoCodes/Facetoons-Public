using Gasimo.FaceToon;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Gasimo.FaceToon
{

    public abstract class CA_FrameCollectionBase<T> : ScriptableObject where T : CA_Frame
    {
        [SerializeField]
        public CA_FrameSet<T> frames = new();


#if UNITY_EDITOR
        /// <summary>
        /// Creates new frame ScriptableObject and adds it to the collection
        /// </summary>
        [ContextMenu("Create Add Frame")]
        public virtual void CreateAddFrame()
        {
            T newFrame = CreateInstance<T>();
            newFrame.name = "Frame " + frames.frames.Count;
            frames.frames.Add(newFrame);
            UnityEditor.AssetDatabase.AddObjectToAsset(newFrame, this);
            UnityEditor.AssetDatabase.SaveAssets();
        }


        /// <summary>
        /// Removes all assets under this asset that are not referenced by the list of frames
        /// </summary>
        [ContextMenu("Remove Dereferenced Frames")]
        public virtual void RemoveDereferencedFrames()
        {
            List<T> framesToRemove = new();
            foreach (T frame in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(UnityEditor.AssetDatabase.GetAssetPath(this)).OfType<T>())
            {
                if (!frames.frames.Contains(frame))
                {
                    framesToRemove.Add(frame);
                }
            }
            foreach (T frame in framesToRemove)
            {
                frames.frames.Remove(frame);
                UnityEditor.AssetDatabase.RemoveObjectFromAsset(frame);
                DestroyImmediate(frame, true);
            }

            UnityEditor.AssetDatabase.SaveAssets();
        }

        #endif


        // Allow access thru [] operator
        public T this[int index]
        {
            get
            {

                if (index < 0 || index >= frames.frames.Count)
                {
                    Debug.LogError($"Index {index} out of range for {this.name}");
                    return frames.frames[0];
                }
                return frames.frames[index];
            }
        }

    }
}
