using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityEditorInternal;
using System.Runtime.CompilerServices;

namespace Gasimo.FaceToons.Mouth.Timeline.Editor
{
    /// <summary>
    /// Editor settings for Rhubarb Lip Sync, contains paths to Rhubarb executable.
    /// </summary>
    public class RhubarbFTSettings : ScriptableObject
    {
        public const string settingsPath = "UserSettings/Gasimo/FaceToons/Rhubarb.asset";
        public const string labelPath = "Gasimo/FaceToons/Rhubarb Lip Sync";

        [SerializeField]
        public string rhubarbBinaryPath;


        public static RhubarbFTSettings GetOrCreateSettings()
        {
            var obj = InternalEditorUtility.LoadSerializedFileAndForget(settingsPath);

            if (obj != null && obj.Length > 0 && obj[0] is RhubarbFTSettings setting)
            {
                return setting;
            }
            else
            {
                setting = CreateInstance<RhubarbFTSettings>();
                setting.rhubarbBinaryPath = "";

                // Create path if it doesn't exist
                if (!System.IO.Directory.Exists(System.IO.Path.GetDirectoryName(settingsPath)))
                {
                    System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(settingsPath));
                }

                InternalEditorUtility.SaveToSerializedFileAndForget(new Object[] { setting }, settingsPath, true);
                return setting;
            }
        }

        public void SaveSettings()
        {
            InternalEditorUtility.SaveToSerializedFileAndForget(new Object[] { this }, settingsPath, true);
        }

    }

    /// <summary>
    /// Setting provider for the Rhubarb Lipsync facetoons extension.
    /// </summary>
    static class RhubarbFTSettingsProvider
    {
        [SettingsProvider]
        public static SettingsProvider CreateToonFaceSettings()
        {

            var provider = new SettingsProvider(RhubarbFTSettings.labelPath, SettingsScope.User)
            {

                guiHandler = (searchContext) =>
                {
                    var settings = RhubarbFTSettings.GetOrCreateSettings();

                    if (IsRhubarbPathValid(settings.rhubarbBinaryPath))
                    {
                        // add indent
                        EditorGUILayout.BeginScrollView(Vector2.zero);



                        EditorGUILayout.BeginHorizontal();
                        EditorGUILayout.LabelField("Rhubarb Path", settings.rhubarbBinaryPath);
                        

                        if (GUILayout.Button("Edit"))
                        {
                            TryAssignRhubarb(settings);
                        }

                        EditorGUILayout.EndHorizontal();
                    
                        EditorGUILayout.EndScrollView();

                    }
                    else
                    {

                        if (GUILayout.Button("Locate Rhubarb"))
                        {
                            TryAssignRhubarb(settings);
                        }
                    }

                },

                // Populate the search keywords to enable smart search filtering and label highlighting:
                keywords = new HashSet<string>(new[] { "Rhubarb", "Lip Sync" })
            };

            return provider;

        }


        private static string LocateRhubarb()
        {
#if UNITY_EDITOR_WIN
            return EditorUtility.OpenFilePanel("Open Rhubarb exe", "", "exe");
#endif
#if UNITY_EDITOR_OSX
            return rhubarbBinaryPath = EditorUtility.OpenFilePanel("Open Rhubarb", "", "");
#endif
        }

        private static bool IsRhubarbPathValid(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return false;
            }

            return RhubarbEditorProcess.IsValid(path);
        }

        private static void TryAssignRhubarb(RhubarbFTSettings settings)
        {
            string l = LocateRhubarb();

            Debug.Log(l);

            if (IsRhubarbPathValid(l))
            {
                settings.rhubarbBinaryPath = l;
                settings.SaveSettings();
            }
            else
            {
                EditorUtility.DisplayDialog("Error", $"Invalid Rhubarb path. No changes were made.", "OK");
            }

        }

    }



}
