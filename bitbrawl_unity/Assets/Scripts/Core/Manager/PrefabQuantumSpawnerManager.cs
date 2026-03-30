using System;
using System.Collections.Generic;
using Gameplay.Game.Other;
using Photon.Deterministic;
using Quantum;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

public class PrefabQuantumSpawnerManager : IInitializable, IDisposable
{
    private Dictionary<string, GameObject> _spawnedObjects;

    public void Dispose()
    {
        _spawnedObjects = null;
        QuantumEvent.UnsubscribeListener(this);
    }

    public void Initialize()
    {
        _spawnedObjects = new Dictionary<string, GameObject>();
        QuantumEvent.Subscribe<EventSpawnPrefab>(this, OnSpawnPrefab);
        QuantumEvent.Subscribe<EventSpawnPrefabSynced>(this, OnSpawnPrefabSync);
        QuantumEvent.Subscribe<EventDespawnPrefab>(this, OnDespawnPrefab);
        QuantumEvent.Subscribe<EventSpawnPrefabInsideBounds>(this, OnSpawnPrefabInsideRect);
    }

    private void OnDespawnPrefab(EventDespawnPrefab callback)
    {
        var index = callback.PrefabRef.ToString();

        if (_spawnedObjects.TryGetValue(index, out var objectToDespawn))
        {
            Object.Destroy(objectToDespawn);

            _spawnedObjects.Remove(index);
        }
    }

    private void OnSpawnPrefabInsideRect(EventSpawnPrefabInsideBounds callback)
    {
        var data = UnityDB.FindAsset<PrefabContainerAsset>(callback.Prefab.Id);

        var bounds = new Bounds(callback.MapBounds.Center.ToUnityVector3(),
            callback.MapBounds.Extents.ToUnityVector3() * 2);
        var closestPoint = bounds.ClosestPoint(callback.Position.ToUnityVector3());

        SpawnPrefab(callback.PrefabRef, data, new FPVector2((int) closestPoint.x, (int) closestPoint.y),
            data.Settings.Rotation.ToUnityVector3());
    }

    private void OnSpawnPrefabSync(EventSpawnPrefabSynced callback)
    {
        var data = UnityDB.FindAsset<PrefabContainerAsset>(callback.Prefab.Id);
        SpawnPrefab(callback.PrefabRef, data, callback.Position, data.Settings.Rotation.ToUnityVector3());
    }

    private void OnSpawnPrefab(EventSpawnPrefab callback)
    {
        var data = UnityDB.FindAsset<PrefabContainerAsset>(callback.Prefab.Id);

        if (callback.direction != FPVector2.Zero)
        {
            SpawnPrefabWithDirection(callback.PrefabRef, callback.Position, data,
                callback.direction.ToUnityVector2());
        }
        else
        {
            SpawnPrefab(callback.PrefabRef, data, callback.Position, data.Settings.Rotation.ToUnityVector3());
        }
    }

    private void SpawnPrefab(EntityRef fxRef, PrefabContainerAsset data, FPVector2 targetPosition, Vector3 rot)
    {
        var index = fxRef.ToString();

        if (_spawnedObjects.ContainsKey(index))
        {
            return;
        }

        var position = (targetPosition + data.Settings.Offset).ToUnityVector2();
        var rotation = Quaternion.Euler(rot);

        var fx = Object.Instantiate(data.Prefab, position, rotation);

        var fxView = fx.GetComponent<FxView>();

        if (fxView != null)
        {
            fxView.Initialize();
        }

        _spawnedObjects.Add(index, fx);
    }

    private void SpawnPrefabWithDirection(EntityRef fxRef, FPVector2 position, PrefabContainerAsset data,
        Vector2 direction)
    {
        var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        var rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        SpawnPrefab(fxRef, data, position, rotation.eulerAngles);
    }
}