using GameUI.Base;
using GameUI.ViewModels.Popups;
using System.Collections;
using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using JoshH.UI;
using GameUI.Base.Extension;
using TMPro;

namespace GameUI.Views.Popups
{
    public class SettingsMainMenuView : PopupView<SettingsMainMenuViewModel>
    {
        [SerializeField]
        private Button _closeXButton;

        [SerializeField]
        private Button _controlsButton;

        [SerializeField]
        private Slider _soundSlider;

        [SerializeField]
        private Slider _musicSlider;

        [SerializeField]
        private SoundClipAsset _buttonClick;

        //Keymaps
        [SerializeField]
        private List<KeymapView> keymaps = new List<KeymapView>();

        [SerializeField]
        private GameObject _keyboardMapping;
        [SerializeField]
        private GameObject _keyboardControlsTip;
        [SerializeField]
        private GameObject _mobileControlsPreview;

        protected override void OnBind(CompositeDisposable disposables)
        {
            _closeXButton.onClick.AddListener(() => { AudioManager.Play(_buttonClick); });
            _controlsButton.onClick.AddListener(() => { AudioManager.Play(_buttonClick); });

            _closeXButton.OnClickAsObservable().Subscribe(_ => ViewModel.CloseCommand.Execute()).AddTo(disposables);

            _controlsButton.onClick.AsObservable()
                .Subscribe(_ =>
                    ViewModel.PopupsFactory.OpenPopup<ControlsInfoPopupView, PopupsFactory>(ViewModel.PopupsFactory)
                        .AddTo(disposables))
                .AddTo(disposables);

            ViewModel.GameplayVolume.Value = AudioManager.SFXVolume;
            ViewModel.MusicVolume.Value = AudioManager.BGMVolume;

            _soundSlider.TwoWayBind(ViewModel.GameplayVolume).AddTo(disposables);
            _musicSlider.TwoWayBind(ViewModel.MusicVolume).AddTo(disposables);

            _soundSlider.onValueChanged.AddListener((value =>
            {
                AudioManager.SetSFXVolume(value);
            }));
            _musicSlider.onValueChanged.AddListener((value =>
            {
                AudioManager.SetBGMVolume(value);
            }));

            for(int i = 0; i < keymaps.Count; i++)
            {
                KeymapView keymapView = keymaps[i];
                KeyCode currentKeyCode = PlayerAdvancedInput.Instance.GetKeyCodeFromKey(keymapView.keymapType);
                keymapView.buttonText.text = currentKeyCode.ToString();
                keymapView.keymapButton.onClick.AddListener(() =>
                {
                    keymapView.buttonText.text = "PRESS A KEY";
                    //keymapView.keymapButton.GetComponent<UIGradient>().enabled = false;
                    StartCoroutine(WaitForKeyPress(keymapView, keymapView.keymapType));
                });
                
            }

#if UNITY_IOS || UNITY_ANDROID
            for(int i = 0; i < keymaps.Count; i++)
            {
                keymaps[i].gameObject.Destroy();
            }
            _keyboardControlsTip.Destroy();
             _mobileControlsPreview.SetActive(true);
             _keyboardMapping.SetActive(false);
#else
            _keyboardMapping.SetActive(true);
            _mobileControlsPreview.SetActive(false);
            _keyboardControlsTip.SetActive(true);
#endif

        }

        private IEnumerator WaitForKeyPress(KeymapView keymapView, string keyToUpdate)
        {
            while (true)
            {
                foreach (KeyCode keyCode in Enum.GetValues(typeof(KeyCode)))
                {
                    if (Input.GetKey(keyCode))
                    {
                        keymapView.buttonText.text = keyCode.ToString();
                        //keymapView.keymapButton.GetComponent<UIGradient>().enabled = true;
                        //keymapView.keymapButton.GetComponent<UnityEngine.UI.Image>().color = Color.white;
                        PlayerAdvancedInput.Instance.SetKeyCodeIntoKeymap(keyToUpdate, keyCode);
                        Debug.Log(keyCode.ToString() + " key pressed");
                        yield break;
                    }
                }


                yield return null;
            }
        }
    }
}