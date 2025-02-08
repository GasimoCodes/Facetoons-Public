using System;
using Unity.Properties;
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

}
