using UnityEngine;
using Gasimo.FaceToon.Mouth;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Gasimo.FaceToon.Mouth
{
    [ExecuteInEditMode]
    public class MouthAnimatorDouble : MouthAnimatorBase<MouthFrameMA>
    {
        [Header("References")]
        public Camera Camera;
        public Transform MouthRenderer;

        [Header("Sprite Settings")]
        [Range(0, 32)]
        public int spriteIndex;
        public FrameCollectionMouthMA sprites;

        [Header("Angle Settings")]
        public int maxAngle = 60;
        public float maxYContribution = 0.25f;
        public float frontMouthMaxAngle = 5;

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

        private void InitializeComponents()
        {
            Camera = Camera.main;
            target = MouthRenderer.GetComponent<IMouthRenderer>();
            if (target == null)
            {
                Debug.LogError($"No component with {nameof(IMouthRenderer)} exists or is assigned in MouthAnimator. Please assign it.", this);
            }
        }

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

        private void UpdateMouthOrientation()
        {
            transform.LookAt(new Vector3(Camera.transform.position.x, transform.position.y, Camera.transform.position.z), Vector3.up);

            angleY = transform.localRotation.eulerAngles.y;
            if (angleY > 180) angleY -= 360;

            angleY = Mathf.Clamp(angleY, -maxAngle, maxAngle);
            transform.localEulerAngles = new Vector3(0, angleY, 0);
        }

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

        public override void SetMouthCollection(CA_FrameCollectionBase<MouthFrameMA> collection)
        {
            sprites = (FrameCollectionMouthMA)collection;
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