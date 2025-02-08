using Gasimo.FaceToons.Mouth.Timeline;
using UnityEditor;
using UnityEditor.Overlays;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.UIElements;

namespace Gasimo.FaceToons.Editor
{
    [Overlay(typeof(SceneView), "FaceToons Rig", true, defaultLayout = Layout.Panel, priority = 1)]
    public class FT_EditorOverlay : Overlay
    {

        private static FT_EditorOverlay instance;
        public static FT_EditorOverlay Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new FT_EditorOverlay();
                    instance.root = instance.CreateContent(Layout.Panel);
                    // Add to scene
                    SceneView.AddOverlayToActiveView<FT_EditorOverlay>(instance);
                }
                return instance;
            }
        }

        public VisualElement root;

        private IMouthRigBinding currentBind;
        
        public void AddRigBind(UnityEditor.Editor bind)
        {
            // Remove all child from root and repopulate
            root.Clear();

            // Add the new editor
            root.Add(bind.CreateInspectorGUI());
        }

        public override VisualElement CreatePanelContent()
        {
            var root = new VisualElement() { name = "FaceToons" };
            root.Add(new Label() { text = "Hello" });

            if (currentBind != null)
            {
                root.Add(new Label() { text = currentBind.GetExpressionContainer().ToString() });
            }
            else
            {
                root.Add(new Label() { text = "Not yet implemented, to be done in future version" });
            }


            return root;
        }

        public void RemoveFromSceneView()
        {
            SceneView.RemoveOverlayFromActiveView<FT_EditorOverlay>(FT_EditorOverlay.Instance);
        }
    }
}
