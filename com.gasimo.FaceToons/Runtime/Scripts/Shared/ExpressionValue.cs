using System;
using UnityEngine;

namespace Gasimo.FaceToons
{
    public interface IExpressionContainer
    {
        float ExpressionValue { get; set; }
        FT_FrameCollectionBase ExpressionMap { get; }
    }


    [AttributeUsage(AttributeTargets.All)]
    public class ExpressionPickerAttribute : PropertyAttribute { }


    [AttributeUsage(AttributeTargets.Field)]
    public class AssetPickerAttribute : PropertyAttribute
    {
        public string Title;
        public bool AllowNull = true;

        public AssetPickerAttribute(bool allowNull = true, string title = "")
        {
            Title = title;
            AllowNull = allowNull;
        }
    }

}
