using System;
using System.Collections.Generic;
using Gameplay.Game.Other;
using Quantum;
using UnityEngine;
using Zenject;

namespace Gameplay.Game.Player
{
    public class SpawnParentedDirectionFXSystem : MonoBehaviour, IInitializable, IDisposable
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
            QuantumEvent.Subscribe<EventSpawnParentedDirectionPrefab>(this, OnSpawnParentedDirectionFX);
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

        private void OnSpawnParentedDirectionFX(EventSpawnParentedDirectionPrefab callback)
        {
            if (_view.EntityRef != callback.TargetEntity)
                return;

            var index = callback.PrefabRef.ToString();

            if (_spawnedObjects.ContainsKey(index))
            {
                DespawnPrefab(index);
            }

            var asset = UnityDB.FindAsset<PrefabContainerAsset>(callback.Prefab.Id);

            var fx = Instantiate(asset.Prefab,transform);

            if (!fx.TryGetComponent(out FxView attackFxView))
            {
                return;
            }

            var direction = callback.direction.ToUnityVector2();
            var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            var rotationAngle = Quaternion.AngleAxis(angle, Vector3.forward).eulerAngles;
            var rotation = Quaternion.Euler(rotationAngle);

            attackFxView.Initialize(asset.Settings.Offset.ToUnityVector2(), transform, rotation.eulerAngles);

            //attackFxView.Initialize(asset.Settings.Offset.ToUnityVector2(), transform,
            //    asset.Settings.Rotation.ToUnityVector3());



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