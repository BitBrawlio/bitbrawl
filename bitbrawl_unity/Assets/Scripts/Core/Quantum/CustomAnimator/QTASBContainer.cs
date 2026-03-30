using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace QTA
{
    public class QTASBContainer : StateMachineBehaviour
    {
#if UNITY_EDITOR
        public PlayerAnimatorStateAsset _stateAsset;

        [HideInInspector]
        public List<CustomAnimatorBehaviourAsset> _behaviourAssets = new();

        public Object _stateAssetDirectory;

        public void OnValidate()
        {
            if (!ReferenceEquals(_stateAsset, null))
            {
                if (ReferenceEquals(_stateAsset.animatorState, null))
                {
                    var path = AssetDatabase.GetAssetPath(this);
                    var objs = AssetDatabase.LoadAllAssetsAtPath(path);
                    foreach (var obj in objs)
                    {
                        if (obj is not UnityEditor.Animations.AnimatorState state)
                        {
                            continue;
                        }

                        foreach (var behaviour in state.behaviours)
                        {
                            if (behaviour != this)
                            {
                                continue;
                            }

                            _stateAsset.animatorState = state;
                            _stateAsset.stateBehaviours =
                                new List<CustomAnimatorBehaviourAsset>(_behaviourAssets.ToArray());
                            return;
                        }
                    }
                }
                else
                {
                    _stateAsset.stateBehaviours = new List<CustomAnimatorBehaviourAsset>(_behaviourAssets);

                    if (_stateAssetDirectory == null)
                    {
                        return;
                    }

                    var p = AssetDatabase.GetAssetPath(_stateAsset);
                    var folder = AssetDatabase.GetAssetPath(_stateAssetDirectory);

                    if (!p.Contains(folder))
                    {
                        AssetDatabase.MoveAsset(p, folder + "/" + _stateAsset.name + ".asset");
                        AssetDatabase.Refresh();
                    }
                }
            }
            else if (_stateAssetDirectory != null)
            {
                var objs = Selection.objects;
                var stateName = string.Empty;
                foreach (var obj in objs)
                {
                    if (obj is not UnityEditor.Animations.AnimatorState state)
                    {
                        continue;
                    }

                    stateName = state.name;
                    break;
                }

                if (string.IsNullOrEmpty(stateName))
                {
                    Debug.LogWarning("No state found.");
                    return;
                }

                var newState = CreateInstance<PlayerAnimatorStateAsset>();
                var path = AssetDatabase.GetAssetPath(_stateAssetDirectory);

                newState.name = stateName;

                AssetDatabase.CreateAsset(newState, path + "/" + newState.name + ".asset");

                AssetDatabase.Refresh();

                _stateAsset = newState;

                EditorUtility.SetDirty(this);

                AssetDatabase.Refresh();

                OnValidate();
            }
        }

        [ContextMenu("Validate")]
        private void Refresh()
        {
            OnValidate();
        }
#endif
    }
}