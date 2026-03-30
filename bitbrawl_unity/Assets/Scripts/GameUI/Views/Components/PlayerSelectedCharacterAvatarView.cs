using System.Collections.Generic;
using Gameplay.ScriptableObjects;
using GameUI.Base;
using GameUI.ViewModels.Components;
using UniRx;
using UnityEngine;

namespace GameUI.Views.Components
{
    public class
        PlayerSelectedCharacterAvatarView : MonoView<(RoomPlayerViewModel Player, IReadOnlyList<CharacterContainer>
            Characters)>
    {
        [SerializeField]
        private CharacterAvatarView _characterAvatarView;

        [SerializeField]
        private CharacterSelectDisplayView _characterSelectDisplayView;

        [HideInInspector]
        public RoomPlayerBlockView roomPlayerBlockView;

        protected override void OnBind(CompositeDisposable disposables)
        {
            ViewModel.Player.SiblingIndex.Value = roomPlayerBlockView.screenView.GetBlockViewIndex(transform);
            ViewModel.Player.SelectedIndex
                .Subscribe(id => UpdateSelectedIndex(id))
                .AddTo(disposables);
            ViewModel.Player.IsRemoved.Where(value => value).Subscribe(value => ResetSelectedIndex());
        }

        void UpdateSelectedIndex(int selectedIndex)
        {
            int selectedCharacter = selectedIndex % 100;
            int selectedTeam = selectedIndex / 100;
            int team = selectedTeam / 10;
            int teamMember = selectedTeam % 10;
            if (_characterSelectDisplayView)
            {
                if (ViewModel.Characters != null && selectedCharacter >= 0 && selectedCharacter < ViewModel.Characters.Count)
                {
                    _characterSelectDisplayView.SetSkeleton(ViewModel.Characters[selectedCharacter].SkeletonData);
                }
                else
                {
                    Debug.Log("ViewModel.Characters[selectedCharacter] is null!");
                }
                
            }
            
            if (_characterAvatarView) _characterAvatarView.SetIcon(ViewModel.Characters[selectedCharacter].Icon);
            if (ViewModel.Player.IsBot.Value) /*roomPlayerBlockView.SetAddBotButton(false);*/roomPlayerBlockView.UpdateButton();
            else roomPlayerBlockView.SetMoveButtonActive(false);
            var siblingIndex = 0;
            switch (ViewModel.Player.GameMode.Value)
            {
                case 0:
                    {
                        siblingIndex = team;
                        if (_characterSelectDisplayView) _characterSelectDisplayView.FlipIcon(siblingIndex < 1);
                        if (_characterAvatarView) _characterAvatarView.FlipIcon(siblingIndex < 1);
                        break;
                    }
                case 1:
                    {
                        siblingIndex = ((team * 2) + teamMember);
                        if (_characterSelectDisplayView) _characterSelectDisplayView.FlipIcon(siblingIndex < 2);
                        if (_characterAvatarView) _characterAvatarView.FlipIcon(siblingIndex < 2);
                        break;
                    }
                case 2:
                    {
                        siblingIndex = team;
                        if (_characterSelectDisplayView) _characterSelectDisplayView.FlipIcon(siblingIndex < 2);
                        if (_characterAvatarView) _characterAvatarView.FlipIcon(siblingIndex < 2);
                        break;
                    }
            }
            //Debug.Log("Jyo UpdateSelectedIndex" + selectedIndex + "Sibling" + siblingIndex);
            ViewModel.Player.SiblingIndex.Value = siblingIndex;
            //Debug.Log("Jyo Sibling" + ViewModel.Player.Name.Value + " Index value " + ViewModel.Player.SiblingIndex.Value);
            roomPlayerBlockView.screenView.UpdateBlockSiblingIndex();
        }

        void ResetSelectedIndex()
        {
            if (_characterSelectDisplayView)
            {
                _characterSelectDisplayView.SetSkeleton(null);
            }
            if (_characterAvatarView) _characterAvatarView.SetIcon(null);

            roomPlayerBlockView.SetMoveButtonActive(true);
        }
    }
}