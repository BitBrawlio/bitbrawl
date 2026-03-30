using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Quantum;
using UnityEngine;
using Zenject;

namespace Gameplay.Game.Player
{
    public class PlayerBlinkFxSystem : MonoBehaviour, IInitializable, IDisposable
    {
        private EntityView _view;
        private Renderer _renderer;

        private int _fillColorId;
        private int _fillPhaseId;

        private CancellationTokenSource _cts;

        public GameObject heavyAttackVFX;
        public GameObject lightAttackVFX;

        bool isActiveBefore;

        private void Update()
        {
            if (isActiveBefore != _renderer.enabled)
            {
                isActiveBefore = _renderer.enabled;
            }
            if (_view != null)
            {
                Frame f = QuantumRunner.Default.Game.Frames.Verified;
                _renderer.enabled = !f.Has<DeathTag>(_view.EntityRef);
            }
        }

        [Inject]
        private void Construct(EntityView view, Renderer render)
        {
            _view = view;
            _renderer = render;
        }

        public void Initialize()
        {
            _fillPhaseId = Shader.PropertyToID("_FillPhase");
            _fillColorId = Shader.PropertyToID("_FillColor");

            QuantumEvent.Subscribe<EventTakeDamage>(this, OnTakeDamage);
            QuantumEvent.Subscribe<EventInvulnerableStart>(this, OnInvulnerableStarted);
            QuantumEvent.Subscribe<EventInvulnerableEnd>(this, OnInvulnerableEnded);
        }

        public void Dispose()
        {
            GenerateAndCancelPrevTask();
            QuantumEvent.UnsubscribeListener(this);
        }

        private void OnTakeDamage(EventTakeDamage callback)
        {
            if (callback.Entity != _view.EntityRef)
                return;

            var token = GenerateAndCancelPrevTask();
            Blink(Color.white, 10, 0.01f, 0.5f, token).Forget();
            GetHitVFX(callback.attackType);
        }

        private void GetHitVFX(TakeDamageAttackType attackType)
        {
            if(attackType == TakeDamageAttackType.Light)
            {
                var createdVFX = Instantiate(lightAttackVFX, new Vector3(0,0,0), Quaternion.identity, this.transform);
                createdVFX.transform.localPosition = new Vector3(0, 2.31f, -0.72f);
                Destroy(createdVFX, 2);
            }
            else if (attackType == TakeDamageAttackType.Heavy)
            {
                var createdVFX = Instantiate(heavyAttackVFX, new Vector3(0,0,0), Quaternion.identity,this.transform);
                createdVFX.transform.localPosition = new Vector3(0, 2.31f, -0.72f);
                Destroy(createdVFX, 2);
            }
        }

        private void OnInvulnerableStarted(EventInvulnerableStart callback)
        {
            if (callback.Entity != _view.EntityRef)
                return;

            var token = GenerateAndCancelPrevTask();
            Invulnerability(token).Forget();
        }

        private void OnInvulnerableEnded(EventInvulnerableEnd callback)
        {
            if (callback.Entity != _view.EntityRef)
                return;

            GenerateAndCancelPrevTask();
            _renderer.material.SetFloat(_fillPhaseId, 0);
        }

        private CancellationToken GenerateAndCancelPrevTask()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = new CancellationTokenSource();
            return _cts.Token;
        }

        private async UniTask Invulnerability(CancellationToken token)
        {
            for(int i = 0; i < _renderer.materials.Length; i++)
            {
                _renderer.materials[i].SetColor(_fillColorId, Color.white);
            }

            while (!token.IsCancellationRequested)
            {
                await Blink(Color.white, 1, 0.2f, 0.5f, token);
                await UniTask.Delay(TimeSpan.FromSeconds(0.5f), cancellationToken: token);
            }
        }

        private async UniTask Blink(Color color, float speed, float delayTime, float maxValue, CancellationToken token)
        {
            await FadeIn(color, speed, maxValue, token);

            float curTime = 0;

            while (curTime < delayTime)
            {
                for (int i = 0; i < _renderer.materials.Length; i++)
                {
                    _renderer.materials[i].SetFloat(_fillPhaseId, maxValue);
                    _renderer.materials[i].SetColor(_fillColorId, color);
                }

                await UniTask.Yield(PlayerLoopTiming.PostLateUpdate, token);
                curTime += Time.deltaTime;
            }

            await FadeOut(color, speed, token);
        }

        private async UniTask FadeIn(Color color, float speed, float maxValue,
            CancellationToken token)
        {
            float curFill = _renderer.material.GetFloat(_fillPhaseId);

            while (curFill < maxValue)
            {
                curFill = Mathf.Clamp(curFill + Time.deltaTime * speed, 0, maxValue);

                for (int i = 0; i < _renderer.materials.Length; i++)
                {
                    _renderer.materials[i].SetFloat(_fillPhaseId, curFill);
                    _renderer.materials[i].SetColor(_fillColorId, color);
                }

                await UniTask.Yield(PlayerLoopTiming.PostLateUpdate, token);
            }
        }

        private async UniTask FadeOut(Color color, float speed, CancellationToken token)
        {
            float curFill = _renderer.material.GetFloat(_fillPhaseId);

            while (curFill > 0)
            {
                curFill = Mathf.Clamp(curFill - Time.deltaTime * speed, 0, float.MaxValue);

                for (int i = 0; i < _renderer.materials.Length; i++)
                {
                    _renderer.materials[i].SetFloat(_fillPhaseId, curFill);
                    _renderer.materials[i].SetColor(_fillColorId, color);
                }

                await UniTask.Yield(PlayerLoopTiming.PostLateUpdate, token);
            }
        }
    }
}