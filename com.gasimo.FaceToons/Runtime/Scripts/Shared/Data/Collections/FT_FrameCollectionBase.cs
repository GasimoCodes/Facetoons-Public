using Gasimo.FaceToons;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Gasimo.FaceToons
{
    /// <summary>
    /// Base class for the collection of frames. Contains methods for creating and updating a Texture2DArray from the frames.
    /// </summary>
    public abstract class FT_FrameCollectionBase : ScriptableObject
    {

#if UNITY_EDITOR

        /// <summary>
        /// Renders texture into temp texture and returns a duplicate of the texture, fast.
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        Texture2D duplicateTexture(Texture2D source)
        {
            RenderTexture renderTex = RenderTexture.GetTemporary(
                        source.width,
                        source.height,
                        0,
                        RenderTextureFormat.ARGB32,
                        RenderTextureReadWrite.Default);

            Graphics.Blit(source, renderTex);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = renderTex;
            Texture2D readableText = new Texture2D(source.width, source.height);
            readableText.ReadPixels(new Rect(0, 0, renderTex.width, renderTex.height), 0, 0);
            readableText.Apply();
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(renderTex);
            return readableText;
        }

        /// <summary>
        /// Returns a list of frames to be compiled into a Texture2DArray
        /// </summary>
        /// <returns></returns>
        public abstract List<Texture2D> CollectFramesEditor();
        /// <summary>
        /// Returns a non-null string if there are any issues with the frames in the collection.
        /// </summary>
        /// <returns>String with error message</returns>
        public abstract string CheckFramesValidityEditor();

        /// <summary>
        /// Create or update the Texture2DArray from the frames in the collection.
        /// </summary>
        public virtual void CreateUpdateTextureArray()
        {
            string err = CheckFramesValidityEditor();
            if (err != null)
            {
                // Show error dialog
                UnityEditor.EditorUtility.DisplayDialog("Cannot generate TextureArray", err, "OK");
                return;
            }

            List<Texture2D> frames = CollectFramesEditor();


            int width = frames[0].width;
            int height = frames[0].height;

            TextureFormat format = TextureFormat.ARGB32;

            bakedArray = new Texture2DArray(width, height, frames.Count, format, true, false);


            for (int i = 0; i < frames.Count; i++)
            {
                // Make texture readable
                Texture2D tex = duplicateTexture(frames[i]);
                tex.name = "MyTex " + i + " " + frames[i].name;

                Color32[] pixelData = tex.GetPixels32();
                bakedArray.SetPixels32(pixelData, i);
            }

            bakedArray.Apply();

            // Save bakedArray as subAsset of this asset
            string path = UnityEditor.AssetDatabase.GetAssetPath(this);
            bakedArray.name = this.name + "_TextureArray";

            List<Texture2DArray> framesToRemove = new List<Texture2DArray>();
            foreach (Texture2DArray frame in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(UnityEditor.AssetDatabase.GetAssetPath(this)).OfType<Texture2DArray>())
            {
                framesToRemove.Add(frame);
            }

            foreach (var frame in framesToRemove)
            {
                UnityEditor.AssetDatabase.RemoveObjectFromAsset(frame);
                DestroyImmediate(frame, true);
            }


            UnityEditor.AssetDatabase.AddObjectToAsset(bakedArray, this);
            UnityEditor.AssetDatabase.SaveAssets();



            // Mark dirty
            UnityEditor.EditorUtility.SetDirty(this);

            // Save
            path = UnityEditor.AssetDatabase.GetAssetPath(this);
            Debug.Log("Texture baked into array at " + path);
            UnityEditor.AssetDatabase.ImportAsset(path, UnityEditor.ImportAssetOptions.ForceUpdate);

        }

        /// <summary>
        ///  Validates whether the frame is valid and can be used to construct the TextureArray.
        /// </summary>
        /// <param name="texture">Texture to check</param>
        /// <param name="defaultSize">Base resolution of the array</param>
        /// <param name="defaultFormat">Supported format by the array</param>
        /// <returns>Null if all passed, otherwise returns an error message</returns>
        protected string TextureValidator(Texture2D texture, Vector2Int defaultSize, TextureFormat defaultFormat)
        {
            if (texture == null)
            {
                return "Texture {0} is missing!";
            }

            if (texture == null)
            {
                return "Frame {0} is missing!";
            }

            if (texture == null)
            {
                return "Frame {0} has a missing texture!";
            }

            if (texture.format != defaultFormat)
            {
                return "Frame {0} has a different texture format than first frame!" + $" Found {texture.format}, expected {defaultFormat}.";
            }

            if (texture.width != defaultSize.x || texture.height != defaultSize.y)
            {
                return "Frame {0} has a different resolution than first frame! Found " + $"{texture.width}x{texture.height}, expected {defaultSize.x}x{defaultSize.y}.";
            }

            return null;
        }

        /// <summary>
        /// Removes the baked Texture2DArray from the editor ScriptableObject. 
        /// EDITOR ONLY
        /// </summary>
        public void DeleteTextureArrayEditor()
        {
            if (bakedArray != null)
            {
                UnityEditor.AssetDatabase.RemoveObjectFromAsset(bakedArray);
                DestroyImmediate(bakedArray);
                bakedArray = null;
                UnityEditor.EditorUtility.SetDirty(this);
                UnityEditor.AssetDatabase.SaveAssets();

            }
        }


#endif
        [ReadOnly]
        [SerializeField]
        [Tooltip("Texture array containing all the frames in the collection. Read-only. Please use the custom inspector to regenerate this field.")]
        protected Texture2DArray bakedArray;

        /// <summary>
        /// Read-only Texture array containing made from all the frames in this collection.
        /// </summary>
        public Texture2DArray TextureArray {
            get
            {
                if (bakedArray == null)
                {
                    Debug.LogError("TextureArray is null, please create or update the texture array.", this);
                }
                return bakedArray;
            }
        }

        /// <summary>
        /// Returns all the frame assets in the collection. Used by expression pickers.
        /// </summary>
        public abstract List<FT_FrameBase> Frames { get;}

    }

    /// <summary>
    /// Base class for collection of T frames, use this class to create a collection of frames of type T with the ability to create and update a Texture2DArray from the frames.
    /// </summary>
    /// <typeparam name="T">Frame type</typeparam>
    public abstract class FT_FrameCollectionBase<T> : FT_FrameCollectionBase where T : FT_FrameBase
    {

        [SerializeField]
        protected List<T> frames = new(8);
        public override List<FT_FrameBase> Frames => frames.Cast<FT_FrameBase>().ToList();


#if UNITY_EDITOR
        public override string CheckFramesValidityEditor()
        {
            List<Texture2D> frames = CollectFramesEditor();

            if (frames.Count == 0)
            {
                return "No frames in collection!";
            }

            if (frames[0] == null)
            {
                return "One or more frames has a missing texture!";
            }

            TextureFormat textureFormat = frames[0].format;
            Vector2Int resolution = new Vector2Int(frames[0].width, frames[0].height);

            for (int i = 0; i < frames.Count; i++)
            {
                string error = TextureValidator(frames[i], resolution, textureFormat);
                if (error != null)
                {
                    return string.Format(error, i);
                }
            }

            return null;
        }

        public override List<Texture2D> CollectFramesEditor()
        {
            List<Texture2D> frames = new List<Texture2D>();

            foreach (var frame in this.frames)
            {
                if(frame == null) continue;

                frames.Add(frame.GetTextures()[0]);
            }

            return frames;

        }


#endif


            // Allow access thru [] operator
        public T this[int index]
        {
            get
            {

                if (index < 0 || index >= frames.Count)
                {
                    Debug.LogError($"Index {index} out of range for frame {this.name}");
                    return frames[0];
                }
                return frames[index];
            }
        }

    }
}
