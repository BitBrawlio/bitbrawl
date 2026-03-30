using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Quantum;
using UnityEngine;
using Zenject;
using MoreMountains.Feedbacks;
using System.Collections;

namespace Gameplay.Game.Player
{
    public class PlayerCameraShakeSystem : MonoBehaviour, IInitializable, IDisposable
    {
        private EntityView _view;
        private MMFeedbacks _feedback;
        private GameObject _viewGameObject;
        private Vector3 _viewDefaultPosition;

        [SerializeField] float _shakeSpeed = 145.0f; 

        private IEnumerator _shakeCoroutine;

        [SerializeField] private bool _isShaking = false;

        [Inject]
        private void Construct(EntityView view)
        {
            _view = view;
            _viewGameObject = this.gameObject;
        }

        public void Initialize()
        {
            QuantumEvent.Subscribe<EventTakeDamage>(this, OnTakeDamage);
            //_feedback = FindObjectOfType<MMFeedbacks>();
            var mmfHits = GameObject.FindGameObjectsWithTag("MMFHit");
            foreach (GameObject mmfHit in mmfHits)
            {
                _feedback = mmfHit.GetComponent<MMFeedbacks>();
            }
            _viewDefaultPosition = _viewGameObject.transform.localPosition;
        }

        public void Dispose()
        {
            QuantumEvent.UnsubscribeListener(this);
        }

        void Update()
        {
            //Debug.Log(_isShaking);
            if(_isShaking)
            {
                if (UnityEngine.Random.Range(0, 2) == 0)
                {
                    float _shakeAmountX = 0.15f;
                    float _shakeAmountY = 0.15f;
                    _viewGameObject.transform.localPosition = new Vector3((_viewDefaultPosition.x + Mathf.Sin(Time.time * _shakeSpeed) * _shakeAmountX), (_viewDefaultPosition.y + Mathf.Sin(Time.time * _shakeSpeed) * _shakeAmountY), _viewDefaultPosition.z);
                }
                else
                {
                    float _shakeAmountX = -0.15f;
                    float _shakeAmountY = -0.15f;
                    _viewGameObject.transform.localPosition = new Vector3((_viewDefaultPosition.x + Mathf.Sin(Time.time * _shakeSpeed) * _shakeAmountX), (_viewDefaultPosition.y + Mathf.Sin(Time.time * _shakeSpeed) * _shakeAmountY), _viewDefaultPosition.z);
                }
            }
        }

        private void OnTakeDamage(EventTakeDamage callback)
        {
            if (callback.Entity != _view.EntityRef)
                return;
            _feedback.PlayFeedbacks();
            _isShaking = true;
            _shakeCoroutine = WaitAndEndShake(0.15f);
            if(_shakeCoroutine != null)
            {
                StopCoroutine(_shakeCoroutine);
            }
            StartCoroutine(_shakeCoroutine);
        }

        private IEnumerator WaitAndEndShake(float waitTime)
        {
            yield return new WaitForSeconds(waitTime);
             _viewGameObject.transform.localPosition = _viewDefaultPosition;
            _isShaking = false;
        }
    }
}