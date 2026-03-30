using Core.Network.Interface;
using Cysharp.Threading.Tasks;
using GameUI.Base;
using GameUI.Views.Popups;
using UniRx;
using UnityEngine;
using UnityEngine.Networking;

namespace GameUI.ViewModels.Components
{
    public class MatchmakingViewModel
    {
        public IReadOnlyReactiveProperty<bool> InQueue { get; }
        public AsyncReactiveCommand JoinQueueCommand { get; } = new();
        public AsyncReactiveCommand LeaveQueueCommand { get; } = new();

        public IMatchmaker localMatchmaker;

        public MatchmakingViewModel(IMatchmaker matchmaker, PopupsFactory popupsFactory)
        {
            var compositeDisposable = new CompositeDisposable();
            var closePopupCommand = new ReactiveCommand();

            closePopupCommand.Subscribe(_ => popupsFactory.ClosePopup<SimplePopupView>()).AddTo(compositeDisposable);

            localMatchmaker = matchmaker;
            InQueue = matchmaker.PublicRoomMatchmaker.Value.InMatchmakingQueue;
            
            JoinQueueCommand.Subscribe
            (
                _ =>
                    matchmaker.PublicRoomMatchmaker.Value.JoinMatchmakingQueue()
                        .ToObservable()
                        .Do(status =>
                        {
                            if (status.Success)
                            {
                                Debug.Log("Point 1");
                                Debug.Log("Successfully joined room with room code " + status.RoomCode);
                                
                                #if AI_BUILD
                                Debug.Log("https://bitbrawl.io/lobbyapi/process.php?LobbyCode=" + status.RoomCode);
                                using (UnityWebRequest webRequest = UnityWebRequest.Get("https://bitbrawl.io/lobbyapi/process.php?LobbyCode=" + status.RoomCode))
                                {
                                    webRequest.SendWebRequest();
                                    while (!webRequest.isDone) { }
                                    {
                                        Debug.Log(webRequest.downloadHandler.text);
                                        if (webRequest.downloadHandler.text == "true")
                                        {
                                            Debug.Log("Exiting room because of AI!");
                                            var AIMenuController = Object.FindObjectOfType<AIMenuController>();
                                            if (AIMenuController != null)
                                            {
                                                AIMenuController.PrepareToLeaveRoom();
                                            }
                                        }
                                    }
                                }
                                #endif

                            }
                            else
                            {
                                popupsFactory
                                    .OpenPopup<SimplePopupView, (string Text, string ButtontText, ReactiveCommand
                                        Command
                                        )>((status.Error, "Ok", closePopupCommand));
                            }
                        })
                        .AsUnitObservable()
            ).AddTo(compositeDisposable);

            LeaveQueueCommand.Subscribe
            (
                _ => matchmaker.LeaveRoom()
                    .ToObservable()
                    .AsUnitObservable()).AddTo(compositeDisposable);

            Disposable.Create(() => compositeDisposable.Dispose());
        }
    }
}