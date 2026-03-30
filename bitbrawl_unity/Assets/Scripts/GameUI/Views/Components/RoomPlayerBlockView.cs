using System.Collections.Generic;
using Gameplay.ScriptableObjects;
using GameUI.Base;
using GameUI.ViewModels.Components;
using GameUI.Views.Screens;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace GameUI.Views.Components
{
    public class
        RoomPlayerBlockView : MonoView<(RoomPlayerViewModel Player, IReadOnlyList<CharacterContainer> Characters)>
    {
        [SerializeField]
        private VisibleToggleState _visibleToggle;

        [SerializeField]
        private PlayerSelectedCharacterAvatarView _playerAvatarView;
        
        [SerializeField]
        private TMP_Text _characterNameLabel;
        [SerializeField]
        private TMP_Text _characterReadyLabel;

        [SerializeField]
        private GameObject buttonParent;

        [SerializeField]
        private Button _moveButton;

        public Button MoveButton => _moveButton;

        [SerializeField]
        private Button _addBotButton;

        public Button AddBotButton => _addBotButton;

        [SerializeField]
        private Button _removeBotButton;

        public Button RemoveBotButton => _removeBotButton;

        [HideInInspector]
        public RoomScreenView screenView;

        private bool binded;

        public ReactiveProperty<bool> IsMasterClient = new();
        public ReactiveProperty<bool> IsMatchmaking = new();
        bool playerExist;

        private void Awake()
        {
            if (_playerAvatarView) _playerAvatarView.roomPlayerBlockView = this;
        }

        protected override void OnBind(CompositeDisposable disposables)
        {
            _visibleToggle.SetState(true);
            
            if (_playerAvatarView) _playerAvatarView.BindViewModel(ViewModel).AddTo(disposables);
            
            ViewModel.Player.Name.Subscribe(SetCharName).AddTo(disposables);
            ViewModel.Player.IsReady.Subscribe(SetReady).AddTo(disposables);

            binded = true;
            
            screenView.UpdateBlockSiblingIndex();
            
            ViewModel.Player.IsRemoved.Where(value => value).Subscribe(value => ResetBlock()).AddTo(disposables);
            IsMasterClient.Subscribe(value => UpdateButton()).AddTo(disposables);

            QuantumEvent.Subscribe<Quantum.EventRoomAllPlayersReady>(this, OnRoomAllPlayersReady);
        }

        private void OnRoomAllPlayersReady(Quantum.EventRoomAllPlayersReady callback)
        {
            buttonParent.SetActive(false);
        }
        
        private void SetReady(bool ready)
        {
            _characterReadyLabel.SetText(ready ? "Ready" : "Not Ready");
        }

        public void SetCharName(string sourceText)
        {
            playerExist = !string.IsNullOrEmpty(sourceText);
            _characterNameLabel.SetText(sourceText);
        }

        public void SetMoveButtonActive(bool isActive)
        {
            buttonParent.SetActive(isActive);
        }

        public void UpdateButton()
        {
            bool isTournament = false;
            if (TournamentSingleton.instance != null)
                if (TournamentSingleton.instance.submitScreen.enabled)
                    isTournament = true;

            _addBotButton.transform.parent.gameObject.SetActive(!IsMatchmaking.Value && IsMasterClient.Value && !playerExist);
            _removeBotButton.transform.parent.gameObject.SetActive(!IsMatchmaking.Value && IsMasterClient.Value && playerExist && isPlayerBot());
            _moveButton.transform.parent.gameObject.SetActive(!IsMatchmaking.Value && !playerExist && !isTournament);
        }

        private bool isPlayerBot()
        {
            return binded && ViewModel.Player.IsBot.Value;
        }

        public void ChangePosButton(CharactersPickerView charactersPicker)
        {
            charactersPicker.UpdatePlayerTeamState(GetTeam());
        }

        public void AddBotButtonClick(CharactersPickerView charactersPicker, int playerCount)
        {
            charactersPicker.AddBotInSlot(GetTeam(), playerCount);
        }

        public void RemoveBotButtonClick(CharactersPickerView charactersPicker)
        {
            charactersPicker.RemoveBotInSlot(GetTeam(), ViewModel.Player.Ref);
        }

        int GetTeam()
        {
            int team = 0;
            switch (screenView.gameMode.teamMemberCount)
            {
                case 1:
                    {
                        team = screenView.GetBlockViewIndex(transform);
                        break;
                    }
                case 2:
                    {
                        team = screenView.GetBlockViewIndex(transform) / screenView.gameMode.teamCount;
                        break;
                    }
            }
            return team;
        }

        public void UpdateSiblingIndex()
        {
            if (binded && playerExist)
            {
                transform.SetSiblingIndex(ViewModel.Player.SiblingIndex.Value);
            }
        }

        public int GetSiblingIndex()
        {
            if (binded && playerExist)
                return ViewModel.Player.SiblingIndex.Value;
            else
                return -1;
        }

        void ResetBlock()
        {
            SetCharName("");
            SetReady(false);
            UpdateButton();
            screenView.UpdateBlockSiblingIndex();
        }
    }
}