using System;
using UnityEditor;
using UnityEngine;

namespace Gasimo.FaceToons
{
    public interface IExpressionContainer
    {
        float ExpressionValue { get; set; }
        FT_FrameCollectionBase ExpressionMap { get; }
    }

    public interface IFilePicker
    {
        string AssetLabel { get; }
        SerializedProperty Property { get; }
    }

    [AttributeUsage(AttributeTargets.All)]
    public class ExpressionPickerAttribute : PropertyAttribute { }





    [AttributeUsage(AttributeTargets.Field)]
    public class AssetPickerAttribute : PropertyAttribute
    {
        public string LabelProviderName;
        public bool AllowNull = true;

        public AssetPickerAttribute(bool allowNull = true, string labelProviderName = "")
        {
            LabelProviderName = labelProviderName;
            AllowNull = allowNull;
        }
    }






}
