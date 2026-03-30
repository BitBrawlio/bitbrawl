using Core.Network.Interface;
using Gameplay.EndGame.Mediator;
using Gameplay.ScriptableObjects;
using UniRx;

namespace GameUI.ViewModels.Components
{
    public class PlayerStatsViewModel
    {
        public IReadOnlyReactiveProperty<string> PlayerName { get; }
        public IReadOnlyReactiveProperty<PlayerEndGameData> Stats { get; }
        public IReadOnlyReactiveProperty<CharacterContainer> Character { get; }

        public PlayerStatsViewModel(PlayerEndGameData stats, ICharactersRepository charactersRepository,
            IMatchmaker matchmaker)
        {
            Stats = new ReactiveProperty<PlayerEndGameData>(stats);
            Character = Stats.Select(s => charactersRepository.GetCharacterByName(s.SelectedCharacter.ToString()))
                .ToReadOnlyReactiveProperty();

            PlayerName = new ReadOnlyReactiveProperty<string>(
                new ReactiveProperty<string>((stats.IsBot)? BotNameData.instance.GetRandomName(stats.PlayerRef) : matchmaker.GetHashedPlayer(stats.PlayerRef).NickName));
        }
    }
}