using System;
using UnityEngine;

namespace Gasimo.FaceToons
{
    /// <summary>
    /// Helper class to store a local position and a value.
    /// </summary>
    [Serializable]
    public class EyeVectorOverride
    {
        public Vector3 WorldPositionOffset;
        public Quaternion QuaternionOffset;

        public bool ApplyLocal = false;
        public Vector3 LocalValue;

        public Vector3 GetFinalValue()
        {
            if (!ApplyLocal)
            {
                return LocalValue;
            }

            return WorldPositionOffset + QuaternionOffset * LocalValue;
        }

        public EyeVectorOverride(Vector3 value, Vector3 worldPositionOffset)
        {
            WorldPositionOffset = worldPositionOffset;
            LocalValue = value;
        }

        public EyeVectorOverride() { }
    }
}
