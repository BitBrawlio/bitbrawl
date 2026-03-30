using Core.Manager.Interfaces;
using GameUI.Base;
using UniRx;
using UnityEngine;

namespace GameUI.ViewModels.Screens
{
    public class LoadingScreenViewModel : ScreenViewModel
    {
        public readonly IReadOnlyReactiveProperty<float> LoadingProgress;

        public LoadingScreenViewModel(ISceneManager sceneManager)
        {
            LoadingProgress = sceneManager.LoadingProgress;
        }

        public LoadingScreenViewModel(float loadingTime)
        {
            var loadingProgress = new ReactiveProperty<float>();
            LoadingProgress = loadingProgress;

            var elapsedTime = 0f;

            Observable.EveryUpdate().Subscribe(tick =>
            {
                if (Mathf.Approximately(elapsedTime, loadingTime))
                {
                    return;
                }

                elapsedTime += tick;

                loadingProgress.Value = elapsedTime / loadingTime * 100f;
            }).AddTo(Disposables);
        }
    }
}