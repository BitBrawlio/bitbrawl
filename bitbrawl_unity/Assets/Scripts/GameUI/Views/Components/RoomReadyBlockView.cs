using System.Linq;
using Core.Network;
using GameUI.Base;
using GameUI.ViewModels.Components;
using GameUI.ViewModels.Screens;
using Quantum;
using UniRx;
using UnityEngine;
using UnityEngine.XR;
using Utilities.Extensions;
using Button = UnityEngine.UI.Button;
using TMPro;

namespace GameUI.Views.Components
{
    public class RoomReadyBlockView : MonoView<RoomScreenViewModel>
    {
        [SerializeField]
        private VisibleToggleState _buttonVisibleState;

        [SerializeField]
        private Button _readyButton;

        [SerializeField]
        private Button _cancelButton;

        [SerializeField] 
        private SoundClipAsset _timerAsset;
        
        [SerializeField] 
        private SoundClipAsset _readyAsset;
        
        [SerializeField] 
        private SoundClipAsset _cancelAsset;
        
        protected override void OnBind(CompositeDisposable disposables)
        {
            ViewModel.LocalPlayer.WhereNotNull().Subscribe(model =>
            {
                model.IsReady.Subscribe(OnReadyStatusChanged);
            }).AddTo(disposables);

            ViewModel.UpdateReadyStateForPlayer.WhenTrue().Subscribe(UpdateReadyStatus);
            ViewModel.AllPlayersReady.WhenTrue().Subscribe(OnAllPlayersReady).AddTo(disposables);
            _readyButton.OnClickAsObservable().Subscribe(OnReadyButtonClicked);
            _cancelButton.OnClickAsObservable().Subscribe(OnCancelButtonClicked);
        }

        private void OnReadyStatusChanged(bool obj)
        {
            _cancelButton.gameObject.SetActive(obj);
            _readyButton.gameObject.SetActive(!obj);
            
            var localPlayer = ViewModel.Players.Count;

            print($"Local player variable is {localPlayer}");
            // if (localPlayer.Key == 0)
            // {
            //     readyIndicatorLeft.SetActive(obj);
            // }
            // else
            // {
            //     readyIndicatorRight.SetActive(obj);
            // }
            AudioManager.Play(obj ? _readyAsset : _cancelAsset);
        }

        private void OnCancelButtonClicked(Unit obj)
        {
            var localPlayer = ViewModel.Players.First(x => x.Value.IsLocalPlayer.Value);
            ViewModel.UpdateReadyCommand.Execute((localPlayer.Key, !localPlayer.Value.IsReady.Value));
        }

        private void OnReadyButtonClicked(Unit obj)
        {
            var localPlayer = ViewModel.Players.First(x => x.Value.IsLocalPlayer.Value);
            ViewModel.UpdateReadyCommand.Execute((localPlayer.Key, !localPlayer.Value.IsReady.Value));
            
            Debug.Log($"Ready Command {localPlayer.Key} and {!localPlayer.Value.IsReady.Value}");
        }

        public void UpdateReadyStatus(bool obj)
        {

        }

        private void OnAllPlayersReady(bool obj)
        {
            AudioManager.Play(_timerAsset);
            _buttonVisibleState.SetState(false);


            // Needs refactor
            //TournamentMatchHandler.instance.LockRoom(obj);
        }
    }
}