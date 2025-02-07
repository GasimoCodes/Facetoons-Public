using System;
using Unity.Properties;
using UnityEngine;

namespace Gasimo.FaceToons
{
    public interface IExpressionContainer
    {
        float ExpressionValue { get; set; }
        Texture2DArray ExpressionMap { get; }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public class ExpressionPickerAttribute : PropertyAttribute { }

}
