using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;

namespace Gasimo.FaceToons.Shared.Editor
{
    public interface IFilePicker
    {
        string AssetLabel { get; }
        SerializedProperty Property { get; }
    }


    class AssetPickerSource : IFilePicker
    {
        public string LabelFilter;

        public string AssetLabel => LabelFilter;

        public SerializedProperty UnderlyingProp;

        public SerializedProperty Property => UnderlyingProp;


    }
}
