using UnityEngine;

namespace Gasimo.FaceToons.Editor
{
    using UnityEngine;
    using UnityEditor;
    using Gasimo.FaceToons.Eyes;
    using Gasimo.FaceToons.Mouth;

    public class FrameCreatorMenu : Editor
    {
        const string menuPath = "Assets/Create/Gasimo/Face Toons/Convert Selected Textures to Frames/";

        [MenuItem(menuPath + "Eye Iris", false, 10)]
        public static void CreateEyeFrameIris()
        {
            CreateFrame<FT_EyeIrisFrame>("EyeFrameIris");
        }

        [MenuItem(menuPath + "Eye Cover", false, 11)]
        public static void CreateEyeFrameCover()
        {
            CreateFrame<FT_EyeCoverFrame>("EyeFrameCover");
        }

        [MenuItem(menuPath + "Eye Emblem", false, 12)]
        public static void CreateEyeFrameEmblem()
        {
            CreateFrame<FT_EyeEmblemFrame>("EyeFrameEmblem");
        }

        [MenuItem(menuPath +  "Mouth Single", false, 13)]
        public static void CreateMouthFrameSingle()
        {
            CreateFrame<FT_FrameMouth>("MouthFrameSingle");
        }

        [MenuItem(menuPath + "Mouth Double", false, 14)]
        public static void CreateMouthFrameDouble()
        {
            CreateFrame<FT_FrameMouthMA>("MouthFrameDouble");
        }

        private static void CreateFrame<T>(string frameName) where T : FT_FrameBase
        {
            foreach (var obj in Selection.objects)
            {
                if (obj is Texture2D texture)
                {
                    // Create a new ScriptableObject
                    T frame = ScriptableObject.CreateInstance<T>();

                    // Assign the texture property based on the type
                    if (frame is FT_EyeFrameBase eyeFrame)
                    {
                        eyeFrame.texture = texture;
                    }
                    else if (frame is FT_FrameMouth mouthFrame)
                    {
#if UNITY_EDITOR
                        mouthFrame.Front = texture;
#endif
                    }
                    else if (frame is FT_EyeCoverFrame eyeCover)
                    {
                        eyeCover.texture = texture;
                    }

                    // Save the ScriptableObject as an asset
                    string assetPath = AssetDatabase.GetAssetPath(texture);
                    string directory = System.IO.Path.GetDirectoryName(assetPath);
                    string fileName = $"{frameName}_{texture.name}.asset";
                    string assetFilePath = AssetDatabase.GenerateUniqueAssetPath($"{directory}/{fileName}");

                    AssetDatabase.CreateAsset(frame, assetFilePath);
                    AssetDatabase.SaveAssets();
                    AssetDatabase.Refresh();

                    Debug.Log($"Created {frameName} ScriptableObject for texture: {texture.name}");
                }
                else
                {
                    Debug.LogWarning($"Selected object is not a Texture2D: {obj.name}");
                }
            }
        }

        [MenuItem(menuPath + "Eye Iris", true)]
        [MenuItem(menuPath + "Eye Cover", true)]
        [MenuItem(menuPath + "Eye Emblem", true)]
        [MenuItem(menuPath + "Mouth Single", true)]
        [MenuItem(menuPath + "Mouth Double", true)]
        private static bool ValidateCreateFrame()
        {
            // Ensure that only textures are selected
            foreach (var obj in Selection.objects)
            {
                if (obj is not Texture2D)
                {
                    return false;
                }
            }
            return true;
        }
    }

}
