using System.IO;
using UnityEditor;
using UnityEngine.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using Gasimo.FaceToon.Mouth.Rhubarb;

namespace Gasimo.FaceToon.Mouth.Rhubarb.Editor
{
    public class RhubarbTimelineWindow : EditorWindow
    {
        private string _rhubarbPath;
        private const string rhubarbPathKey = "Rhubarb_RhubarbPath";

        public MouthPlayableTrack _timeline;
        private AudioClip _audioClip;
        private bool _isUseDialog;
        private string _dialogText;
        private bool _isExtendedMouthShapesFoldout;
        private bool _isMouthShapeG = true;
        private bool _isMouthShapeH = true;
        private bool _isMouthShapeX = true;

        public MouthLipSyncPlayableBehaviour _lipSyncBehaviour;
        public TimelineClip _originalClip;

        [MenuItem("Window/Sequencing/Rhubarb Timeline")]
        public static void OpenWindow()
        {
            GetWindow<RhubarbTimelineWindow>("Rhubarb Timeline");
        }

        public static void OpenWindow(MouthLipSyncPlayableBehaviour lipSyncBehaviour, TimelineClip originalClip, MouthPlayableTrack timeline)
        {
            RhubarbTimelineWindow window = GetWindow<RhubarbTimelineWindow>("Rhubarb Timeline");
            window.Initialize(lipSyncBehaviour, originalClip, timeline);
        }

        private void Initialize(MouthLipSyncPlayableBehaviour lipSyncBehaviour, TimelineClip originalClip, MouthPlayableTrack timeline)
        {
            _lipSyncBehaviour = lipSyncBehaviour;
            _originalClip = originalClip;
            _timeline = timeline;
            _audioClip = lipSyncBehaviour.AudioClip;
        }

        private void OnEnable()
        {
            _rhubarbPath = EditorPrefs.GetString(rhubarbPathKey);
        }

        private void OnDisable()
        {
            EditorPrefs.SetString(rhubarbPathKey, _rhubarbPath);
        }

        private void OnGUI()
        {
            if (IsRhubarbPathValid())
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Rhubarb Path", _rhubarbPath);

                if (GUILayout.Button("Edit", GUILayout.Width(50)))
                {
                    _rhubarbPath = null;
                    LocateRhubarb();
                }

                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Separator();

                EditorGUILayout.ObjectField("Timeline", _timeline, typeof(PlayableDirector), true);

                EditorGUILayout.Separator();

                _audioClip = (AudioClip)EditorGUILayout.ObjectField("Audio Clip", _audioClip, typeof(AudioClip), false);

                _isUseDialog = EditorGUILayout.Toggle("Use Dialog", _isUseDialog);
                if (_isUseDialog)
                {
                    EditorGUI.indentLevel++;
                    _dialogText = EditorGUILayout.TextField("Dialog Text", _dialogText);
                    EditorGUI.indentLevel--;
                }

                _isExtendedMouthShapesFoldout = EditorGUILayout.Foldout(_isExtendedMouthShapesFoldout, "Extended Mouth Shapes");
                if (_isExtendedMouthShapesFoldout)
                {
                    EditorGUI.indentLevel++;
                    _isMouthShapeG = EditorGUILayout.Toggle("G", _isMouthShapeG);
                    _isMouthShapeH = EditorGUILayout.Toggle("H", _isMouthShapeH);
                    _isMouthShapeX = EditorGUILayout.Toggle("X", _isMouthShapeX);
                    EditorGUI.indentLevel--;
                }

                EditorGUILayout.Separator();

                EditorGUI.BeginDisabledGroup(_timeline == null || _audioClip == null);
                if (GUILayout.Button("Generate"))
                {
                    if (_audioClip != null && !IsAudioClipWavOrOgg())
                    {
                        EditorUtility.DisplayDialog("Error", "Rhubarb currently only supports .wav and .ogg files", "OK");
                        _audioClip = null;
                    }
                    else
                    {
                        Generate();
                    }
                }

                EditorGUI.EndDisabledGroup();
            }
            else
            {
                if (GUILayout.Button("Locate Rhubarb"))
                {
                    LocateRhubarb();
                }
            }
        }

        private bool IsAudioClipWavOrOgg()
        {
            string audioPath = AssetDatabase.GetAssetPath(_audioClip).ToLower();
            return audioPath.EndsWith(".wav") || audioPath.EndsWith(".ogg");
        }

        private void LocateRhubarb()
        {
#if UNITY_EDITOR_WIN
            _rhubarbPath = EditorUtility.OpenFilePanel("Open Rhubarb exe", "", "exe");
#endif
#if UNITY_EDITOR_OSX
            _rhubarbPath = EditorUtility.OpenFilePanel("Open Rhubarb", "", "");
#endif
        }

        private bool IsRhubarbPathValid()
        {
            return RhubarbEditorProcess.IsValid(_rhubarbPath);
        }

        private void Generate()
        {
            Undo.RecordObject(_timeline, "Generated Lipsync");

            CreateRhubarb();

            Undo.PerformRedo();
        }

        private void CreateRhubarb()
        {
            Debug.Log("Creating Rhubarb");

            if(_originalClip == null)
            {
                Debug.LogError("Original clip is null");
                return;
            }

            MouthPlayableTrack track = _timeline;

            if (track == null)
            {
                Debug.LogError("Original clip's parent track is not a MouthPlayableTrack");
                return;
            }

            string audioPath = Path.Combine(Directory.GetCurrentDirectory(), AssetDatabase.GetAssetPath(_audioClip));
            var result = RhubarbEditorProcess.Auto(_rhubarbPath, audioPath, _isUseDialog ? _dialogText : null, _isMouthShapeG, _isMouthShapeH, _isMouthShapeX);

            RhubarbTrack rhubarbTrack = result.Item1;

            if (result.Item2 != 0)
            {
                EditorUtility.DisplayDialog("Rhubarb Lipsync Error Occurred", result.Item3, "OK");
                return;
            }

            // Remove the original MouthLipSyncClip
            track.DeleteClip(_originalClip);

            // Create new MouthShapeClips
            for (int i = 0; i < rhubarbTrack.keyframes.Count - 1; i++)
            {
                RhubarbKeyframe keyframe = rhubarbTrack.keyframes[i];
                RhubarbKeyframe nextKeyframe = rhubarbTrack.keyframes[i + 1];

                TimelineClip clip = track.CreateClip<MouthShapeClip>();

                Debug.Log("Phoneme: " + keyframe.phoneme);

                clip.start = _originalClip.start + Rhubarb.FrameToTime(keyframe.frame);
                clip.duration = Rhubarb.FrameToTime(nextKeyframe.frame - keyframe.frame);
                ((MouthShapeClip)clip.asset).templateOverride.MouthShape = keyframe.phoneme;
            }

            EditorUtility.SetDirty(_timeline.timelineAsset);
        }
    }
}