using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class CA_FrameCollectionBaseEditor : EditorWindow
{
    [SerializeField]
    private VisualTreeAsset m_VisualTreeAsset = default;

    [MenuItem("Window/UI Toolkit/CA_FrameCollectionBaseEditor")]
    public static void ShowExample()
    {
        CA_FrameCollectionBaseEditor wnd = GetWindow<CA_FrameCollectionBaseEditor>();
        wnd.titleContent = new GUIContent("CA_FrameCollectionBaseEditor");
    }

    public void CreateGUI()
    {
        // Each editor window contains a root VisualElement object
        VisualElement root = rootVisualElement;

        // VisualElements objects can contain other VisualElement following a tree hierarchy.


        // Instantiate UXML
        VisualElement labelFromUXML = m_VisualTreeAsset.Instantiate();
        root.Add(labelFromUXML);
    }
}
