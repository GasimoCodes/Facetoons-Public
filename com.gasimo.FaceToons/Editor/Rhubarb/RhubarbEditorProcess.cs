using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using Gasimo.FaceToons.Mouth.Rhubarb;

namespace Gasimo.FaceToons.Mouth.Timeline.Editor
{
    /// <summary>
    /// Editor process which launches the Rhubarb executable and parses the output.
    /// </summary>
    /// <remarks>
    /// Modified version of: <see cref="https://github.com/gilescoope/rhubarb-timeline"/>
    /// Licensed under MIT License.
    /// </remarks>
    public static class RhubarbEditorProcess
    {
        public static bool IsValid(string rhubarbPath)
        {
#if UNITY_EDITOR_WIN
            return rhubarbPath.EndsWith("rhubarb.exe");
#endif
#if UNITY_EDITOR_OSX
            return rhubarbPath.EndsWith("rhubarb");
#endif
        }

        private static string FixPath(string path)
        {
#if UNITY_EDITOR_WIN
            return path.Replace("/", "\\");
#endif
#if UNITY_EDITOR_OSX
            return path.Replace("\\", "/").Replace(" ", "\\ ");
#endif
        }

        public static (RhubarbData, int, string) Auto(string rhubarbPath, string audioPath, string dialog, bool isG = true, bool isH = true, bool isX = true)
        {
            rhubarbPath = FixPath(rhubarbPath);
            audioPath = FixPath(audioPath);
            string dialogPath = FixPath(Path.Combine(Directory.GetCurrentDirectory(), "Assets/dialog.txt"));
            RhubarbData rhubarbTrack = new()
            {
                keyframes = new List<RhubarbKeyframe>()
            };
            bool isDialog = !string.IsNullOrEmpty(dialog);
            string extendedMouthShapesArgument = ExtendedMouthShapeArgument(isG, isH, isX);

            if (isDialog)
            {
                File.WriteAllText(dialogPath, dialog);
            }

            Process process = new();
#if UNITY_EDITOR_WIN
            process.StartInfo.FileName = rhubarbPath;
            string command = "";
            command += "\"" + audioPath + "\" ";
            command += isDialog ? "--dialogFile \"" + dialogPath + "\" " : "";
            command += "--extendedShapes " + extendedMouthShapesArgument;
            process.StartInfo.Arguments = command;
#endif
#if UNITY_EDITOR_OSX
            process.StartInfo.FileName = "/bin/bash";
            string command = rhubarbPath + " ";
            command += audioPath + " ";
            command += isDialog ? "--dialogFile " + dialogPath + " " : "";
            command += "--extendedShapes " + extendedMouthShapesArgument;
            process.StartInfo.Arguments = "-c \" " + command + " \"";
#endif
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;

            try
            {
                process.Start();
                while (!process.StandardOutput.EndOfStream)
                {
                    string line = process.StandardOutput.ReadLine();
                    RhubarbKeyframe keyframe = new();
                    keyframe.Deserialize(line);
                    rhubarbTrack.keyframes.Add(keyframe);
                }

                process.WaitForExit();
                int exitCode = process.ExitCode;
                string errorOutput = process.StandardError.ReadToEnd();

                if (isDialog)
                {
                    File.Delete(dialogPath);
                }

                return (rhubarbTrack, exitCode, errorOutput);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError($"Error running Rhubarb: {ex.Message}");
                return (null, -1, ex.Message);
            }
            finally
            {
                process.Close();
            }
        }

        private static string ExtendedMouthShapeArgument(bool isG, bool isH, bool isX)
        {
            string arg = "";
            if (isG)
            {
                arg += "G";
            }
            if (isH)
            {
                arg += "H";
            }
            if (isX)
            {
                arg += "X";
            }
#if UNITY_EDITOR_WIN
            return arg.Length > 0 ? arg : "\"\"";
#endif
#if UNITY_EDITOR_OSX
            return arg.Length > 0 ? arg : "\'\'";
#endif
        }
    }
}