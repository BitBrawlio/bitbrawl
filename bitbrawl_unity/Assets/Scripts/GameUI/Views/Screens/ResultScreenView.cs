using System.Collections.Generic;
using Core.Audio;
using GameUI.Base;
using GameUI.EssentialComponents;
using GameUI.ViewModels.Components;
using GameUI.ViewModels.Popups;
using GameUI.ViewModels.Screens;
using GameUI.Views.Components;
using GameUI.Views.Popups;
using Sirenix.Utilities;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;

namespace GameUI.Views.Screens
{
    public class ResultScreenView : MonoView<EndGameScreenViewModel>
    {
        [SerializeField]
        private List<PlayerStatsBlockView> _playersStats;

        [SerializeField]
        private List<CharacterDisplayView> _characterDisplayViews;

        [SerializeField]
        private GameObject _characterBlockPrefab;

        [SerializeField]
        private Transform _characterBlockParent;

        [SerializeField]
        private Transform _separatorCharacterBlock;

        [SerializeField]
        private GameObject _playerStatsPrefab;

        [SerializeField]
        private Transform _playerStatsParent;

        [SerializeField]
        private Button _rematchButton;

        [SerializeField]
        private Button _homeButton;

        [SerializeField]
        private Button _shareButton;

        [SerializeField]
        private VisibleToggleState _waitForRematchButton;

        [SerializeField]
        private DullTimer _waitForRematchTimer;

        [SerializeField]
        private SoundClipAsset _endScreenSound;

        private AudioClip victory;

        [SerializeField]
        private SoundClipAsset _victorySoundAsset;

        [SerializeField]
        private SoundClipAsset _loseSoundAsset;

        [SerializeField]
        private SoundClipAsset _buttonSound;

        protected override void OnBind(CompositeDisposable disposables)
        {
            _homeButton.onClick.AddListener(() => { AudioManager.Play(_buttonSound); });
            _rematchButton.onClick.AddListener(() => { AudioManager.Play(_buttonSound); });

            ViewModel.PlayerStats.ObserveAdd().Subscribe(PlayerStatsAdded).AddTo(disposables);
            ViewModel.CharacterDisplay.ObserveAdd().Subscribe(CharacterDisplayAdded).AddTo(disposables);
            AudioManager.StopAll();
            ViewModel.IsLocalPlayerWin.Subscribe(victory =>
            {
                AudioManager.Play(victory ? _victorySoundAsset : _loseSoundAsset);
            }).AddTo(disposables);

            ViewModel.CanRematch.Subscribe(value =>
            {
                if (_rematchButton.TryGetComponent(out VisibleToggleState visibleToggleState))
                {
                    visibleToggleState.SetState(value);
                }

                if (_rematchButton.TryGetComponent(out ScaleToggleState scaleToggleState))
                {
                    scaleToggleState.SetState(value);
                }
            }).AddTo(disposables);

            ViewModel.ShowRematchPopup.WhenTrue().Subscribe(_ =>
                    ViewModel.PopupFactory
                        .OpenPopup<RematchPopupView, RematchPopupViewModel>(ViewModel.RematchPopupViewModel)
                        .AddTo(disposables))
                .AddTo(disposables);

            ViewModel.ShowRematchWaitButton.WhenTrue().Subscribe(value =>
            {
                _waitForRematchButton.SetState(value);
                _waitForRematchTimer.BindViewModel(null).AddTo(disposables);
            }).AddTo(disposables);

            ViewModel.ShowRematchWaitButton.WhereFalse().Subscribe(_waitForRematchButton.SetState).AddTo(disposables);

            ViewModel.RematchCommand.BindTo(_rematchButton).AddTo(disposables);
            ViewModel.HomeCommand.BindTo(_homeButton).AddTo(disposables);
        }

        private void CharacterDisplayAdded(CollectionAddEvent<CharacterDisplayViewModel> characterDisplay)
        {
            while (characterDisplay.Index >= _characterDisplayViews.Count)
            {
                EndgameCharacterPreview endgameCharacter = Instantiate(_characterBlockPrefab, _characterBlockParent).GetComponent<EndgameCharacterPreview>();
                _characterDisplayViews.Add(endgameCharacter.characterDisplay);
            }
            _characterDisplayViews[characterDisplay.Index].BindViewModel(characterDisplay.Value);
        }

        private void PlayerStatsAdded(CollectionAddEvent<PlayerStatsViewModel> stats)
        {
            while (stats.Index >= _playersStats.Count)
            {
                PlayerStatsBlockView playerStats = Instantiate(_playerStatsPrefab, _playerStatsParent).GetComponent<PlayerStatsBlockView>();
                _playersStats.Add(playerStats);
            }
            _playersStats[stats.Index].BindViewModel(stats.Value);
        }
    }
}