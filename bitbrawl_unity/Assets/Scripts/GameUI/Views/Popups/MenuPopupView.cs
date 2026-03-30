using GameUI.Base;
using GameUI.ViewModels.Popups;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;

namespace GameUI.Views.Popups
{
    public class MenuPopupView : PopupView<MenuPopupViewModel>
    {
        [SerializeField]
        private Button _closeXButton;
        [SerializeField]
        private Button _closeButton;

        [SerializeField]
        private Button _controlsButton;

        [SerializeField]
        private Button _exitButton;

        [SerializeField]
        private Slider _soundSlider;

        [SerializeField]
        private Slider _musicSlider;

        [SerializeField] 
        private SoundClipAsset _buttonClick;

        protected override void OnBind(CompositeDisposable disposables)
        {
            _closeButton.onClick.AddListener(() => { AudioManager.Play(_buttonClick);});
            _closeXButton.onClick.AddListener(() => { AudioManager.Play(_buttonClick);});
            _controlsButton.onClick.AddListener(() => { AudioManager.Play(_buttonClick);});
            _exitButton.onClick.AddListener(() => { AudioManager.Play(_buttonClick);});

            ViewModel.BlockInputCommand.Execute();

            ViewModel.CloseCommand.CanExecute.SubscribeToInteractable(_closeButton).AddTo(disposables);

            _closeButton.OnClickAsObservable().Subscribe(_ => ViewModel.CloseCommand.Execute()).AddTo(disposables);
            _closeXButton.OnClickAsObservable().Subscribe(_ => ViewModel.CloseCommand.Execute()).AddTo(disposables);

            _controlsButton.onClick.AsObservable()
                .Subscribe(_ =>
                    ViewModel.PopupsFactory.OpenPopup<ControlsInfoPopupView, PopupsFactory>(ViewModel.PopupsFactory)
                        .AddTo(disposables))
                .AddTo(disposables);

            _exitButton.onClick.AsObservable()
                .Subscribe(_ =>
                    ViewModel.PopupsFactory
                        .OpenPopup<ConfirmPopupView, (string Text, AsyncReactiveCommand Command, PopupsFactory
                            PopupFactory)>((
                            "Are you sure?", ViewModel.ExitCommand, ViewModel.PopupsFactory)).AddTo(disposables))
                .AddTo(disposables);

            ViewModel.GameplayVolume.Value = AudioManager.SFXVolume;
            ViewModel.MusicVolume.Value = AudioManager.BGMVolume;

            _soundSlider.TwoWayBind(ViewModel.GameplayVolume).AddTo(disposables);
            _musicSlider.TwoWayBind(ViewModel.MusicVolume).AddTo(disposables);
            
            _soundSlider.onValueChanged.AddListener( (value =>
            {
                AudioManager.SFXVolume = value;
            }));
            _musicSlider.onValueChanged.AddListener( (value =>
            {
                AudioManager.BGMVolume  = value;
            }));
        }
    }
}