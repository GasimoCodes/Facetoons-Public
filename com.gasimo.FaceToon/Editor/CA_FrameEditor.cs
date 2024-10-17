using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Gasimo.FaceToon;

namespace Gasimo.FaceToon.Editor
{

    [CustomEditor(typeof(CA_FrameBase), true)]
    public class CA_FrameEditor : UnityEditor.Editor
    {
        public override Texture2D RenderStaticPreview(string assetPath, UnityEngine.Object[] subAssets, int width, int height)
        {
            CA_FrameBase actor = target as CA_FrameBase;

            if (actor == null || actor.GetTextures() == null || actor.GetTextures().Length == 0)
                return null;

            Texture2D previewTexture = null;

            while (previewTexture == null)
            {
                previewTexture = AssetPreview.GetAssetPreview(actor.GetTextures()[0]);
            }

            Texture2D cache = new Texture2D(width, height);
            EditorUtility.CopySerialized(previewTexture, cache);
            return cache;
        }
    }
}