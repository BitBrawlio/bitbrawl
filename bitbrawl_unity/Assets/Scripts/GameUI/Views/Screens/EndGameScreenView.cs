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
    public class EndGameScreenView : MonoView<EndGameScreenViewModel>
    {
        /*[SerializeField]
        private ToggleBase[] _victoryToggles;

        [SerializeField]
        private ToggleBase[] _defeatToggles;*/

        [SerializeField]
        private List<PlayerStatsBlockView> _playersStats;

        [SerializeField]
        private List<CharacterDisplayView> _characterDisplayViews;

        [SerializeField]
        private GameObject _characterBlockPrefab;

        [SerializeField]
        private Transform _characterBlockParent;

        [SerializeField]
        private Transform _separator;

        /*[SerializeField]
        private GameObject _playerStatsPrefab;

        [SerializeField]
        private Transform _playerStatsParent;*/

        [SerializeField]
        private Button _rematchButton;

        [SerializeField]
        private Button _homeButton;

        [SerializeField]
        private Button _shareButton;

        [SerializeField]
        private Sprite _victoryTitle;

        [SerializeField]
        private Sprite _defeatTitle;

        [SerializeField]
        private Image _titleImage;

        [SerializeField]
        private VisibleToggleState _waitForRematchButton;

       // [SerializeField]
       // private DullTimer _waitForRematchTimer;

        [SerializeField] 
        private SoundClipAsset _endScreenSound;
        
        private AudioClip victory;

        [SerializeField] 
        private SoundClipAsset _victorySoundAsset;

        [SerializeField] 
        private SoundClipAsset _loseSoundAsset;

        [SerializeField] 
        private SoundClipAsset _buttonSound;

        List<int> playerID = new List<int>();
        List<CharacterBlockSiblingOrder> characterBlocks = new List<CharacterBlockSiblingOrder>();
        int gameMode;

        protected override void OnBind(CompositeDisposable disposables)
        {
            _homeButton.onClick.AddListener(() => { AudioManager.Play(_buttonSound);});
            _rematchButton.onClick.AddListener(() => { AudioManager.Play(_buttonSound); });

            ViewModel.PlayerStats.ObserveAdd().Subscribe(PlayerStatsAdded).AddTo(disposables);
            ViewModel.CharacterDisplay.ObserveAdd().Subscribe(CharacterDisplayAdded).AddTo(disposables);
            AudioManager.StopAll();
            ViewModel.IsLocalPlayerWin.Subscribe(victory =>
            {
                /*_victoryToggles.ForEach(t => t.SetState(victory));
                _defeatToggles.ForEach(t => t.SetState(!victory));*/
                
                AudioManager.Play(victory ? _victorySoundAsset : _loseSoundAsset);
                _titleImage.sprite = victory ? _victoryTitle : _defeatTitle;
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
                //_waitForRematchTimer.BindViewModel(null).AddTo(disposables);
                _rematchButton.interactable = false;
            }).AddTo(disposables);

            ViewModel.ShowRematchWaitButton.WhereFalse().Subscribe(value =>
            {
                _waitForRematchButton.SetState(value);
                _rematchButton.interactable = true;
            }).AddTo(disposables);


            ViewModel.RematchCommand.BindTo(_rematchButton).AddTo(disposables);
            ViewModel.HomeCommand.BindTo(_homeButton).AddTo(disposables);
            characterBlocks = new List<CharacterBlockSiblingOrder>();
        }

        private void CharacterDisplayAdded(CollectionAddEvent<CharacterDisplayViewModel> characterDisplay)
        {
            //        while (characterDisplay.Index >= _characterDisplayViews.Count)
            //        {
            //            EndgameCharacterPreview endgameCharacter = Instantiate(_characterBlockPrefab, _characterBlockParent).GetComponent<EndgameCharacterPreview>();
            //            _characterDisplayViews.Add(endgameCharacter.characterDisplay);
            //        }

            var playerIndex = characterDisplay.Index;

            if (playerIndex > 1)
                playerIndex -= 2;

            int teamID = characterDisplay.Value.teamData.Value;

            if (teamID > 1)
                teamID -= 2;

            int posSpawn = teamID + (playerIndex * 2);

            Debug.Log("APTX#teamdata "+ posSpawn);
            Debug.Log("APTY#teamdata "+ teamID);


            if (characterDisplay.Index < _characterDisplayViews.Count)
            {
                _characterDisplayViews[characterDisplay.Index].BindViewModel(characterDisplay.Value);
            }
        }

        private void PlayerStatsAdded(CollectionAddEvent<PlayerStatsViewModel> stats)
        {
            if (!playerID.Contains(stats.Value.Stats.Value.PlayerRef))
            {
                while (stats.Index >= _playersStats.Count)
                {
                    EndgameCharacterPreview endgameCharacter = Instantiate(_characterBlockPrefab, _characterBlockParent).GetComponent<EndgameCharacterPreview>();
                    _characterDisplayViews.Add(endgameCharacter.characterDisplay);
                    _playersStats.Add(endgameCharacter.PlayerStatsBlockView);
                    var endGameData = stats.Value.Stats.Value;
                    gameMode = endGameData.GameMode;
                    var characterSiblingOrder = new CharacterBlockSiblingOrder() { characterPreview = endgameCharacter };
                    switch (gameMode)
                    {
                        case 0:
                        case 2:
                            {
                                characterSiblingOrder.siblingIndex = endGameData.TeamID;
                                break;
                            }
                        case 1:
                            {
                                characterSiblingOrder.siblingIndex = (endGameData.TeamID * 2) + endGameData.TeamMemberID;
                                break;
                            }
                    }
                    characterBlocks.Add(characterSiblingOrder);
                    UpdateCharacterBlockSiblingIndex();
                    playerID.Add(stats.Value.Stats.Value.PlayerRef);
                }
                if (stats.Index < _playersStats.Count) _playersStats[stats.Index].BindViewModel(stats.Value);
            }
            
        }

        void UpdateCharacterBlockSiblingIndex()
        {
            _separator.SetAsLastSibling();
            foreach (var block in characterBlocks)
            {
                block.characterPreview.transform.SetSiblingIndex(block.siblingIndex);
            }
            switch (gameMode)
            {
                case 0:
                    {
                        _separator.SetSiblingIndex(1);
                        break;
                    }
                case 1:
                case 2:
                    {
                        _separator.SetSiblingIndex(2);
                        break;
                    }
            }

        }

        class CharacterBlockSiblingOrder
        {
            public EndgameCharacterPreview characterPreview;
            public int siblingIndex;
        }
    }
}