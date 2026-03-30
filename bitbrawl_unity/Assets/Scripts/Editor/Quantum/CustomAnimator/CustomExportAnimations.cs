using System;
using System.Collections.Generic;
using Photon.Deterministic;
using QTA;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using AnimatorState = UnityEditor.Animations.AnimatorState;
using Quantum.Custom.Animator;
using CA = Quantum.Custom.Animator;
using Quantum;

public class CustomExportAnimations : MonoBehaviour
{
    public static void CreateAsset(CustomAnimatorGraphAsset dataAsset, AnimatorController controller)
    {
        if (!controller)
        {
            return;
        }

        if (!dataAsset)
        {
            return;
        }

        Debug.LogError(dataAsset.name);

        QuantumRunner.Init(); //make sure we can get debug calls from Quantum

        var weightTableResolution = (int) dataAsset.weight_table_resolution;
        var variableCount = controller.parameters.Length;

        var clips = new List<AnimationClip>();

        var quantumGraph = new CustomAnimatorGraph
        {
            Path = dataAsset.Settings.Path,
            Guid = dataAsset.Settings.Guid,
            variables = new AnimatorVariable[variableCount]
        };

        //Mecanim Parameters/Variables
        //make a dictionary of parameters by name for use when extracting conditions for transitions
        var parameterDic =
            new Dictionary<string, AnimatorControllerParameter>();

        for (var v = 0; v < variableCount; v++)
        {
            var parameter = controller.parameters[v];
            parameterDic.Add(parameter.name, parameter);

            var newVariable = new AnimatorVariable
            {
                name = parameter.name,
                index = v
            };

            switch (parameter.type)
            {
                case AnimatorControllerParameterType.Bool:
                    newVariable.type = AnimatorVariable.VariableType.Bool;
                    newVariable.defaultBool = parameter.defaultBool;
                    break;
                case AnimatorControllerParameterType.Float:
                    newVariable.type = AnimatorVariable.VariableType.FP;
                    newVariable.defaultFp = FP.FromFloat_UNSAFE(parameter.defaultFloat);
                    break;
                case AnimatorControllerParameterType.Int:
                    newVariable.type = AnimatorVariable.VariableType.Int;
                    newVariable.defaultInt = parameter.defaultInt;
                    break;
                case AnimatorControllerParameterType.Trigger:
                    newVariable.type = AnimatorVariable.VariableType.Trigger;
                    break;
            }

            quantumGraph.variables[v] = newVariable;
        }

        //Mecanim State Graph
        var layerCount = controller.layers.Length;
        quantumGraph.layers = new AnimatorLayer[layerCount];

        for (var l = 0; l < layerCount; l++)
        {
            var newLayer = new AnimatorLayer
            {
                name = controller.layers[l].name,
                id = l
            };

            //This process should get all of the state machines and their states.
            var stateList = new List<ChildAnimatorState>(controller.layers[l].stateMachine.states);
            
            GetStateCountFromStateMachines(controller.layers[l].stateMachine.stateMachines, stateList);

            Debug.LogError(controller.name);

            foreach (var asd in stateList)
            {
                Debug.LogError(asd.state.name);
            }

            newLayer.states = new CA.AnimatorState[stateList.Count + 1]; //additional element for the any state

            var stateDictionary =
                new Dictionary<AnimatorState, CA.AnimatorState>();

            // Gets each state from the different state machines

            for (var s = 0; s < stateList.Count; s++)
            {
                var state = stateList[s].state;

                var newState = new CA.AnimatorState
                {
                    name = state.name,
                    id = state.nameHash,
                    isDefault = controller.layers[l].stateMachine.defaultState == state,
                    speed = FP.FromFloat_UNSAFE(state.speed),
                };

                if (state.motion != null)
                {
                    var clip = state.motion as AnimationClip;

                    if (clip != null)
                    {
                        clips.Add(clip);

                        var newClip = new AnimatorClip
                        {
                            name = state.motion.name,
                            data = Extract(clip)
                        };

                        newState.motion = newClip;
                    }
                    else
                    {
                        var tree = state.motion as BlendTree;

                        if (tree != null)
                        {
                            var childCount = tree.children.Length;

                            var newBlendTree = new AnimatorBlendTree
                            {
                                name = state.motion.name,
                                motionCount = childCount,
                                motions = new AnimatorMotion[childCount],
                                positions = new FPVector2[childCount],
                                weights = new FP[childCount]
                            };

                            var parameterXName = tree.blendParameter;
                            var parameterYName = tree.blendParameterY;

                            for (var v = 0; v < variableCount; v++)
                            {
                                if (controller.parameters[v].name == parameterXName)
                                    newBlendTree.blendParameterIndex = v;
                                if (controller.parameters[v].name == parameterYName)
                                    newBlendTree.blendParameterIndexY = v;
                            }

                            for (var c = 0; c < childCount; c++)
                            {
                                var cMotion = tree.children[c];
                                var cClip = cMotion.motion as AnimationClip;
                                if (tree.blendType == BlendTreeType.Simple1D)
                                    newBlendTree.positions[c] =
                                        new FPVector2(FP.FromFloat_UNSAFE(cMotion.threshold), 0);
                                else
                                    newBlendTree.positions[c] = new FPVector2(FP.FromFloat_UNSAFE(cMotion.position.x),
                                        FP.FromFloat_UNSAFE(cMotion.position.y));

                                if (cClip == null)
                                {
                                    continue;
                                }

                                clips.Add(cClip);

                                var newClip = new AnimatorClip
                                {
                                    data = Extract(cClip)
                                };

                                newClip.name = newClip.clipName;
                                newBlendTree.motions[c] = newClip;
                            }

                            newBlendTree.CalculateWeightTable(weightTableResolution);

                            newState.motion = newBlendTree;
                        }
                    }
                }

                newLayer.states[s] = newState;

                stateDictionary.Add(state, newState);
            }

            //State Transitions
            //once the states have all been created
            //we'll hook up the transitions
            for (var s = 0; s < stateList.Count; s++)
            {
                var state = stateList[s].state;
                var newState = newLayer.states[s];

                // Finds and assigns the state asset
                if (AssignStateAsset(state.behaviours, out newState.StateAsset))
                {
                    Debug.Log(newState.name.ToString() + " - > " +newState.StateAsset.Id);
                    var stateA = UnityDB.FindAsset<PlayerAnimatorStateAsset>(newState.StateAsset.Id);
                    Debug.Log("stateA" + stateA.GetInstanceID());
                    if(stateA == null)
                    {
                        Debug.Log("stateA is null!");
                    }
                    stateA.animatorState = state;
                    EditorUtility.SetDirty(stateA);
                }
                else
                {
                    Debug.Log("No state found for:  " + newState.name);
                }

                var transitionCount = state.transitions.Length;

                newState.transitions = new CA.AnimatorTransition[transitionCount];

                for (var t = 0; t < transitionCount; t++)
                {
                    var transition = state.transitions[t];

                    var destinationState = transition.isExit
                        ? controller.layers[l].stateMachine.defaultState
                        : transition.destinationState;

                    if (!stateDictionary.ContainsKey(destinationState))
                        continue;

                    if (state.motion == null)
                    {
                        throw new Exception(
                            $"Baking '{dataAsset.name}' failed: Animation state '{state.name}' in controller '{controller.name}' (layer '{controller.layers[l].name}') requires a motion.");
                    }

                    if (destinationState.motion == null)
                    {
                        throw new Exception(
                            $"Baking '{dataAsset.name}' failed: Animation state '{destinationState.name}' in controller '{controller.name}' (layer '{controller.layers[l].name}') requires a motion.");
                    }

                    var newTransition = new CA.AnimatorTransition
                    {
                        index = t,
                        name = $"{state.name} to {destinationState.name}"
                    };

                    var transitionDuration = transition.duration.ToFP();
                    var transitionOffset = transition.offset.ToFP();

                    if (transition.hasFixedDuration == false)
                    {
                        transitionDuration *= state.motion.averageDuration.ToFP();
                        transitionOffset *= destinationState.motion.averageDuration.ToFP();
                    }

                    newTransition.duration = transitionDuration;
                    newTransition.offset = transitionOffset;
                    newTransition.hasExitTime = transition.hasExitTime;
                    newTransition.exitTime = FP.FromFloat_UNSAFE(transition.exitTime * state.motion.averageDuration);
                    newTransition.destinationStateId = stateDictionary[destinationState].id;
                    newTransition.destinationStateName = stateDictionary[destinationState].name;
                    newTransition.canTransitionToSelf = transition.canTransitionToSelf;

                    var conditionCount = transition.conditions.Length;
                    newTransition.conditions = new CA.AnimatorCondition[conditionCount];

                    for (var c = 0; c < conditionCount; c++)
                    {
                        var condition = state.transitions[t].conditions[c];

                        if (!parameterDic.ContainsKey(condition.parameter))
                            continue;

                        var parameter = parameterDic[condition.parameter];

                        var newCondition = new CA.AnimatorCondition
                        {
                            variableName = condition.parameter,
                            mode = (CA.AnimatorCondition.Modes) condition.mode
                        };

                        switch (parameter.type)
                        {
                            case AnimatorControllerParameterType.Float:
                                newCondition.thresholdFp = FP.FromFloat_UNSAFE(condition.threshold);
                                break;

                            case AnimatorControllerParameterType.Int:
                                newCondition.thresholdInt = Mathf.RoundToInt(condition.threshold);
                                break;
                        }

                        newTransition.conditions[c] = newCondition;
                    }

                    newState.transitions[t] = newTransition;
                }
            }

            //Create Any State
            var anyState = new CA.AnimatorState
            {
                name = "Any State"
            };

            anyState.id = anyState.name.GetHashCode();
            anyState.isAny = true; //important for this one

            var anyStateTransitions = controller.layers[l].stateMachine.anyStateTransitions;
            var anyStateTransitionCount = anyStateTransitions.Length;

            anyState.transitions = new CA.AnimatorTransition[anyStateTransitionCount];

            for (var t = 0; t < anyStateTransitionCount; t++)
            {
                var transition = anyStateTransitions[t];
                if (!stateDictionary.ContainsKey(transition.destinationState))
                    continue;

                var newTransition = new CA.AnimatorTransition
                {
                    index = t,
                    name = $"Any State to {transition.destinationState.name}",
                    duration = FP.FromFloat_UNSAFE(transition.duration),
                    hasExitTime = transition.hasExitTime,
                    exitTime = FP._1,
                    offset =
                        FP.FromFloat_UNSAFE(transition.offset * transition.destinationState.motion.averageDuration),
                    destinationStateId = stateDictionary[transition.destinationState].id,
                    destinationStateName = stateDictionary[transition.destinationState].name,
                    canTransitionToSelf = transition.canTransitionToSelf
                };

                var conditionCount = transition.conditions.Length;
                newTransition.conditions = new CA.AnimatorCondition[conditionCount];

                for (var c = 0; c < conditionCount; c++)
                {
                    var condition = anyStateTransitions[t].conditions[c];

                    if (!parameterDic.ContainsKey(condition.parameter))
                        continue;

                    var parameter = parameterDic[condition.parameter];

                    var newCondition = new CA.AnimatorCondition
                    {
                        variableName = condition.parameter,
                        mode = (CA.AnimatorCondition.Modes) condition.mode
                    };

                    switch (parameter.type)
                    {
                        case AnimatorControllerParameterType.Float:
                            newCondition.thresholdFp = FP.FromFloat_UNSAFE(condition.threshold);
                            break;

                        case AnimatorControllerParameterType.Int:
                            newCondition.thresholdInt = Mathf.RoundToInt(condition.threshold);
                            break;
                    }

                    newTransition.conditions[c] = newCondition;
                }

                anyState.transitions[t] = newTransition;
            }

            newLayer.states[stateList.Count] = anyState;

            quantumGraph.layers[l] = newLayer;
        }

        CustomAnimatorGraph.Serialize(quantumGraph);

        // Actually write the quantum asset onto the scriptable object.
        dataAsset.clips = clips;
        dataAsset.Settings = quantumGraph;
        dataAsset.controller = controller;

        EditorUtility.SetDirty(dataAsset);
    }

