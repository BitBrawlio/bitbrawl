using System;
using System.Collections.Generic;
using Gameplay.Game.Other;
using Quantum;
using UnityEngine;
using Zenject;

namespace Gameplay.Game.Player
{
    public class SpawnParentedFXSystem : MonoBehaviour, IInitializable, IDisposable
    {
        private EntityView _view;

        private Dictionary<string, GameObject> _spawnedObjects;

        [Inject]
        private void Construct(EntityView view)
        {
            _view = view;
        }

        public void Initialize()
        {
            _spawnedObjects = new Dictionary<string, GameObject>();
            QuantumEvent.Subscribe<EventSpawnParentedPrefab>(this, OnSpawnParentedFX);
            QuantumEvent.Subscribe<EventDespawnPrefab>(this, OnDespawnPrefab);
        }

        private void OnDespawnPrefab(EventDespawnPrefab callback)
        {
            var index = callback.PrefabRef.ToString();

            DespawnPrefab(index);
        }

        public void Dispose()
        {
            _spawnedObjects = null;
            QuantumEvent.UnsubscribeListener(this);
        }

        private void OnSpawnParentedFX(EventSpawnParentedPrefab callback)
        {
            if (_view.EntityRef != callback.TargetEntity)
                return;
            
            var index = callback.PrefabRef.ToString();
            
            if (_spawnedObjects.ContainsKey(index))
            {
                DespawnPrefab(index);
            }
            
            var asset = UnityDB.FindAsset<PrefabContainerAsset>(callback.Prefab.Id);
            
            var fx = Instantiate(asset.Prefab);
            
            if (!fx.TryGetComponent(out FxView attackFxView))
            {
                return;
            }
            
            attackFxView.Initialize(asset.Settings.Offset.ToUnityVector2(), transform,
                asset.Settings.Rotation.ToUnityVector3());
            
            _spawnedObjects.Add(index, fx);
        }

        private void DespawnPrefab(string index)
        {
            if (!_spawnedObjects.TryGetValue(index, out var objectToDespawn))
            {
                return;
            }

            Destroy(objectToDespawn);

            _spawnedObjects.Remove(index);
        }
    }
}