using UnityEngine;
using Gasimo.FaceToons.Mouth;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Gasimo.FaceToons.Mouth
{
    /// <summary>
    /// Sample implementation of a mouth animator that uses two sprites for the mouth and changes them based on the angle of the camera.
    /// </summary>
    [ExecuteInEditMode]
    public class MouthAnimatorDouble : MouthAnimatorBase<FT_FrameMouthMA>
    {
        [Header("References")]
        public Camera Camera;
        public Transform MouthRenderer;

        [Header("Sprite Settings")]
        [Range(0, 32)]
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

        private void Start()
        {
            InitializeComponents();
        }

        private void OnEnable()
        {
#if UNITY_EDITOR
            EditorApplication.update += Update;
#endif
        }

        private void OnDisable()
        {
#if UNITY_EDITOR
            EditorApplication.update -= Update;
#endif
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
            target = MouthRenderer.GetComponent<IMouthRenderer>();
            if (target == null)
            {
                Debug.LogError($"No component with {nameof(IMouthRenderer)} exists or is assigned in MouthAnimator. Please assign it.", this);
            }
        }

        /// <summary>
        /// Gets the currently used camera for the mouth animator. Used in editor mode.
        /// </summary>
        private void UpdateCamera()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                Camera = UnityEditor.SceneView.lastActiveSceneView?.camera;

                if(Camera == null)
                {
                    Camera = Camera.main;
                }

                if (target == null)
                {
                    target = MouthRenderer.GetComponent<IMouthRenderer>();
                }
            }
#endif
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
            target.SetFlipped(flipped);
            translateIndex(spriteIndex, useSideSprite);
            target.SetCollection(sprites.TextureArray);

        }

        void translateIndex(int index, bool isSide = false)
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


    }
}