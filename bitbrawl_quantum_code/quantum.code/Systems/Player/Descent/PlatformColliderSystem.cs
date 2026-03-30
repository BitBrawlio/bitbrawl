using System.Linq;
using Photon.Deterministic;

namespace Quantum.Systems
{
    public unsafe class PlatformColliderSystem : SystemMainThread, 
        ISignalOnTriggerEnter2D, 
        ISignalOnTriggerExit2D,
        ISignalOnRequestDescentEntity, 
        ISignalOnTrigger2D
    {
        private ComponentGetter<Filter> _filter;
        private ComponentGetter<DescentFilter> _descentFilter;
        private ComponentGetter<TriggerFilter> _triggerFilter;

        public override void OnInit(Frame f)
        {
            _filter = f.Unsafe.ComponentGetter<Filter>();
            _descentFilter = f.Unsafe.ComponentGetter<DescentFilter>();
            _triggerFilter = f.Unsafe.ComponentGetter<TriggerFilter>();
        }

        public void OnTriggerEnter2D(Frame f, TriggerInfo2D info)
        {
            if (info.IsStatic && info.StaticData.Tag == f.RuntimeConfig.DescentPlatformTriggerTag)
            {
                TriggerFilter result = default;

                if (_triggerFilter.TryGet(f, info.Entity, &result))
                {
                    if (result.Collider->Layer == GameplayUtilities.GetPlayerIgnoreLayerIndex(f, info.Entity))
                        return;
                    
                    var container = f.Unsafe.GetPointerSingleton<DescentCollisionContainer>();
                    var dict = f.ResolveDictionary(container->Players);

                    if (dict.ContainsKey(info.Entity))
                        return;

                    if (info.StaticData.ColliderIndex > f.Map.StaticColliders2D.Length - 1)
                        return;

                    var position = f.Map.StaticColliders2D[info.StaticData.ColliderIndex].Position;
                    var entityTransform = f.Get<Transform2D>(info.Entity);
                    var direction = (entityTransform.Position - position).Normalized;

                    var collideInfo = new CollideInfo
                    {
                        ColliderId = info.StaticData.ColliderIndex,
                        UpDirection = result.Rigidbody->Velocity.Y > FP._0, 
                        CollisionPoint = position,
                        WasCollision = false
                    };

                    if (TryGetPlatformCollidersInTrigger(f, info.StaticData, out var platformCollider))
                        collideInfo.LinkedColliderId = platformCollider.StaticData.ColliderIndex;

                    dict.Add(info.Entity, collideInfo);

                    // Jump from below
                    if (direction.Y < FP._0)
                    {
                        f.Unsafe.TryGetPointer<PhysicsCollider2D>(info.Entity, out var playerCollider);
                        playerCollider->Layer = GameplayUtilities.GetPlayerIgnoreLayerIndex(f, info.Entity);
                    }
                    else if (direction.Y > FP._0 && result.InputDirection->Value.Y < FP._0)
                    {
                        f.Unsafe.TryGetPointer<PhysicsCollider2D>(info.Entity, out var playerCollider);
                        playerCollider->Layer = GameplayUtilities.GetPlayerIgnoreLayerIndex(f, info.Entity);
                    }
                }
            }
            else if (info.IsStatic && info.StaticData.Tag == f.RuntimeConfig.InsidePlatformTag)
            {
                Filter result = default;
                if (_filter.TryGet(f, info.Entity, &result))
                {
                    foreach (var collider in f.Map.StaticColliders2D)
                    {
                        if (collider.StaticData.ColliderIndex == info.StaticData.ColliderIndex)
                        {
                            result.Transform->Position += (FPVector2.Up * (result.Collider->Shape.Box.Extents.Y / 2 - (result.Transform->Position.Y - collider.Position.Y)));
                            break;
                        }
                    }
                }
            }
        }

        private bool TryGetPlatformCollidersInTrigger(Frame f, StaticColliderData info,
            out MapStaticCollider2D outCollider)
        {
            var staticTrigger = f.Map.StaticColliders2D[info.ColliderIndex];
            var boundsTrigger = new FPBounds2(staticTrigger.Position, staticTrigger.BoxExtents);

            foreach (var collider in f.Map.StaticColliders2D)
            {
                var boundsCollider = new FPBounds2(collider.Position, collider.BoxExtents);
                if (boundsTrigger.Intersects(boundsCollider) &&
                    collider.StaticData.ColliderIndex != staticTrigger.StaticData.ColliderIndex)
                {
                    outCollider = collider;
                    return true;
                }
            }

            outCollider = default;
            return false;
        }

        public void OnTriggerExit2D(Frame f, ExitInfo2D info)
        {
            if (!f.Unsafe.TryGetPointerSingleton<DescentCollisionContainer>(out var container))
                return;

            var dict = f.ResolveDictionary(container->Players);
            var ignoreList = f.ResolveList(container->IgnorePlayers);

            ignoreList.Remove(info.Entity);

            foreach (var player in dict)
            {
                Filter result = default;

                if (_filter.TryGet(f, player.Key, &result))
                {
                    var staticTrigger = f.Map.StaticColliders2D[player.Value.LinkedColliderId];
                    var boundsTrigger = new FPBounds2(staticTrigger.Position, staticTrigger.BoxExtents);
                    var boundsPlayer = new FPBounds2(result.Transform->Position, result.Collider->Shape.Box.Extents);

                    if (!boundsPlayer.Intersects(boundsTrigger))
                    {
                        result.Collider->Layer = GameplayUtilities.GetPlayerLayerIndex(f, info.Entity);
                        dict.Remove(player.Key);
                    }
                }
            }
        }

        public override void Update(Frame f)
        {
            if (!f.Unsafe.TryGetPointerSingleton<DescentCollisionContainer>(out var container))
                return;

            var dict = f.ResolveDictionary(container->Players);
            var ignoreList = f.ResolveList(container->IgnorePlayers);

            foreach (var player in dict)
            {
                Filter result = default;

                if (_filter.TryGet(f, player.Key, &result))
                {
                    var staticLinkedTrigger = f.Map.StaticColliders2D[player.Value.LinkedColliderId];

                    var boundsLinkedTrigger =
                        new FPBounds2(staticLinkedTrigger.Position, staticLinkedTrigger.BoxExtents);
                    var boundsPlayer = new FPBounds2(result.Transform->Position, result.Collider->Shape.Box.Extents);

                    var linkedIntersection = boundsLinkedTrigger.Intersects(boundsPlayer);
                    var collideInfo = dict[player.Key];
                    if (linkedIntersection)
                    {
                        collideInfo.WasCollision = true;
                        dict[player.Key] = collideInfo;
                    }

                    if (((result.Body2D->Velocity.Y > FP._0 && collideInfo.WasCollision && !linkedIntersection) ||
                         (result.Body2D->Velocity.Y < FP._0 && collideInfo.WasCollision && !linkedIntersection)) &&
                        !ignoreList.Contains(result.Entity))
                    {
                        result.Collider->Layer = GameplayUtilities.GetPlayerLayerIndex(f, result.Entity);
                        ignoreList.Add(result.Entity);
                    }
                }
            }
        }

        public void OnRequestDescentEntity(Frame f, EntityRef entity)
        {
            if (f.Unsafe.TryGetPointerSingleton<DescentCollisionContainer>(out var container))
            {
                var dict = f.ResolveDictionary(container->Players);

                if (dict.ContainsKey(entity))
                {
                    DescentFilter result = default;

                    if (_descentFilter.TryGet(f, entity, &result))
                    {
                        var data = f.FindAsset<PlayerData>(result.Data->Value.Id).Jump;
                        result.Collider->Layer = GameplayUtilities.GetPlayerIgnoreLayerIndex(f, entity);
                        f.Signals.PerformSoundClip(data.Sfx.DescentJump, false);
                    }
                }
            }
        }

        public void OnTrigger2D(Frame f, TriggerInfo2D info)
        {
            if (info.IsStatic && info.StaticData.Tag == f.RuntimeConfig.InsidePlatformTag)
            {
                Filter result = default;
                if (_filter.TryGet(f, info.Entity, &result))
                {
                    foreach (var collider in f.Map.StaticColliders2D)
                    {
                        if (collider.StaticData.ColliderIndex == info.StaticData.ColliderIndex)
                        {
                            if (result.Transform->Position.Y > collider.Position.Y)
                            {
                                //result.Body2D->Velocity = result.Body2D->Velocity.Magnitude * FPVector2.Up;
                                result.Transform->Position = result.Transform->Position + (FPVector2.Up * f.DeltaTime);
                            }
                            else
                            {
                                //result.Body2D->Velocity = result.Body2D->Velocity.Magnitude * FPVector2.Down;
                                result.Transform->Position = result.Transform->Position + (FPVector2.Down * f.DeltaTime);
                            }
                            break;
                        }
                    }
                }
            }
        }

        public struct Filter
        {
            public EntityRef Entity;
            public Transform2D* Transform;
            public PhysicsCollider2D* Collider;
            public PhysicsBody2D* Body2D;
        }

        public struct DescentFilter
        {
            public EntityRef Entity;
            public PhysicsCollider2D* Collider;
            public PlayerInitData* Data;
        }

        public struct TriggerFilter
        {
            public EntityRef Entity;
            public PhysicsCollider2D* Collider;
            public InputDirection* InputDirection;
            public PhysicsBody2D* Rigidbody;
        }
    }
}