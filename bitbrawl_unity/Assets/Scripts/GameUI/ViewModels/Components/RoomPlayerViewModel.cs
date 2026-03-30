using System;
using Core.Network.Interface;
using Quantum;
using UniRx;

namespace GameUI.ViewModels.Components
{
    public class RoomPlayerViewModel : IDisposable
    {
        private readonly CompositeDisposable _disposables;

        public IReadOnlyReactiveProperty<string> Name { get; }
        public IReadOnlyReactiveProperty<bool> IsLocalPlayer { get; }
        public IReadOnlyReactiveProperty<int> GameMode { get; }
        public IReactiveProperty<int> SelectedIndex { get; }
        public IReactiveProperty<int> SiblingIndex { get; }
        public IReactiveProperty<bool> IsReady { get; }
        public IReactiveProperty<bool> IsBot { get; }
        public PlayerRef Ref { get; }
        public ReactiveProperty<bool> IsRemoved;

        public RoomPlayerViewModel(PlayerRef player, int selectedIndex, IMatchmaker matchmaker)
        {
            Ref = player;
            _disposables = new CompositeDisposable();
            if (/*(player >= 1 && matchmaker.IsBotMatch.Value) || */matchmaker.GetHashedPlayer(player) == null)
            {
                Name = new ReactiveProperty<string>(BotNameData.instance.GetRandomName(player));
                IsLocalPlayer = new ReactiveProperty<bool>(false);
                IsReady = new ReactiveProperty<bool>(true);
                IsBot = new ReactiveProperty<bool>(true);
            }
            else
            {
                Name = new ReactiveProperty<string>(matchmaker.GetHashedPlayer(player).NickName);
                IsLocalPlayer = new ReactiveProperty<bool>(matchmaker.GetHashedPlayer(player).IsLocal);
                IsReady = new ReactiveProperty<bool>(false);
                IsBot = new ReactiveProperty<bool>(false);
            }
            GameMode = new ReactiveProperty<int>(matchmaker.GameMode.Value);
            SelectedIndex = new ReactiveProperty<int>(selectedIndex);
            SiblingIndex = new ReactiveProperty<int>(0);
            IsRemoved = new ReactiveProperty<bool>(false);
            //Log.Info("jyo " + Name + " " + IsLocalPlayer + " " + IsReady + " " + SelectedIndex);
        }

        public void Dispose()
        {
            _disposables.Dispose();
        }

        public int GetSelectedCharacter()
        {
            return SelectedIndex.Value % 100;
        }

        public int GetSelectedTeam()
        {
            return SelectedIndex.Value / 100;
        }

    }
}