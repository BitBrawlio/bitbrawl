using Cysharp.Threading.Tasks;
using GameUI.Base;
using GameUI.ViewModels.Components;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace GameUI.Views.Components
{
    public class MainMenuUsernameBlock : MonoView<UserViewModel>
    {
        [SerializeField]
        private GameObject _usernameDisplayRoot;

        [SerializeField]
        private GameObject _usernameEditRoot;

        [SerializeField]
        private TMP_Text _usernameLabel;

        [SerializeField]
        private TMP_InputField _usernameInput;

        [SerializeField]
        private Button _editButton;

        [SerializeField]
        private Button _editButtonOther;

        [SerializeField]
        private Button _saveButton;

        [SerializeField]
        private Button _cancelButton;
        
        private SoundClipAsset _editButtonSound;
        private SoundClipAsset _saveButtonSound;
        private SoundClipAsset _cancelButtonSound;

        public void SetupSounds(SoundClipAsset editSound, SoundClipAsset saveSound,
            SoundClipAsset cancelButtonSound)
        {
            _editButtonSound = editSound;
            _saveButtonSound = saveSound;
            _cancelButtonSound = cancelButtonSound;
        }

        protected override void OnBind(CompositeDisposable disposables)
        {
            ViewModel.Username.Subscribe(OnUsernameChanged).AddTo(disposables);

            ViewModel.UpdateUsernameCommand.CanExecute.BindToButtonOnClick(_saveButton, OnSaveClicked)
                .AddTo(disposables);
            _cancelButton.OnClickAsObservable().Subscribe(OnCancelClicked).AddTo(disposables);
            _editButton.OnClickAsObservable().Subscribe(OnEditClicked).AddTo(disposables);
            _editButtonOther.OnClickAsObservable().Subscribe(OnEditClicked).AddTo(disposables);
            _usernameInput.onEndEdit.AsObservable().Subscribe(OnUsernameEndEdit).AddTo(disposables);
        }

        private void OnUsernameEndEdit(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length < 3)
            {
                _usernameInput.text = ViewModel.Username.Value;
            }
        }

        private void OnSaveClicked(Unit _)
        {
            ViewModel.UpdateUsernameCommand.Execute(_usernameInput.text);
            SwitchToDisplaying();
            if (string.IsNullOrEmpty(_usernameInput.text))
            {
                _usernameLabel.text = ViewModel.Username.Value;
            }
            AudioManager.Play(_saveButtonSound);
        }

        private void OnCancelClicked(Unit _)
        {
            AudioManager.Play(_cancelButtonSound);
            SwitchToDisplaying();
        }

        private async void OnEditClicked(Unit _)
        {
            _usernameInput.text = ViewModel.Username.Value;
            SwitchToEditing();
            await UniTask.NextFrame();
            _usernameInput.Select();
            _usernameInput.ActivateInputField();
            
            AudioManager.Play(_editButtonSound);
        }

        private void OnUsernameChanged(string username)
        {
            _usernameLabel.SetText(username);
            BackboneController.instance.UpdatePlayerName(username);
        }

        [ContextMenu(nameof(SwitchToEditing))]
        public void SwitchToEditing()
        {
            _usernameDisplayRoot.gameObject.SetActive(false);
            _usernameEditRoot.gameObject.SetActive(true);
        }

        [ContextMenu(nameof(SwitchToDisplaying))]
        public void SwitchToDisplaying()
        {
            _usernameDisplayRoot.gameObject.SetActive(true);
            _usernameEditRoot.gameObject.SetActive(false);
        }
    }
}