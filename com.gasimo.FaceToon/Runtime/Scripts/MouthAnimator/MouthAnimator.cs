using FriendlyMonster.RhubarbTimeline;
using Gasimo.FaceToon.MouthAnimator;
using NUnit.Framework.Constraints;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Gasimo.FaceToon.Mouth
{

    [ExecuteInEditMode]
    public class MouthAnimator : RhubarbSprite, IMouthAnimator
    {

        public Camera Camera;
        public Transform headRef;

        [Range(0, 32)]
        public int spriteIndex;

        public FrameCollectionMouthMA sprites;
        public float angleY;


        public Transform MouthRenderer;
        IMouthRenderer target;

        public int maxAngle = 60;
        public float maxYContribution = 0.25f;
        public float frontMouthMaxAngle = 5;


        Vector3 parentForwardDebug;
        Vector3 mouthForwardDebug;

        void Start()
        {

            //decal = GetComponentInChildren<DecalProjector>();
            Camera = Camera.main;
            target = MouthRenderer.GetComponent<IMouthRenderer>();  
            if (target != null )
            {
                Debug.LogError("No component with " + nameof(IMouthRenderer) + " exists or is assigned in MouthAnimator. Please assign it.", this);
            }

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



        public void Update()
        {

#if UNITY_EDITOR

            if (!Application.isPlaying)
            {
                // Get current Editor scene camera 
                Camera = UnityEditor.SceneView.lastActiveSceneView.camera;

                // Move this to OnDirty!!
                if(target == null ) {
                    target = MouthRenderer.GetComponent<IMouthRenderer>();
                }
            }

#endif

            transform.LookAt(new Vector3(Camera.transform.position.x, transform.position.y, Camera.transform.position.z), Vector3.up);


            // Get Y angle of mouth as it appears in editor (Signed)

            angleY = transform.localRotation.eulerAngles.y;

            if (angleY > 180)
            {
                angleY -= 360;
            }

            parentForwardDebug = transform.parent.forward;
            mouthForwardDebug = transform.forward;

            // Clamp
            if (Mathf.Abs(angleY) > maxAngle)
            {
                transform.localEulerAngles = new Vector3(0, Mathf.Clamp(angleY, -maxAngle, maxAngle), 0);
            }
            else
            {
                transform.localEulerAngles = new Vector3(0, transform.localEulerAngles.y, 0);
            }

            // Switch sprite based on angle
            // If left, use sprites[0]
            // If front, use sprites[1]
            // If right, use sprites[0] but mirrored

            if (angleY < -frontMouthMaxAngle)
            {
                // Left
                target.SetTexture(sprites[spriteIndex], true);
                // decalMat.SetTexture("_BumpMap", sprites[spriteIndex].right.depth);
                //decal.uvScale = new Vector3(1, 1, 1);
                // modify scale so that x is positive (abs)
                target.SetFlipped(false);
            }
            else if (angleY > frontMouthMaxAngle)
            {
                // Right
                target.SetTexture(sprites[spriteIndex], true);
                // decalMat.SetTexture("_BumpMap", sprites[spriteIndex].right.depth);
                //
                // modify scale so that x is negative
                target.SetFlipped(true);
            }
            else
            {
                // Front
                target.SetTexture(sprites[spriteIndex], false);
                // decalMat.SetTexture("_BumpMap", sprites[spriteIndex].front.depth);
                //decal.uvScale = new Vector3(1, 1, 1);
                // modify scale so that x is positive (abs)
               target.SetFlipped(false);
            }

        }

        public void SetSpriteIndex(int index)
        {
            spriteIndex = index;
        }

        public void SetMouthFrameCollection(FrameCollectionMouthMA collection)
        {
            sprites = collection;
        }

        public override MouthShape MouthShape
        {
            set
            {
                // Debug.Log("Setting mouth shape to " + value);
                switch (value)
                {
                    case MouthShape.A:
                        spriteIndex = 0;
                        break;
                    case MouthShape.B:
                        spriteIndex = 1;
                        break;
                    case MouthShape.C:
                        spriteIndex = 2;
                        break;
                    case MouthShape.D:
                        spriteIndex = 3;
                        break;
                    case MouthShape.E:
                        spriteIndex = 4;
                        break;
                    case MouthShape.F:
                        spriteIndex = 5;
                        break;
                    case MouthShape.G:
                        spriteIndex = 6;
                        break;
                    case MouthShape.H:
                        spriteIndex = 7;
                        break;
                    case MouthShape.X:
                        spriteIndex = 8;
                        break;
                }
            }
        }






        // Draw gizmos to debug angles
        private void OnDrawGizmos()
        {
            // Draw a line for parent transform forward
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, transform.position + transform.forward * 2);

            // Draw a line for camera forward
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(transform.position, transform.position + Camera.transform.forward * 2);
        }




    }
}