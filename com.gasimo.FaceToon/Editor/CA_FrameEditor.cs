using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Gasimo.FaceToon;

namespace Gasimo.FaceToon.Editor
{

    [CustomEditor(typeof(CA_Frame), true)]
    public class CA_FrameEditor : UnityEditor.Editor
    {
        public override Texture2D RenderStaticPreview(string assetPath, Object[] subAssets, int width, int height)
        {

            if (subAssets.Length > 0)
            {
                foreach (Object subAsset in subAssets)
                {
                    if (subAsset is CA_Frame)
                    {
                        if (((CA_Frame)subAsset).texture != null)
                        {
                            return AssetPreview.GetAssetPreview(((CA_Frame)subAsset).texture);
                        }
                    }
                }
            }

            return base.RenderStaticPreview(assetPath, subAssets, width, height);
        }
    }
}