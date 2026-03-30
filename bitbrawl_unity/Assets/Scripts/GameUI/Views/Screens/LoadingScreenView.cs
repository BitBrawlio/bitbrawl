using GameUI.Base;
using GameUI.ViewModels.Popups;
using GameUI.ViewModels.Screens;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace GameUI.Views.Screens
{
    public class LoadingScreenView : PopupView<LoadingScreenViewModel>
    {
        [SerializeField]
        private Image _progressBar;

        [SerializeField]
        private TMP_Text _loadingText;

        protected override void OnBind(CompositeDisposable disposables)
        {
            ViewModel.LoadingProgress.Subscribe(targetValue =>
                {
                    _progressBar.fillAmount = targetValue;
                    _loadingText.text = Mathf.Round(targetValue * 100) + "%";
                })
                .AddTo(disposables);
        }
    }
}