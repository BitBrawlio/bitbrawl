using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Quantum.Custom.Animator;
using System.Globalization;
using Quantum.Editor;
using Sirenix.OdinInspector.Editor;

[CustomEditor(typeof(CustomAnimatorGraphAsset))]
public class CustomAnimatorGraphAssetEditor : OdinEditor
{
    private CustomAnimatorGraphAsset _asset;
    private int _selectedBlend;
    private bool _showMovementData;

    private string[] _stateNameArray;
    private int _stateSelection;

    protected override void OnEnable()
    {
        base.OnEnable();

        _asset = (CustomAnimatorGraphAsset) target;

        SetStateName();
    }

    public override void OnInspectorGUI()
    {
        var graph = _asset.Settings;

        QuantumEditorGUI.Header("CustomAnimatorGraphAsset");

        if (GUILayout.Button("Import Mecanim Controller"))
        {
            Debug.LogError(_asset.controller.name);
            CustomExportAnimations.CreateAsset(_asset, (UnityEditor.Animations.AnimatorController) _asset.controller);

            EditorUtility.SetDirty(_asset);
            AssetDatabase.Refresh();

            SetStateName();
        }

        if (graph != null && graph.layers != null)
        {
            Quantum.CustomAnimatorGraph.Deserialize(graph);

            var layerCount = graph.layers.Length;

            if (layerCount > 0)
            {
                _stateSelection = EditorGUILayout.Popup("Current State", _stateSelection, _stateNameArray);

                GetLayerAndState(_stateSelection, out var layer, out var state);

                var stateCount = layer?.states.Length;

                if (stateCount > 0)
                {
                    if (state != null)
                    {
                        EditorGUILayout.BeginVertical("box");

                        EditorGUILayout.LabelField("State");
                        EditorGUILayout.LabelField(state.name);
                        EditorGUILayout.LabelField($"Is Default: {state.isDefault}");

                        if (state.motion != null)
                        {
                            EditorGUILayout.LabelField($"Is Blend Tree: {state.motion.isTree}");

                            if (!state.motion.isTree)
                            {
                                var motion = state.motion as AnimatorClip;
                                AnimationClipGui(motion);
                            }
                            else
                            {
                                if (state.motion is AnimatorBlendTree motion)
                                {
                                    var blends = new string[motion.motionCount];
                                    for (var b = 0; b < motion.motionCount; b++)
                                        blends[b] = motion.motions[b].name;
                                    _selectedBlend = SelectionField(blends, _selectedBlend, 2);
                                    var clip = motion.motions[_selectedBlend] as AnimatorClip;
                                    AnimationClipGui(clip);
                                }
                            }
                        }
                        else
                        {
                            EditorGUILayout.LabelField("No Motion Set");
                        }

                        EditorGUILayout.Space();
                        EditorGUILayout.LabelField("Transitions");

                        var transitionCount = state.transitions.Length;

                        for (var t = 0; t < transitionCount; t++)
                        {
                            EditorGUILayout.BeginVertical("Box");

                            var transition = state.transitions[t];

                            EditorGUILayout.LabelField($"{transition.index}. {transition.name}");
                            EditorGUILayout.LabelField($"Duration: {transition.duration.AsFloat} sec");
                            EditorGUILayout.LabelField($"Has Exit Time: {transition.hasExitTime}");
                            EditorGUILayout.LabelField($"Exit Time: {transition.exitTime.AsFloat} sec");
                            EditorGUILayout.LabelField(
                                $"Destination State (Hash): {transition.destinationStateName} ({transition.destinationStateId})");
                            EditorGUILayout.LabelField($"Offset: {transition.offset.AsFloat} sec");

                            var conditionCount = transition.conditions.Length;
                            for (var c = 0; c < conditionCount; c++)
                            {
                                EditorGUILayout.BeginVertical("Box");
                                var condition = transition.conditions[c];
                                var variable =
                                    graph.variables[graph.VariableIndex(condition.variableName)];

                                var conditionMode = "";

                                switch (condition.mode)
                                {
                                    case AnimatorCondition.Modes.Equals:
                                        conditionMode = "==";
                                        break;
                                    case AnimatorCondition.Modes.Greater:
                                        conditionMode = ">";
                                        break;
                                    case AnimatorCondition.Modes.If:
                                        conditionMode = "is true";
                                        break;
                                    case AnimatorCondition.Modes.IfNot:
                                        conditionMode = "is false";
                                        break;
                                    case AnimatorCondition.Modes.Less:
                                        conditionMode = "<";
                                        break;
                                    case AnimatorCondition.Modes.NotEqual:
                                        conditionMode = "!=";
                                        break;
                                }

                                var threshold = "";

                                switch (variable.type)
                                {
                                    case AnimatorVariable.VariableType.FP:
                                        threshold = condition.thresholdFp.AsFloat.ToString(CultureInfo
                                            .InvariantCulture);
                                        break;
                                    case AnimatorVariable.VariableType.Int:
                                        threshold = condition.thresholdInt.ToString();
                                        break;
                                }

                                EditorGUILayout.LabelField(
                                    $"\"{condition.variableName}\" - {conditionMode} - {threshold}");

                                EditorGUILayout.EndVertical();
                            }

                            EditorGUILayout.EndVertical();
                        }

                        EditorGUILayout.EndVertical();
                    }
                }
            }
        }

        QuantumEditorGUI.BeginBox();

        base.OnInspectorGUI();

        QuantumEditorGUI.EndBox();
    }


