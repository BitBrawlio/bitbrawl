using System.Linq;
using Gameplay.ScriptableObjects;
using GameUI.Base;
using Quantum;
using UniRx;
using UnityEngine;

namespace GameUI.ViewModels.Components
{
    public class RoomCharacterButtonViewModel : ScreenViewModel
    {
        public readonly IReadOnlyReactiveDictionary<PlayerRef, Color> ActivePlayers;
        public readonly IReadOnlyReactiveProperty<CharacterContainer> CharacterContainer;
        public readonly ReactiveCommand<PlayerRef> DeselectCommand;
        public readonly ReactiveCommand<(PlayerRef PlayerRef, Color BorderColor)> SelectCommand;

        public RoomCharacterButtonViewModel(CharacterContainer container)
        {
            var activePlayers = new ReactiveDictionary<PlayerRef, Color>();

            CharacterContainer = new ReactiveProperty<CharacterContainer>(container);
            DeselectCommand = new ReactiveCommand<PlayerRef>();
            SelectCommand = new ReactiveCommand<(PlayerRef, Color)>();
            ActivePlayers = activePlayers;

            SelectCommand.Subscribe(OnSelect).AddTo(Disposables);
            DeselectCommand.Subscribe(OnDeselect).AddTo(Disposables);

            void OnSelect((PlayerRef PlayerRef, Color BorderColor) obj)
            {
                // var isLocal = GlobalMatchmaker.Instance.matchmaker.GetHashedPlayer(obj.PlayerRef).IsLocal;
                //MobileGamepadSkinHelper.Instance.characterName = 

                if (!activePlayers.ContainsKey(obj.PlayerRef)) 
                    activePlayers.Add(obj.PlayerRef, obj.BorderColor);
            }

            void OnDeselect(PlayerRef player)
            {
                if (!activePlayers.ContainsKey(player))
                {
                    return;
                }

                activePlayers.Remove(player);

                for (var i = activePlayers.Count - 1; i >= 0; i--)
                {
                    var activePlayer = activePlayers.ElementAt(i);

                    activePlayers[activePlayer.Key] = activePlayer.Value;
                }
            }
        }
    }
}