using System;
using Quantum;
using UnityEngine;
using Zenject;

namespace Gameplay.Game.Player
{
    public class PlayerFlipSystem : MonoBehaviour, IInitializable, IDisposable
    {
        private EntityView _view;

        [Inject]
        private void Construct(EntityView view)
        {
            _view = view;
        }

        public void Initialize()
        {
            QuantumCallback.Subscribe<CallbackUpdateView>(this, UpdateView);
        }

        public void Dispose()
        {
            QuantumCallback.UnsubscribeListener(this);
        }

        private void UpdateView(CallbackUpdateView callback)
        {
            var f = callback.Game.Frames.Predicted;
            var filter = f.Filter<FlipDirection>();

            while (filter.Next(out var entity, out var link))

                if (_view.EntityRef == entity)
                    transform.localScale = new Vector2(link.IsFaceRight ? 1 : -1, 1);
        }
    }
}