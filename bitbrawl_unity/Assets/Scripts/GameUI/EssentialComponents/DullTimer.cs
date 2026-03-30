using System;
using GameUI.Base;
using TMPro;
using UniRx;
using UnityEngine;
using GameUI.ViewModels.Components;

namespace GameUI.EssentialComponents
{
    public class DullTimer : MonoView<object>
    {
        [SerializeField]
        private TMP_Text _timerText;

        [SerializeField]
        private string _format = @"mm\:ss";

        [SerializeField]
        private int waitingTime = 0;
        private bool afterCreateRoom;
        private bool waitForQueue;

        public MultipleModeMatchmakingViewModel multipleMatchmakingModel;
        public MatchmakingViewModel matchmakingModel;

        protected override void OnBind(CompositeDisposable disposables)
        {
            var startTime = DateTime.Now;

            _timerText.gameObject.SetActive(false);

            void UpdateText(TimeSpan time)
            {
                _timerText.gameObject.SetActive(true);
                _timerText.text = time.ToString(_format);

                if (waitingTime > 0 && time.Seconds == waitingTime && !afterCreateRoom && waitForQueue && !multipleMatchmakingModel.localMatchmaker.IsLeavingRoom.Value)
                {
                    Debug.Log("Creating bot room");
                    afterCreateRoom = true;
                    if (matchmakingModel != null)
                    {
                        matchmakingModel.LeaveQueueCommand.Execute();
                        matchmakingModel.localMatchmaker.PrivateRoomMatchmaker.Value.CreateRoom(0, true);
                    }
                    if (multipleMatchmakingModel != null && !multipleMatchmakingModel.BotMatch)
                    {
                        multipleMatchmakingModel.BotMatch = true;
                        multipleMatchmakingModel.LeaveQueueCommand.Execute();
                        multipleMatchmakingModel.localMatchmaker.PrivateRoomMatchmaker.Value.CreateRoom(multipleMatchmakingModel.localMatchmaker.GameMode.Value, true);
                    }
                }
            }
            multipleMatchmakingModel.localMatchmaker.PublicRoomMatchmaker.Value.waitForQueue.Subscribe(value => { waitForQueue = value; Debug.Log("waitForQueue" + value); }).AddTo(disposables);

            // update every frame
            Observable.EveryUpdate()
                .Select(_ => DateTime.Now - startTime)
                .Pairwise()
                .Where(pair => pair.Current.Seconds != pair.Previous.Seconds)
                .Select(pair => pair.Current)
                .StartWith(TimeSpan.Zero)
                .Subscribe(UpdateText)
                .AddTo(disposables);
        }
    }
}