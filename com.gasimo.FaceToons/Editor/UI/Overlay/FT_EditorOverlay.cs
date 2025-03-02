using Gasimo.FaceToons.Mouth.Timeline;
using UnityEditor;
using UnityEditor.Overlays;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.UIElements;

namespace Gasimo.FaceToons.Editor
{
    //[Overlay(typeof(SceneView), "FaceToons Rig", true, defaultLayout = Layout.Panel, priority = 1)]
    /// <summary>
    /// Work in Progress Feature. This overlay is intended to show the current state of the FaceToons Rig in the SceneView.
    /// </summary>
    public class FT_EditorOverlay : Overlay, ITransientOverlay
    {

        private static FT_EditorOverlay instance;
        public static FT_EditorOverlay Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new FT_EditorOverlay();
                    instance.CreateContent(Layout.Panel);
                    // Add to scene
                    // SceneView.AddOverlayToActiveView<FT_EditorOverlay>(instance);
                }
                return instance;
            }
        }


        public bool visible => currentBind != null;

        private Label status;
        private VisualElement container;
        private Object currentBind;
        int createCounter = 0;

        public void Bind(Object obj)
        {
            /*
            currentBind = obj;
            Debug.Log("Binded " + createCounter);
        

            status.text = "FTRig bind call " + obj.name + " (" + createCounter + ")";

            container.Clear();
            UnityEditor.Editor editor = UnityEditor.Editor.CreateEditor(obj);
            container.Add(editor.CreateInspectorGUI());
        */
        }

        public override VisualElement CreatePanelContent()
        {
            var root = new VisualElement() { name = "FaceToons" };

            status = new Label() { text = "FTRig Label " + createCounter };

            root.Add(status);

            createCounter++;

            if (currentBind != null)
            {
                Bind(currentBind);
            }
            
            container = new VisualElement();
            root.Add(container);

            return root;
        }
    }
}
