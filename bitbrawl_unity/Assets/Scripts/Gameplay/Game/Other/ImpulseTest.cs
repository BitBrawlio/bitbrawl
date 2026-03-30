using System;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

namespace Gameplay.Game.Other
{
    [RequireComponent(typeof(CinemachineImpulseSource))]
    public class ImpulseTest : SerializedMonoBehaviour
    {
        [Min(1)]
        [SerializeField]
        private float _force;

        [SerializeField]
        [Min(0)]
        private float _impulseRepeatRate;

        private CinemachineImpulseSource _cinemachineImpulse;

        [OdinSerialize]
        [ReadOnly]
        private Vector3 Velocity { get; set; }

        public void Start()
        {
            _cinemachineImpulse = GetComponent<CinemachineImpulseSource>();
            GenerateImpulse().Forget();
        }

        private async UniTaskVoid GenerateImpulse()
        {
            while (true)
            {
                if (_impulseRepeatRate <= 0)
                {
                    await UniTask.NextFrame();

                    continue;
                }

                if (Camera.main != null)
                {
                    Velocity = (Camera.main.transform.position - transform.position).normalized;
                }

                Velocity *= _force;

                _cinemachineImpulse.GenerateImpulseAt(transform.position, Velocity);

                await UniTask.Delay(TimeSpan.FromSeconds(_impulseRepeatRate));
            }
        }
    }
}