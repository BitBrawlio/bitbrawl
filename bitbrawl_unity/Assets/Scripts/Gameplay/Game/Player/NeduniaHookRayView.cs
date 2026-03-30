using Photon.Deterministic;
using Quantum;
using UnityEngine;

namespace Gameplay.Game.Player
{
    public class NeduniaHookRayView : MonoBehaviour
    {
        [SerializeField]
        private EntityView _entityView;

        [SerializeField] 
        private Transform[] _rays;

        void Start()
        {
            QuantumCallback.Subscribe<CallbackUpdateView>(this, UpdateView);
        }

        private void OnDestroy()
        {
            QuantumCallback.UnsubscribeListener(this);
        }

        private unsafe void UpdateView(CallbackUpdateView callback)
        {
            var f = callback.Game.Frames.Predicted;

            var filter = f.Filter<NeduniaHookRay>();

            while (filter.Next(out var entity, out var hookRay))
            {
                if(entity != _entityView.EntityRef)
                    continue;

                if (f.Unsafe.TryGetPointer<NeduniaHook>(hookRay.HookEntity, out var hook) &&
                    f.Unsafe.TryGetPointer<Transform2D>(hookRay.HookEntity, out var hookTransform))
                {
                    var distance = FPVector2.Distance(hook->StartPosition, hookTransform->Position);

                    var scaleValue = (distance / hookRay.RayDistance).AsFloat;

                    foreach (var ray in _rays)
                    {
                        var localScale = ray.localScale;
                        localScale = new Vector3(scaleValue, localScale.y,localScale.z);
                        ray.localScale = localScale;
                    }
                } 
            }
        }
    }
}

