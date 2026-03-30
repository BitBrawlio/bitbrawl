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
    public class MenuPopupViewModel : ScreenViewModel
    {
        public ReactiveProperty<float> GameplayVolume { get; }
        public ReactiveProperty<float> MusicVolume { get; }
        public PopupsFactory PopupsFactory { get; }
        public AsyncReactiveCommand ExitCommand { get; } = new();
        public ReactiveCommand CloseCommand { get; }
        public ReactiveCommand BlockInputCommand { get; }

        public MenuPopupViewModel(QuantumSessionDestroyCommand destroyCommand,
            PopupsFactory popupsFactory, IMatchmaker matchmaker)
        {
            GameplayVolume = new ReactiveProperty<float>(1).AddTo(Disposables);
            MusicVolume = new ReactiveProperty<float>(1).AddTo(Disposables);
            CloseCommand = new ReactiveCommand();
            BlockInputCommand = new ReactiveCommand();
            PopupsFactory = popupsFactory;

            BlockInputCommand.Subscribe(_ => BlockInput(true)).AddTo(Disposables);
            ExitCommand.Subscribe(_ => destroyCommand.Execute().ToObservable().AsUnitObservable()).AddTo(Disposables);

            CloseCommand.Subscribe(_ =>
            {
                BlockInput(false);
                PopupsFactory.ClosePopup<MenuPopupView>();
            }).AddTo(Disposables);

            void BlockInput(bool block)
            {
                var playerRef =
                    QuantumRunner.Default.Game.Frames.Predicted.ActorIdToFirstPlayer(matchmaker.Client.Value.LocalPlayer
                        .ActorNumber);

                if (!playerRef.HasValue)
                {
                    return;
                }

                var blockInputCommand = new PlayerInputBlockCommand
                {
                    PlayerRef = playerRef.Value,
                    BlockInput = block
                };

                QuantumRunner.Default.Game.SendCommand(blockInputCommand);
            }
        }
    }
}