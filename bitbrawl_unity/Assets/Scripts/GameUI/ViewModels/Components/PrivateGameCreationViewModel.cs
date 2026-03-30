using Core.Network.Interface;
using Cysharp.Threading.Tasks;
using GameUI.Base;
using GameUI.Views.Popups;
using UniRx;
using UnityEngine;

namespace GameUI.ViewModels.Components
{
    public class PrivateGameCreationViewModel
    {
        public AsyncReactiveCommand<string> JoinCommand { get; } = new();
        public AsyncReactiveCommand<int> CreateCommand { get; } = new();

        [HideInInspector]
        public int roomMode=0;
        public PrivateGameCreationViewModel(IMatchmaker matchmaker, PopupsFactory popupsFactory)
        {
            var compositeDisposable = new CompositeDisposable();
            var closePopupCommand = new ReactiveCommand();

            closePopupCommand.Subscribe(_ => popupsFactory.ClosePopup<SimplePopupView>()).AddTo(compositeDisposable);

            JoinCommand.Subscribe(code =>
                matchmaker
                    .PrivateRoomMatchmaker.Value.JoinRoom(code, roomMode)
                    .ToObservable()
                    .Do(status =>
                    {
                        if (status.Success)
                        {
                            Debug.Log("Successfully joined room with room code " + status.RoomCode);
                        }
                        else
                        {
                            popupsFactory
                                .OpenPopup<SimplePopupView, (string Text, string ButtontText, ReactiveCommand Command
                                    )>((status.Error, "Ok", closePopupCommand));
                        }
                    })
                    .AsUnitObservable()
            ).AddTo(compositeDisposable);

            CreateCommand.Subscribe(mode =>
                matchmaker
                    .PrivateRoomMatchmaker.Value.CreateRoom(mode)
                    .ToObservable()
                    .Do(status =>
                    {
                        if (status.Success)
                        {
                            Debug.Log("Successfully created room with room code " + status.RoomCode);
                        }
                    })
                    .AsUnitObservable()
            ).AddTo(compositeDisposable);

            Disposable.Create(() => compositeDisposable.Dispose());
        }
    }
}