    private static bool AssignStateAsset(IEnumerable<StateMachineBehaviour> behaviours,
        out AssetRefPlayerAnimatorState stateAsset)
    {
        stateAsset = null;

        foreach (var b in behaviours)
        {
            if (b is not QTASBContainer container)
            {
                continue;
            }
            Debug.LogError("QTA " + container.GetInstanceID());
            stateAsset = new AssetRefPlayerAnimatorState() {Id = container._stateAsset.AssetObject.Guid};
            return true;
        }

        return false;
    }

    private static void GetStateCountFromStateMachines(IReadOnlyList<ChildAnimatorStateMachine> stateMachines,
        List<ChildAnimatorState> stateList)
    {
        foreach (var stateMachine in stateMachines)
        {
            stateList.AddRange(stateMachine.stateMachine.states);
            GetStateCountFromStateMachines(stateMachine.stateMachine.stateMachines, stateList);
        }
    }

    private static AnimatorData Extract(AnimationClip clip)
    {
        var animationData = new AnimatorData
        {
            clipName = clip.name
        };

        var curveBindings = AnimationUtility.GetCurveBindings(clip);
        var settings = AnimationUtility.GetAnimationClipSettings(clip);

        var usedTime = settings.stopTime - settings.startTime;

        animationData.frameRate = Mathf.RoundToInt(clip.frameRate);
        animationData.length = FP.FromFloat_UNSAFE(usedTime);
        animationData.frameCount = Mathf.RoundToInt(clip.frameRate * usedTime);
        animationData.frames = new AnimatorFrame[animationData.frameCount];
        animationData.looped = clip.isLooping && settings.loopTime;
        animationData.mirror = settings.mirror;

        //Read the curves of animation
        var frameCount = animationData.frameCount;
        var curveBindingsLength = curveBindings.Length;
        if (curveBindingsLength == 0) return animationData;

        AnimationCurve curveTx = null,
            curveTy = null,
            curveTz = null,
            curveRx = null,
            curveRy = null,
            curveRz = null,
            curveRw = null;

        for (var c = 0; c < curveBindingsLength; c++)
        {
            var propertyName = curveBindings[c].propertyName;

            if (propertyName == "m_LocalPosition.x" || propertyName == "RootT.x")
                curveTx = AnimationUtility.GetEditorCurve(clip, curveBindings[c]);
            if (propertyName == "m_LocalPosition.y" || propertyName == "RootT.y")
                curveTy = AnimationUtility.GetEditorCurve(clip, curveBindings[c]);
            if (propertyName == "m_LocalPosition.z" || propertyName == "RootT.z")
                curveTz = AnimationUtility.GetEditorCurve(clip, curveBindings[c]);

            if (propertyName == "m_LocalRotation.x" || propertyName == "RootQ.x")
                curveRx = AnimationUtility.GetEditorCurve(clip, curveBindings[c]);
            if (propertyName == "m_LocalRotation.y" || propertyName == "RootQ.y")
                curveRy = AnimationUtility.GetEditorCurve(clip, curveBindings[c]);
            if (propertyName == "m_LocalRotation.z" || propertyName == "RootQ.z")
                curveRz = AnimationUtility.GetEditorCurve(clip, curveBindings[c]);
            if (propertyName == "m_LocalRotation.w" || propertyName == "RootQ.w")
                curveRw = AnimationUtility.GetEditorCurve(clip, curveBindings[c]);
        }

        var hasPosition = curveTx != null && curveTy != null && curveTz != null;
        var hasRotation = curveRx != null && curveRy != null && curveRz != null && curveRw != null;

        if (!hasPosition) Debug.LogWarning("No movement data was found in the animation: " + clip.name);
        if (!hasRotation) Debug.LogWarning("No rotation data was found in the animation: " + clip.name);

        //The initial pose might not be the first frame and might not face forward
        //calculate the initial direction and create an offset Quaternion to apply to transforms;

        var startRotUq = Quaternion.identity;
        var startRot = FPQuaternion.Identity;

        if (hasRotation)
        {
            var sRotXEval = curveRx.Evaluate(settings.startTime);
            var sRotYEval = curveRy.Evaluate(settings.startTime);
            var sRotZEval = curveRz.Evaluate(settings.startTime);
            var sRotWEval = curveRw.Evaluate(settings.startTime);

            var sRotX = FP.FromFloat_UNSAFE(sRotXEval);
            var sRotY = FP.FromFloat_UNSAFE(sRotYEval);
            var sRotZ = FP.FromFloat_UNSAFE(sRotZEval);
            var sRotW = FP.FromFloat_UNSAFE(sRotWEval);

            startRotUq = new Quaternion(sRotXEval, sRotYEval, sRotZEval, sRotWEval);
            startRot = new FPQuaternion(sRotX, sRotY, sRotZ, sRotW);
        }

        var offsetRotUq = Quaternion.Inverse(startRotUq);
        var offsetRot = FPQuaternion.Inverse(startRot);

        Debug.Log(clip.name);

        for (var i = 0; i < frameCount; i++)
        {
            var frameData = new AnimatorFrame
            {
                id = i
            };

            var percent = i / (frameCount - 1f);

            if (frameCount == 1)
                percent = 1f;

            var frameTime = usedTime * percent;

            frameData.time = FP.FromFloat_UNSAFE(frameTime);
            var clipTIme = settings.startTime + percent * (settings.stopTime - settings.startTime);

            if (hasPosition)
            {
                var posX = FP.FromFloat_UNSAFE(i > 0
                    ? curveTx.Evaluate(clipTIme) - curveTx.Evaluate(settings.startTime)
                    : 0);

                var posY = FP.FromFloat_UNSAFE(i > 0
                    ? curveTy.Evaluate(clipTIme) - curveTy.Evaluate(settings.startTime)
                    : 0);

                var posZ = FP.FromFloat_UNSAFE(i > 0
                    ? curveTz.Evaluate(clipTIme) - curveTz.Evaluate(settings.startTime)
                    : 0);

                var newPosition = offsetRot * new FPVector3(posX, posY, posZ);

                if (settings.mirror)
                    newPosition.X = -newPosition.X;

                frameData.position = newPosition;
            }

            if (hasRotation)
            {
                var curveRxEval = curveRx.Evaluate(clipTIme);
                var curveRyEval = curveRy.Evaluate(clipTIme);
                var curveRzEval = curveRz.Evaluate(clipTIme);
                var curveRwEval = curveRw.Evaluate(clipTIme);
                var curveRotation =
                    offsetRotUq * new Quaternion(curveRxEval, curveRyEval, curveRzEval, curveRwEval);

                if (settings.mirror) //mirror the Y axis rotation
                {
                    var mirrorRotation = new Quaternion(curveRotation.x, -curveRotation.y, -curveRotation.z,
                        curveRotation.w);

                    if (Quaternion.Dot(curveRotation, mirrorRotation) < 0)
                    {
                        mirrorRotation = new Quaternion(-mirrorRotation.x, -mirrorRotation.y, -mirrorRotation.z,
                            -mirrorRotation.w);
                    }

                    curveRotation = mirrorRotation;
                }

                var rotX = FP.FromFloat_UNSAFE(curveRotation.x);
                var rotY = FP.FromFloat_UNSAFE(curveRotation.y);
                var rotZ = FP.FromFloat_UNSAFE(curveRotation.z);
                var rotW = FP.FromFloat_UNSAFE(curveRotation.w);

                var newRotation = new FPQuaternion(rotX, rotY, rotZ, rotW);
                frameData.rotation = FPQuaternion.Product(offsetRot, newRotation);

                var rotYAngle = curveRotation.eulerAngles.y * Mathf.Deg2Rad;

                while (rotYAngle < -Mathf.PI)
                    rotYAngle += Mathf.PI * 2;

                while (rotYAngle > Mathf.PI)
                    rotYAngle += -Mathf.PI * 2;

                frameData.rotationY = FP.FromFloat_UNSAFE(rotYAngle);
            }

            animationData.frames[i] = frameData;
        }

        return animationData;
    }
}