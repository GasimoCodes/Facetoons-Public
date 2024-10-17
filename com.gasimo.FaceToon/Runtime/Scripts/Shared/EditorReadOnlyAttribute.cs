using UnityEngine;

namespace Gasimo.FaceToon
{
    public class EditorReadOnlyAttribute : PropertyAttribute { }

    // Attribute for Vector3 fields that should be displayed as a gizmo in the scene view
    /// <summary>
    /// Attribute to mark Vector3 fields for gizmo editing
    /// </summary>
    public class DraggablePointAttribute : PropertyAttribute { }

}