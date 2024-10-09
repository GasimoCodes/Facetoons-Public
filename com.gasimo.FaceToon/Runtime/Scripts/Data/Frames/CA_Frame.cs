using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gasimo.FaceToon
{
    public class CA_Frame : ScriptableObject
    {
        public Texture2D texture;

        public Texture2D GetTexture()
        {

#if UNITY_EDITOR
            if (texture == null)
            {
                Debug.LogError($"Asset {this.GetType()} Frame has a missing texture!", this);
            }
#endif

            return texture;
        }
    }
}