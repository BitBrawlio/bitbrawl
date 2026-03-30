using Core.Audio;
using Core.Network.Interface;
using Core.Quantum;
using Cysharp.Threading.Tasks;
using GameUI.Base;
using GameUI.Views.Popups;
using JetBrains.Annotations;
using Quantum.Commands.Game;
using UniRx;

namespace GameUI.ViewModels.Popups
{
    [UsedImplicitly]
    public class SettingsMainMenuViewModel : ScreenViewModel
    {
        public ReactiveProperty<float> GameplayVolume { get; }
        public ReactiveProperty<float> MusicVolume { get; }
        public PopupsFactory PopupsFactory { get; }
        public ReactiveCommand CloseCommand { get; }

        public SettingsMainMenuViewModel(PopupsFactory popupsFactory)
        {
            GameplayVolume = new ReactiveProperty<float>(1).AddTo(Disposables);
            MusicVolume = new ReactiveProperty<float>(1).AddTo(Disposables);
            CloseCommand = new ReactiveCommand();
            PopupsFactory = popupsFactory;

            CloseCommand.Subscribe(_ =>
            {
                PopupsFactory.ClosePopup<SettingsMainMenuView>();
            }).AddTo(Disposables);

        }
    }
}