using Core.Network;
using Core.Network.Interface;
using Gameplay.EndGame;
using Gameplay.EndGame.Mediator;
using GameUI.Base;
using Photon.Realtime;
using Quantum;
using UniRx;

namespace GameUI.ViewModels.Popups
{
    public class RematchPopupViewModel : ScreenViewModel, IOnPlayerLeftRoom
    {
        private readonly ReactiveProperty<bool> _showRematchPopup;

        public ReactiveCommand RematchCommand { get; } = new();
        public ReactiveCommand RematchCanceledCommand { get; } = new();
        public PopupsFactory PopupsFactory { get; }
        public IReadOnlyReactiveProperty<bool> ShowRematchPopup { get; }

        public RematchPopupViewModel(IEndGameQuantumMediator endGameQuantumMediator, IMatchmaker matchmaker,
            PopupsFactory popupsFactory, INetworkCallbacksService callbacksService)
        {
            var playerRef = QuantumRunner.Default.Game.Frames.Predicted
                .ActorIdToFirstPlayer(matchmaker.Client.Value.LocalPlayer.ActorNumber);

            callbacksService.AddCallbacks(this);

            Disposable.Create(() => callbacksService.RemoveCallbacks(this)).AddTo(Disposables);

            _showRematchPopup = new ReactiveProperty<bool>().AddTo(Disposables);
            PopupsFactory = popupsFactory;

            RematchCommand.Subscribe(Rematch).AddTo(Disposables);
            RematchCanceledCommand.Subscribe(RematchCanceled).AddTo(Disposables);
            endGameQuantumMediator.RematchRequestCommand
                .Subscribe(RematchRequestCallback)
                .AddTo(Disposables);

            ShowRematchPopup = _showRematchPopup;

            void Rematch(Unit _)
            {
                if (playerRef.HasValue)
                {
                    endGameQuantumMediator.Rematch(playerRef.Value);
                }
            }

            void RematchCanceled(Unit _)
            {
                if (playerRef.HasValue)
                {
                    endGameQuantumMediator.RematchCanceled(playerRef.Value);
                }
            }

            void RematchRequestCallback(RematchRequestData value)
            {
                _showRematchPopup.Value = false;

                if (value.Request != RematchRequestType.Requested)
                {
                    return;
                }

                if (!playerRef.HasValue)
                {
                    return;
                }

                _showRematchPopup.Value = playerRef.Value != value.Requester;
            }
        }

        public void OnPlayerLeftRoom(Player otherPlayer)
        {
            _showRematchPopup.Value = false;
        }
    }
}