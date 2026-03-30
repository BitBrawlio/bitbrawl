using System;
using Core.Manager.Interfaces;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Core.Manager
{
    public class BitbrawlSceneManager : ISceneManager
    {
        public event Action LoadingStarted;
        public event Action LoadingFinished;

        public bool IsLoading { get; private set; }
        public string CurrentScene => SceneManager.GetActiveScene().name;

        public IReadOnlyReactiveProperty<float> LoadingProgress { get; }

        private float _targetValue;
        private readonly ReactiveProperty<float> _loadingProgress;
        private readonly float _progressAnimationMultiplier;

        public BitbrawlSceneManager(float progressAnimationMultiplier)
        {
            _loadingProgress = new ReactiveProperty<float>();
            LoadingProgress = _loadingProgress;
            _progressAnimationMultiplier = progressAnimationMultiplier;
        }

        public async UniTask LoadScene(ActiveScenes sceneName)
        {
            if (CurrentScene == sceneName.ToString())
            {
                Debug.LogWarning($"Scene {CurrentScene} is already loaded!");
                return;
            }

            if (IsLoading)
            {
                Debug.LogWarning($"Scene {CurrentScene} is loading!");
                return;
            }

            _loadingProgress.Value = 0;

            var operation = SceneManager.LoadSceneAsync(sceneName.ToString());

            LoadingStarted?.Invoke();

            IsLoading = true;

            operation.allowSceneActivation = false;

            while (!Mathf.Approximately(_loadingProgress.Value, 1))
            {
                _targetValue = operation.progress / 0.9f;

                _loadingProgress.Value = Mathf.MoveTowards(_loadingProgress.Value, _targetValue,
                    _progressAnimationMultiplier * Time.deltaTime);

                await UniTask.NextFrame();
            }

            operation.allowSceneActivation = true;

            IsLoading = false;

            LoadingFinished?.Invoke();
        }
    }
}