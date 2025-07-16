using UnityEngine;
using Gasimo.FaceToons.Mouth;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine.Rendering;
using System;





#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Gasimo.FaceToons.Mouth
{
    /// <summary>
    /// Sample implementation of a mouth animator that uses two sprites for the mouth and changes them based on the angle of the camera.
    /// </summary>
    [HelpURL(FT_Const.DocsURL + "manual/Mouth/mouthanimator.html")]
    [AddComponentMenu(FT_Const.ScriptCategoryPath + "Mouth Animator (Double)")]
    public class MouthAnimatorDouble : MouthAnimatorBase<FT_FrameMouthMA>
    {
        [Header("References")]
        public Camera Camera;
        public Transform MouthRenderer;

        [Header("Sprite Settings")]

        public int spriteIndex;
        public FT_FrameMouthMACollection sprites;

        [Header("Angle Settings")]
        public int maxAngle = 60;
        public float maxYContribution = 0.25f;
        public float frontMouthMaxAngle = 5;

        [ReadOnly]
        [SerializeField]
        private IMouthRenderer target;
        private float angleY;

        [Header("Rendering")]
        [Tooltip("Enable this if you want to support multiple cameras rendering at once. This is useful for multi-camera setups or split-screen games. It incurs a minor performance cost.")]
        public bool EnableMultiCameraSupport = true;

        [Header("Debug")]
        [SerializeField]
        bool UpdateInEditMode = false;

        [NonSerialized]
        bool isSubscribedToOnRender = false;

        [Header("Editor")]

        /// <summary>
        /// Label for the asset. Used to identify the frames belonging to this character for editor pickers.
        /// </summary>
        [Tooltip("Label for the asset. Used to identify the frames belonging to this character for editor pickers.")]
        public string AssetLabel;
        public override string AssetLabelFilter => AssetLabel;



        private void Start()
        {
            InitializeComponents();
        }

        private void Update()
        {
            UpdateCamera();
            UpdateMouthOrientation();
            UpdateMouthSprite();
        }

        /// <summary>
        /// Pulls the necessary components and initializes the mouth animator.
        /// </summary>
        private void InitializeComponents()
        {
            Camera = Camera.main;

            if (MouthRenderer == null)
            {
                Debug.LogError($"No MouthRenderer assigned in MouthAnimator. Please assign it.", this);
                return;
            }

            target = MouthRenderer.GetComponent<IMouthRenderer>();
            if (target == null)
            {
                Debug.LogError($"No component with {nameof(IMouthRenderer)} exists or is assigned in MouthAnimator. Please assign it.", this);
            }

            SubscribeToMultiCamSupport();
        }

        private void SubscribeToMultiCamSupport()
        {
            // Refresh cams and assignments in editor
            UpdateCamera();

            if (!isSubscribedToOnRender && EnableMultiCameraSupport)
            {
                // This adds support for multiple cameras rendering at once both in-editor and in-game
                RenderPipelineManager.beginCameraRendering += RenderContextWrapper;
                isSubscribedToOnRender = true;
            }
        }


        /// <summary>
        /// Gets the currently used camera for the mouth animator. Used in editor mode. Can be overriden when using SRPs and MultiCameraSupport is enabled.
        /// </summary>
        private void UpdateCamera()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                // First, try to get the active Scene view camera
                var sceneView = UnityEditor.SceneView.lastActiveSceneView;
                bool isSceneViewAvailable = sceneView != null && sceneView.camera != null;

                // Check if any scene view is focused/has focus
                bool isSceneViewFocused = UnityEditor.EditorWindow.focusedWindow is UnityEditor.SceneView;

                if (isSceneViewAvailable && isSceneViewFocused)
                {
                    Camera = sceneView.camera;
                
                }
                else
                {
                    // If Scene view is not available or not focused, use Game view camera
                    Camera = Camera.main;
                }

                // Debug.Log($"UpdateCamera: {Camera}");

                // Update target if needed
                if (target == null && MouthRenderer != null)
                {
                    target = MouthRenderer.GetComponent<IMouthRenderer>();
                }
            }
#endif
        }

        /// <summary>
        /// Called during SRP render loop when EnableMultiCameraSupport is enabled.
        /// </summary>
        /// <param name="context"></param>
        /// <param name="camera"></param>
        private void RenderContextWrapper(ScriptableRenderContext context, Camera camera)
        {
            //Debug.Log("RenderContextWrapper: " + camera);
            SetCamera(camera);
            isSubscribedToOnRender = true;
        }

        /// <summary>
        /// Sets the camera to be used by the mouth animator and updates the mouth orientation.
        /// </summary>
        /// <param name="camera"></param>
        public void SetCamera(Camera camera)
        {
            Camera = camera;
            UpdateMouthOrientation();
            UpdateMouthSprite();
        }

        /// <summary>
        /// Updates the mouth orientation based on the camera angle.
        /// </summary>
        private void UpdateMouthOrientation()
        {
            transform.LookAt(new Vector3(Camera.transform.position.x, transform.position.y, Camera.transform.position.z), Vector3.up);

            angleY = transform.localRotation.eulerAngles.y;
            if (angleY > 180) angleY -= 360;

            angleY = Mathf.Clamp(angleY, -maxAngle, maxAngle);
            transform.localEulerAngles = new Vector3(0, angleY, 0);
        }

        /// <summary>
        /// Forces the <see cref="target"/>  to update with a new sprite index based on cached camera angle.
        /// </summary>
        private void UpdateMouthSprite()
        {
            if (angleY < -frontMouthMaxAngle)
            {
                SetMouthSprite(false, true);
            }
            else if (angleY > frontMouthMaxAngle)
            {
                SetMouthSprite(true, true);
            }
            else
            {
                SetMouthSprite(false, false);
            }
        }

        private void OnGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, transform.position + transform.forward * 2);

            Gizmos.color = Color.blue;
            Gizmos.DrawLine(transform.position, transform.position + Camera.transform.forward * 2);
        }

        public override void SetSpriteIndex(int index)
        {
            spriteIndex = index;
        }

        public override void SetMouthCollection(FT_FrameCollectionBase<FT_FrameMouthMA> collection)
        {
            sprites = (FT_FrameMouthMACollection)collection;
            target.SetCollection(sprites.TextureArray);
        }


        private void SetMouthSprite(bool flipped, bool useSideSprite)
        {
            if (target == null)
            {
                return;
            }

            target.SetFlipped(flipped);
            TranslateIndex(spriteIndex, useSideSprite);
            target.SetCollection(sprites.TextureArray);

        }

        void TranslateIndex(int index, bool isSide = false)
        {
            if (!isSide)
            {
                target.SetIndex(index * 2);
            }
            else
            {
                target.SetIndex(index * 2 + 1);
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (!UpdateInEditMode && !EnableMultiCameraSupport)
            {
                ForceUpdate();
            }
        }

        private void OnDrawGizmos()
        {
            if (UpdateInEditMode)
            {
                if (!isSubscribedToOnRender)
                {
                    SubscribeToMultiCamSupport();
                }

                // Force is not needed when we are updating every frame rendered.
                if (!EnableMultiCameraSupport)
                { 
                    ForceUpdate();
                }
            }
        }

        public override void ForceUpdate()
        {
            Update();
        }

        public override FT_FrameCollectionBase GetMouthCollection()
        {
            return sprites;
        }

        private void OnDestroy()
        {
            RenderPipelineManager.beginCameraRendering -= RenderContextWrapper;
            isSubscribedToOnRender = false;
        }
    }
}