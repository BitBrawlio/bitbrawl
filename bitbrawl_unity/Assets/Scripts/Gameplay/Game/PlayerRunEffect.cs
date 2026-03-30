using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Quantum;
using UnityEngine;
using Zenject;

namespace Gameplay.Game.Player
{
    public class PlayerRunEffect : MonoBehaviour, IInitializable, IDisposable
    {
        private EntityView _view;
        [SerializeField] private GameObject runVFX;

        public void Initialize()
        {
            QuantumEvent.Subscribe<EventOnPlayerselfRunStart>(this, PlayerselfRunStart);
            QuantumEvent.Subscribe<EventOnPlayerselfRunEnd>(this, PlayerselfRunEnd);
        }

        public void Dispose()
        {
            QuantumEvent.UnsubscribeListener(this);
        }

        [Inject]
        private void Construct(EntityView view)
        {
            _view = view;
        }

        void PlayerselfRunStart(EventOnPlayerselfRunStart callback)
        {
            if (callback.Entity != _view.EntityRef)
                return;

            runVFX.SetActive(true);
        }
        void PlayerselfRunEnd(EventOnPlayerselfRunEnd callback)
        {
            if (callback.Entity != _view.EntityRef)
                return;

            runVFX.SetActive(false);
        }
    }
}

