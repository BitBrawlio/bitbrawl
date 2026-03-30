using System;
using System.Collections.Generic;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace QTA.Editor
{
    [CustomEditor(typeof(QTASBContainer))]
    public class QTASBEditor : OdinEditor
    {
        private PlayerSampleAnimatorStateAssetEditor _e;
        private bool _showE = true;
        private bool _showEHeader = true;

        private ReorderableList _behaviourList;

        private void OnDestroy()
        {
            DestroyImmediate(_e);
            _behaviourList = null;
        }

        protected override void OnEnable()
        {
            var t = target as QTASBContainer;
            _behaviourList = null;
        }

        private void DrawListItems(Rect rect, int index, bool isActive, bool isFocused)
        {
            try
            {
                var t = target as QTASBContainer;
                var temp = (PlayerAnimatorBehaviourAsset)EditorGUI.ObjectField(rect,
                    t._behaviourAssets[index], typeof(PlayerAnimatorBehaviourAsset), false);

                //if (!t._behaviourAssets[index].Equals(temp))
                //{
                //    t._behaviourAssets[index] = temp;
                //    OnChange(_behaviourList);
                //}
            }
            catch
            {
                // ignored
            }
        }

        private void DrawHeader(Rect rect)
        {
            if (target is not QTASBContainer t || ReferenceEquals(t._stateAsset, null))
            {
                EditorGUI.LabelField(rect, "NA");
                return;
            }

            rect.width *= 0.25f;
            EditorGUI.LabelField(rect, "Behaviours");

            rect.x += rect.width;
            rect.width *= 3;

            CustomAnimatorBehaviourAsset caba = null;

            caba = (CustomAnimatorBehaviourAsset) EditorGUI.ObjectField(rect, "Add Behaviour", caba,
                typeof(CustomAnimatorBehaviourAsset), false);

            if (caba == null)
            {
                return;
            }

            t._behaviourAssets.Add(caba);
            OnChange(_behaviourList);
        }


        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            var t = target as QTASBContainer;
            if (t == null || t._stateAsset == null)
                return;

            for (var i = 0; t._stateAsset.stateBehaviours != null && i < t._stateAsset.stateBehaviours.Count; i++)
            {
                EditorGUILayout.ObjectField(t._stateAsset.stateBehaviours[i], typeof(PlayerAnimatorStateAsset), false);
            }

            _showE = EditorGUILayout.Foldout(_showE, "Show State Asset", true);

            if (_showE)
            {
                if (_e == null && t._stateAsset != null)
                {
                    _e = CreateEditor(t._stateAsset) as PlayerSampleAnimatorStateAssetEditor;
                }

                if (_e != null)
                {
                    EditorGUI.indentLevel++;
                    EditorGUILayout.BeginHorizontal();
                    _showEHeader = EditorGUILayout.Foldout(_showEHeader, "Show " + _e.target.name + " Header", true);
                    if (_showEHeader)
                        _e.DrawHeader();
                    EditorGUILayout.EndHorizontal();
                    _e.OnInspectorGUI();
                    EditorGUI.indentLevel--;
                }
            }

            if (_behaviourList == null)
            {
                _behaviourList = new ReorderableList(t._behaviourAssets, typeof(PlayerAnimatorBehaviourAsset))
                {
                    drawHeaderCallback = DrawHeader,
                    drawElementCallback = DrawListItems
                };

                _behaviourList.onChangedCallback += OnChange;
                _behaviourList.onAddDropdownCallback = AddItemD;
            }
            else
            {
                _behaviourList.DoLayoutList();
            }
        }

        private void OnChange(ReorderableList list)
        {
            var t = target as QTASBContainer;

            if (t._stateAsset == null)
                return;

            t._stateAsset.stateBehaviours = new List<CustomAnimatorBehaviourAsset>(t._behaviourAssets);
            t._stateAsset.Settings.Behaviours = new List<Quantum.AssetRefCustomAnimatorBehaviour>();

            foreach (var behaviour in t._stateAsset.stateBehaviours)
            {
                t._stateAsset.Settings.Behaviours.Add(new Quantum.AssetRefCustomAnimatorBehaviour()
                    {Id = behaviour.AssetObject.Guid});
            }


            //t._stateAsset.OnValidate();
            t.OnValidate();
            EditorUtility.SetDirty(t._stateAsset);
        }

        private void TestAdd(ReorderableList list)
        {
            for (var i = 0; i < Selection.objects.Length; i++)
                Debug.Log(Selection.objects[i].name);
        }

        private static IEnumerable<Type> GetAllDerivedTypes(AppDomain aAppDomain, Type aType)
        {
            var result = new List<Type>();
            var assemblies = aAppDomain.GetAssemblies();

            foreach (var assembly in assemblies)
            {
                var types = assembly.GetTypes();
                foreach (var type in types)
                {
                    if (type.IsSubclassOf(aType))
                        result.Add(type);
                }
            }

            return result.ToArray();
        }

        private void AddItemD(Rect buttonRect, ReorderableList list)
        {
            var t = target as QTASBContainer;

            if (t._stateAsset == null)
                return;

            var menu = new GenericMenu();

            var possible = GetAllDerivedTypes(AppDomain.CurrentDomain, typeof(PlayerAnimatorBehaviourAsset));

            foreach (var p in possible)
            {
                if (p.IsAbstract)
                    continue;

                menu.AddItem(new GUIContent(p.Name), false, AddBehaviour, p);
            }

            menu.ShowAsContext();
        }

        private void AddBehaviour(object obj)
        {
            var t = target as QTASBContainer;
            if (t._stateAsset == null)
                return;

            var type = (Type) obj;
            Debug.Log(type);

            var newType = CreateInstance(type);

            var path = AssetDatabase.GetAssetPath(t._stateAsset).Replace(".asset", "") + "_" + type.Name + ".asset";
            path = AssetDatabase.GenerateUniqueAssetPath(path);
            AssetDatabase.CreateAsset(newType, path);
            AssetDatabase.Refresh();

            t._behaviourAssets.Add((CustomAnimatorBehaviourAsset) newType);

            EditorUtility.SetDirty(t);

            t.OnValidate();
        }

        private void AddItem(ReorderableList list)
        {
            var t = target as QTASBContainer;

            t._behaviourAssets.Add(null);

            t.OnValidate();
        }
    }
}