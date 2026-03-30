using System;
using Quantum;
using UnityEngine;
using Utilities.Extensions;

namespace Core.Manager
{
    public sealed class MapSelector : MonoBehaviour
    {
        public event Action<int> OnMapChange;
        public MapData ActiveMap => _activeMap;

        [SerializeField]
        private MapData _activeMap;

        [Header("Map Bounds")]
        [SerializeField]
        private Bounds _mapBounds; // Used by quantum

        private void Start()
        {
            QuantumEvent.Subscribe<EventMapChanged>(this, OnMapChanged);
        }

        private void OnDestroy()
        {
            QuantumEvent.UnsubscribeListener(this);
        }

        public void SetActiveMap(MapData activeMap, bool force = false)
        {
            SetActiveMap(activeMap != null ? activeMap.Asset.Settings.Guid : default, force);
        }

        private void OnMapChanged(EventMapChanged callback)
        {
            SetActiveMap(callback.NewMap.Id, true, callback.LevelIndex);
        }

        private void SetActiveMap(AssetGuid activeMapGuid, bool force = false, int randomMapIndex = 0)
        {
            var currentMap = _activeMap != null ? _activeMap.Asset.Settings.Guid : default;

            if (activeMapGuid == currentMap && force == false)
                return;

            var allMaps = GetComponentsInChildren<MapData>(true);
            MapData activeMap = null;

            foreach (var map in allMaps.Indexed())
            {
                if (map.item.Asset.Settings.Guid == activeMapGuid)
                {
                    map.item.gameObject.SetActive(true);
                    activeMap = map.item;
                    OnMapChange?.Invoke(randomMapIndex);
                }
                else
                {
                    map.item.gameObject.SetActive(false);
                }
            }

            _activeMap = activeMap;

            if (ReferenceEquals(activeMap, null))
            {
                return;
            }

            var mapRenderer = activeMap.GetComponentInChildren<Renderer>();

            if (!ReferenceEquals(mapRenderer, null))
                _mapBounds = mapRenderer.bounds;
        }
    }
}