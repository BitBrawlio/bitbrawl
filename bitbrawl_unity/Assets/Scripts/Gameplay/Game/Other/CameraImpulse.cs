using Cinemachine;
using UnityEngine;
using Zenject;

namespace Gameplay.Game.Other
{
    [RequireComponent(typeof(CinemachineImpulseSource))]
    public class CameraImpulse : MonoBehaviour
    {
        [Min(1)]
        [SerializeField]
        private float _force;

        private CinemachineImpulseSource _cinemachineImpulse;

        public void Start()
        {
            _cinemachineImpulse = GetComponent<CinemachineImpulseSource>();

            if (Camera.main == null)
            {
                return;
            }

            var velocity = (Camera.main.transform.position - transform.position).normalized;

            velocity *= _force;

            _cinemachineImpulse.GenerateImpulseAt(transform.position, velocity);
        }
    }
}