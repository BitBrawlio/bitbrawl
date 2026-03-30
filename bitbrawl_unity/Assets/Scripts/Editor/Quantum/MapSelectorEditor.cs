using System.Linq;
using Core.Manager;
using Quantum.Editor;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace OEditor
{
    [CustomEditor(typeof(MapSelector))]
    public class MapSelectorEditor : OdinEditor
    {
        private MapData[] _maps;
        private string[] _mapNames;

        protected override void OnEnable()
        {
            base.OnEnable();

            _maps = (target as MapSelector)?.GetComponentsInChildren<MapData>(true);

            if (_maps != null)
            {
                _mapNames = _maps.Select(t => t.gameObject.name).ToArray();
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            _maps = null;
            _mapNames = null;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            EditorGUI.BeginChangeCheck();

            var mapSelector = target as MapSelector;

            if (!ReferenceEquals(mapSelector, null))
            {
                var selectedIndex = System.Array.IndexOf(_maps, mapSelector.ActiveMap);
                var newMapIndex = EditorGUILayout.Popup("Active Map", selectedIndex, _mapNames);

                if (EditorGUI.EndChangeCheck())
                {
                    mapSelector.SetActiveMap(_maps[newMapIndex]);
                }
            }

            GUILayout.Space(20f);

            using (new EditorGUI.DisabledGroupScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                using (new QuantumEditorGUI.BackgroundColorScope(Color.green))
                {
                    if (GUILayout.Button("Bake All Maps", GUILayout.Height(EditorGUIUtility.singleLineHeight * 2)))
                    {
                        BakeAllMaps();
                    }
                }
            }
        }

        private void BakeAllMaps()
        {
            var mapSelector = target as MapSelector;

            if (ReferenceEquals(mapSelector, null))
            {
                return;
            }

            var maps = mapSelector.GetComponentsInChildren<MapData>(true);

            var lastActiveMap = mapSelector.ActiveMap;

            if (maps.Length > 0)
            {
                Undo.RecordObjects(maps, "Bake All Maps");
            }

            foreach (var map in maps)
            {
                mapSelector.SetActiveMap(map, true);

                MapDataBaker.BakeMapData(map, true);

                EditorUtility.SetDirty(map.Asset);
                AssetDatabase.Refresh();
                AssetDBGeneration.Generate();
            }

            mapSelector.SetActiveMap(lastActiveMap);
        }
    }
}