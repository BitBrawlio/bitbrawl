using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GameUI.Base;
using GameUI.Base.Extension;
using GameUI.ViewModels.Components;
using GameUI.ViewModels.Screens;
using UniRx;
using UnityEngine;
using Utilities.Extensions;

namespace GameUI.Views.Components
{
    public class CharactersPickerView : MonoView<RoomScreenViewModel>
    {
        [SerializeField]
        private RoomCharacterButton _buttonPrototype;

        [SerializeField]
        private Transform _container;

        [SerializeField]
        private List<Color> _playerColors;
        
        [SerializeField] 
        private SoundClipAsset _buttonClick;

        private readonly List<RoomCharacterButton> _charactersButtons = new();

        protected override void OnBind(CompositeDisposable disposables)
        {
            ProduceAndBindButtons().AddTo(disposables);

            foreach (var player in ViewModel.Players)
            {
                BindCharacterSelectionToButtons(player.Value, _playerColors[player.Key])
                    .AddTo(disposables);
            }
            
            ViewModel.Players.ObserveAdd().Subscribe(eventAdd =>
            {
                BindCharacterSelectionToButtons(eventAdd.Value, _playerColors[eventAdd.Key])
                    .AddTo(disposables);
            }).AddTo(disposables);

            ViewModel.Players.ObserveRemove().Subscribe(eventRemove =>
            {
                _charactersButtons[eventRemove.Value.SelectedIndex.Value % 100].ButtonViewModel.DeselectCommand.Execute(eventRemove.Key);
            }).AddTo(disposables);

            if (!TournamentMatchHandler.instance.IsSpectator())
            {
                foreach (var (index, view) in _charactersButtons.Indexed())
                view.Button.OnClickAsObservable().SubscribeWithState((uint) index, (_, clickedCharacterId) =>
                {
                    Debug.Log("index -> " + index);
                    Debug.Log("clickedCharacterId -> " + clickedCharacterId);
                    Debug.Log(ViewModel);
                    Debug.Log(ViewModel.LocalPlayer);

                    var player = ViewModel.Players.First(x => x.Value.IsLocalPlayer.Value);
                    
                    ViewModel.UpdateSelectIndexCommand.Execute((player.Value.Ref, (int)clickedCharacterId));
                    AudioManager.Play(_buttonClick);
                    if(ViewModel.LocalPlayer != null)
                    {
                        Debug.Log("index -> " + index);
                        Debug.Log("clickedCharacterId -> " + clickedCharacterId);
                        ViewModel.UpdateSelectIndexCommand.Execute((player.Value.Ref, (int)clickedCharacterId));
                        AudioManager.Play(_buttonClick);
                    }
                }).AddTo(disposables);
            }
            
        }

        private IDisposable BindCharacterSelectionToButtons(RoomPlayerViewModel roomPlayer, Color color)
        {
            var disposables = new CompositeDisposable();
            _charactersButtons[roomPlayer.GetSelectedCharacter()].ButtonViewModel.SelectCommand
                .Execute((roomPlayer.Ref, color));

            roomPlayer.SelectedIndex.Pairwise().Subscribe(pair =>
            {
                _charactersButtons[pair.Previous % 100].ButtonViewModel.DeselectCommand.Execute(roomPlayer.Ref);
                _charactersButtons[pair.Current % 100].ButtonViewModel.SelectCommand
                    .Execute((roomPlayer.Ref, color));
                //AudioManager.Play(_buttonClick);
            }).AddTo(disposables);

            return disposables;
        }

        private IDisposable ProduceAndBindButtons()
        {
            var disposables = new CompositeDisposable();

            foreach (var characterContainer in ViewModel.Characters)
            {
                var button = Instantiate(_buttonPrototype, _container);
                button.BindViewModel(new RoomCharacterButtonViewModel(characterContainer)).AddTo(disposables);
                //Debug.Log("Creating Character Button.");
                _charactersButtons.Add(button);
            }

            Disposable.Create(() =>
            {
                _charactersButtons.ForEach(b => b.DestroyObject());
                _charactersButtons.Clear();
            }).AddTo(disposables);

            return disposables;
        }

        public void UpdatePlayerTeamState(int TeamPos)
        {
            var player = ViewModel.LocalPlayer.Value;
            ViewModel.UpdatePlayerState(player.Ref, -1, TeamPos, false);
            AudioManager.Play(_buttonClick);
        }

        public void AddBotInSlot(int TeamPos, int playerCount)
        {
            int botIndex = playerCount - 1;
            while (ViewModel.Players.ContainsKey(botIndex))
            {
                botIndex--;
            }
            int characterCount = 0;
            foreach (var character in ViewModel.Characters)
            {
                characterCount++;
            }
            ViewModel.UpdateBotPlayer(TeamPos, UnityEngine.Random.Range(0, characterCount), botIndex, true);
            AudioManager.Play(_buttonClick);
        }

        public void RemoveBotInSlot(int TeamPos, int botIndex)
        {
            ViewModel.UpdateBotPlayer(TeamPos, 0, botIndex, false);
            AudioManager.Play(_buttonClick);
        }
    }
}