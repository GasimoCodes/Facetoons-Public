using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class FT_ExpressionPicker : EditorWindow
{
    [SerializeField]
    private VisualTreeAsset m_VisualTreeAsset = default;

    [MenuItem("Window/UI Toolkit/FT_ExpressionPicker")]
    public static void ShowExample()
    {
        FT_ExpressionPicker wnd = GetWindow<FT_ExpressionPicker>();
        wnd.titleContent = new GUIContent("FT_ExpressionPicker");
    }

    public void CreateGUI()
    {
        // Each editor window contains a root VisualElement object
        VisualElement root = rootVisualElement;

        // VisualElements objects can contain other VisualElement following a tree hierarchy.
        VisualElement label = new Label("Hello World! From C#");
        root.Add(label);

        // Instantiate UXML
        VisualElement labelFromUXML = m_VisualTreeAsset.Instantiate();
        root.Add(labelFromUXML);
    }
}
