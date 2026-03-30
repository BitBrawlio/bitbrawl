using System.Collections;
using System.Linq;
using Gameplay.ScriptableObjects;
using GameUI.Base;
using GameUI.EssentialComponents;
using GameUI.ViewModels.Screens;
using Quantum;
using UniRx;
using UnityEngine;
using Utilities.Extensions;

namespace GameUI.Views.Components
{
    public class RoomEveryoneReadyBlockView : MonoView<RoomScreenViewModel>
    {
        [SerializeField]
        private VisibleToggleState _visibleToggleState;

        [SerializeField]
        private CountdownTimer _timer;
        
        [SerializeField]
        private SoundClipAsset[] _allPlayersReadSoundClips;

        [SerializeField]
        private GameObject _versusImage;
        
        private float _currentAllPlayersReadyTimer;
        
        protected override void OnBind(CompositeDisposable disposables)
        {
            ViewModel.AllPlayersReady.WhenTrue().Subscribe(OnAllPlayersReadyChanged).AddTo(disposables);
            ViewModel.TimerActiveStatus.Subscribe(_timer.gameObject.SetActive).AddTo(disposables);
        }

        private void OnAllPlayersReadyChanged(bool value)
        {
            _visibleToggleState.SetState(value);
            _timer.gameObject.SetActive(value);
            
            var frame = QuantumRunner.Default?.Game?.Frames.Verified;
            if (frame != null)
            {
                _currentAllPlayersReadyTimer = frame.GetSingleton<AllPlayersReadyTimer>().Timer.AsFloat;
            }
            
            StartCoroutine(UpdateEveryoneReadyTimer());
            
            _versusImage.SetActive(false);
        }

        private IEnumerator UpdateEveryoneReadyTimer()
        {
            _timer.UpdateTimer((int)_currentAllPlayersReadyTimer, true);
            while (_currentAllPlayersReadyTimer >= 0)
            {
                var soundClipIndex = (int)_currentAllPlayersReadyTimer;
                if (soundClipIndex > _allPlayersReadSoundClips.Length - 1)
                {
                    Debug.LogError("Sound Clip Not Found!");
                }
                else
                {
                    AudioManager.Play(_allPlayersReadSoundClips[soundClipIndex]);
                }
                _timer.UpdateTimer((int)_currentAllPlayersReadyTimer,true);
                yield return new WaitForSeconds(1f);
                _currentAllPlayersReadyTimer--;
            }
        }
    }
}