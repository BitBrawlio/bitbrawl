using Cysharp.Threading.Tasks;
using GameUI.Base;
using GameUI.ViewModels.Components;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace GameUI.Views.Components
{
    public class TournamentUsernameBlock : MonoView<UserViewModel>
    {
        [SerializeField]
        private TMP_Text _usernameLabel;

        protected override void OnBind(CompositeDisposable disposables)
        {
            ViewModel.Username.Subscribe(OnUsernameChanged).AddTo(disposables);
        }

        private void OnUsernameChanged(string username)
        {
            _usernameLabel.SetText(username);
        }
    }
}
