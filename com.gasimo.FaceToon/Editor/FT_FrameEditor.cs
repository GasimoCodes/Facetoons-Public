using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Gasimo.FaceToon;
using System.Threading;

namespace Gasimo.FaceToon.Editor
{

    [CustomEditor(typeof(FT_FrameBase), true)]
    public class FT_FrameEditor : UnityEditor.Editor
    {

        public override Texture2D RenderStaticPreview(string assetPath, UnityEngine.Object[] subAssets, int width, int height)
        {

            FT_FrameBase actor = target as FT_FrameBase;

            if (actor == null)
                return base.RenderStaticPreview(assetPath, subAssets, width, height);

            var textures = actor.GetTextures();

            if (textures == null || textures.Length == 0 || textures[0] == null)
                return base.RenderStaticPreview(assetPath, subAssets, width, height);

            Texture2D frameTex = textures[0];

            if (frameTex == null)
            {
                return base.RenderStaticPreview(assetPath, subAssets, width, height);
            }

            Texture2D previewTexture = null;

            int i = 50;

                while (previewTexture == null)
                {
                    i--;
                    previewTexture = AssetPreview.GetAssetPreview(frameTex);

                    Thread.Sleep(5);

                    if (i <= 0)
                    {
                        return null;
                    }
                }
            


            Texture2D cache = new Texture2D(width, height);
            EditorUtility.CopySerialized(previewTexture, cache);
            return cache;
        }

    }
}