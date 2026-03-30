using UnityEngine;

namespace Gameplay.Game.Other
{
    public class FxView : MonoBehaviour
    {
        [SerializeField]
        private bool _clockwise;

        private ParticleSystem _particleSystem;

        private void Awake()
        {
            _particleSystem = GetComponent<ParticleSystem>();
        }

        public void Initialize(Vector2 offset, Transform parent, Vector3 rotation)
        {
            if (parent != null)
            {
                transform.SetParent(parent);
                transform.position = parent.TransformPoint(offset);
            }

            transform.localRotation = Quaternion.Euler(rotation);
            transform.localScale = _clockwise ? new Vector3(-1, 1, 1) : Vector3.one;

            if (_particleSystem != null)
            {
                _particleSystem.Play(true);
            }
        }

        public void Initialize()
        {
            if (_particleSystem != null)
            {
                _particleSystem.Play(true);
            }
        }
    }
}