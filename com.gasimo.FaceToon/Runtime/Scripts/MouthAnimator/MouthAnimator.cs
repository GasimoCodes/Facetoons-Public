using FriendlyMonster.RhubarbTimeline;
using Gasimo.FaceToon.MouthAnimator;
using System.Collections;
using System.Collections.Generic;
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


        [SerializeField]
        GameObject decal;
        [SerializeField]
        Material decalMat;

        public int maxAngle = 60;
        public float maxYContribution = 0.25f;
        public float frontMouthMaxAngle = 5;


        public Vector3 parentForwardDebug;
        public Vector3 mouthForwardDebug;

        void Start()
        {

            //decal = GetComponentInChildren<DecalProjector>();
            Camera = Camera.main;
            // decalMat = decal.material;
        }



        public void Update()
        {

#if UNITY_EDITOR

            if (!Application.isPlaying)
            {
                // Get current Editor scene camera 
                Camera = UnityEditor.SceneView.lastActiveSceneView.camera;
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
            } else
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
                decalMat.mainTexture = sprites[spriteIndex].right;
                // decalMat.SetTexture("_BumpMap", sprites[spriteIndex].right.depth);
                //decal.uvScale = new Vector3(1, 1, 1);
                // modify scale so that x is positive (abs)
                decal.transform.localScale = new Vector3(Mathf.Abs(decal.transform.localScale.x), decal.transform.localScale.y, decal.transform.localScale.z);
            }
            else if (angleY > frontMouthMaxAngle)
            {
                // Right
                decalMat.mainTexture = sprites[spriteIndex].right;
                // decalMat.SetTexture("_BumpMap", sprites[spriteIndex].right.depth);
                //decal.uvScale = new Vector3(-1, 1, 1);
                // modify scale so that x is negative
                decal.transform.localScale = new Vector3(Mathf.Abs(decal.transform.localScale.x) * -1, decal.transform.localScale.y, decal.transform.localScale.z);


            }
            else
            {
                // Front
                decalMat.mainTexture = sprites[spriteIndex].texture;
                // decalMat.SetTexture("_BumpMap", sprites[spriteIndex].front.depth);
                //decal.uvScale = new Vector3(1, 1, 1);
                // modify scale so that x is positive (abs)
                decal.transform.localScale = new Vector3(Mathf.Abs(decal.transform.localScale.x), decal.transform.localScale.y, decal.transform.localScale.z);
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



        /*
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
        */



    }
}