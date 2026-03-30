using System;
using Photon.Deterministic;
using Quantum.Collections;
using Quantum.Systems.Logger;

namespace Quantum
{
    [Serializable]
    public class AttackFXTrigger : PlayerAnimatorBehaviour
    {
        public AssetRefPrefabContainer[] Assets;

        public override unsafe void OnEnter(Frame frame, EntityRef fighterRef, CustomAnimator* animator, Transform2D* transform)
        {
            frame.Add(fighterRef, new SpawnedParentedPrefabs
            {
                Prefabs = frame.AllocateList<AssetRefPrefabContainer>()
            });
        }

        public override unsafe bool OnUpdate(Frame frame, EntityRef fighterRef, CustomAnimator* animator, Transform2D* transform)
        {
            if (Assets.Length == 0 || Assets == null)
            {
                frame.LogWarning($"Check asset for anim {CustomAnimator.GetCurrentState(frame, animator).name}");
            }

            if (!frame.Unsafe.TryGetPointer<SpawnedParentedPrefabs>(fighterRef, out var parentedPrefabs))
            {
                return true;
            }

            var asset = GetAssetByTime(frame, CustomAnimator.GetActiveWorldTime(frame, animator), parentedPrefabs->Prefabs);

            if (asset != null)
            {
                var triggeredList = frame.ResolveList(parentedPrefabs->Prefabs);

                var vfxEntity = frame.Create();

                frame.Add(vfxEntity, new SpawnParentedPrefab
                {
                    PrefabContainer = asset,
                    Owner = fighterRef,
                    PrefabRef = vfxEntity
                });

                frame.Signals.SpawnPrefab(vfxEntity);

                triggeredList.Add(asset);
            }
            else
            {
                return true;
            }

            return false;
        }

        public override unsafe void OnExit(Frame frame, EntityRef fighterRef, CustomAnimator* animator, Transform2D* transform)
        {
            var filter = frame.Filter<SpawnParentedPrefab>();

            if (frame.Unsafe.TryGetPointer<SpawnedParentedPrefabs>(fighterRef, out var prefabs))
            {
                frame.Remove<SpawnedParentedPrefabs>(fighterRef);
            }

            while (filter.NextUnsafe(out var prefabEntity, out var parentedPrefab))
            {
                if (parentedPrefab->Owner != fighterRef)
                {
                    continue;
                }

                if (frame.Has<PrefabLifetime>(prefabEntity))
                {
                    frame.Signals.DespawnParentedPrefab(fighterRef);
                }
            }
        }

        private AssetRefPrefabContainer GetAssetByTime(Frame f, FP time, QListPtr<AssetRefPrefabContainer> prefabs)
        {
            foreach (var assetRefPrefabContainer in Assets)
            {
                var list = f.ResolveList(prefabs);

                if (list.IndexOf(assetRefPrefabContainer) >= 0)
                {
                    continue;
                }

                var asset = f.FindAsset<PrefabContainer>(assetRefPrefabContainer.Id);

                if (time >= asset.Delay)
                {
                    return assetRefPrefabContainer;
                }
            }

            return null;
        }
    }
}