    private void GetLayerAndState(int stateSelection, out AnimatorLayer layer, out AnimatorState state)
    {
        layer = null;
        state = null;
        for (var i = 0; i < _asset.Settings.layers.Length; i++)
        {
            if (i < _asset.Settings.layers[i].states.Length)
            {
                layer = _asset.Settings.layers[i];
                state = layer.states[stateSelection];
                break;
            }
            else
            {
                stateSelection -= _asset.Settings.layers[i].states.Length;
            }
        }
    }

    private void AnimationClipGui(AnimatorClip clip)
    {
        EditorGUILayout.BeginVertical("box", GUILayout.Width(EditorGUIUtility.currentViewWidth - 20));
        EditorGUILayout.LabelField("Animator Clip");
        EditorGUILayout.LabelField($"Name: {clip.clipName}");
        EditorGUILayout.LabelField($"Length: {clip.data.length.AsFloat}");
        EditorGUILayout.LabelField($"Frame Rate: {clip.data.frameRate}");
        EditorGUILayout.LabelField($"Frame Count: {clip.data.frameCount}");
        EditorGUILayout.LabelField($"Looped: {clip.data.looped}");
        EditorGUILayout.LabelField($"Mirrored: {clip.data.mirror}");

        var frameCount = clip.data.frameCount;
        var positions = new Vector3[frameCount];
        var rotationsQ = new Quaternion[frameCount];
        var rotations = new Vector3[frameCount];
        var times = new float[frameCount];
        for (var f = 0; f < frameCount; f++)
        {
            var frame = clip.data.frames[f];
            var frameTime = frame.time.AsFloat;
            var position = frame.position;
            var rotation = frame.rotation;

            var pV3 = new Vector3(position.X.AsFloat, position.Y.AsFloat, position.Z.AsFloat);
            var rQ = new Quaternion(rotation.X.AsFloat, rotation.Y.AsFloat, rotation.Z.AsFloat,
                rotation.W.AsFloat);
            var rV3 = rQ.eulerAngles;

            positions[f] = pV3;
            rotationsQ[f] = rQ;
            rotations[f] = rV3;
            times[f] = frameTime;
        }

        EditorGUILayout.BeginVertical("box");

        EditorGUILayout.LabelField($"Delta Movement: {(positions[frameCount - 1] - positions[0]).ToString("F3")}");
        var deltaQ = Quaternion.FromToRotation(rotationsQ[0] * Vector3.forward,
            rotationsQ[frameCount - 1] * Vector3.forward);
        var deltaQv = deltaQ.eulerAngles;
        if (deltaQv.x > 180) deltaQv.x += -360;
        if (deltaQv.y > 180) deltaQv.y += -360;
        if (deltaQv.z > 180) deltaQv.z += -360;
        EditorGUILayout.LabelField($"Delta Rotation: {deltaQv.ToString("F3")}");

        EditorGUILayout.EndVertical();

        EditorGUILayout.BeginVertical("box");

        _showMovementData = EditorGUILayout.Foldout(_showMovementData, "Movement Data");

        if (_showMovementData)
        {
            EditorGUILayout.BeginHorizontal();

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField("Times", GUILayout.Width(75));

            for (var f = 0; f < frameCount; f++)
                EditorGUILayout.LabelField(times[f].ToString("F3"), GUILayout.Width(75));

            EditorGUILayout.EndVertical();

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField("Positions", GUILayout.Width(160));

            for (var f = 0; f < frameCount; f++)
                EditorGUILayout.LabelField(positions[f].ToString("F2"), GUILayout.Width(160));

            EditorGUILayout.EndVertical();

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField("Rotations", GUILayout.Width(160));

            for (var f = 0; f < frameCount; f++)
                EditorGUILayout.LabelField(rotations[f].ToString("F2"), GUILayout.Width(160));

            EditorGUILayout.EndVertical();
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndVertical();

        EditorGUILayout.EndVertical();
    }

    private static int SelectionField(IReadOnlyList<string> options, int selection, int xCount)
    {
        var libraryCount = options.Count;

        var yCount = Mathf.CeilToInt(libraryCount / (float) xCount);

        var calSize = EditorGUIUtility.currentViewWidth / xCount;

        EditorGUILayout.BeginVertical();
        for (var y = 0; y < yCount; y++)
        {
            EditorGUILayout.BeginHorizontal();

            for (var x = 0; x < xCount; x++)
            {
                var index = x + y * xCount;

                if (index >= libraryCount)
                {
                    continue;
                }

                if (index != selection)
                {
                    if (GUILayout.Button(options[index], GUILayout.Width(calSize)))
                        return index;
                }
                else
                {
                    EditorGUILayout.BeginHorizontal("box", GUILayout.Width(calSize));
                    EditorGUILayout.LabelField(options[index], GUILayout.Width(calSize));
                    EditorGUILayout.EndHorizontal();
                }
            }

            EditorGUILayout.EndHorizontal();
            GUILayout.Space(2);
        }

        EditorGUILayout.EndVertical();

        return selection;
    }

    private void SetStateName()
    {
        var s = new List<string>();

        if (_asset.Settings.layers != null)
        {
            foreach (var layers in _asset.Settings.layers)
            {
                foreach (var states in layers.states)
                {
                    if (_asset.Settings.layers.Length > 1)
                    {
                        s.Add(_asset.Settings.layers[0].name + "/" + states.name);
                    }
                    else
                    {
                        s.Add(states.name);
                    }
                }
            }
        }

        _stateNameArray = s.ToArray();
    }
}