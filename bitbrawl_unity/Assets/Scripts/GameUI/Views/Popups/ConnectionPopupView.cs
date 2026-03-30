using GameUI.Base;
using TMPro;
using UniRx;
using UnityEngine;

namespace GameUI.Views.Popups
{
    public class ConnectionPopupView : PopupView<string>
    {
        [SerializeField]
        private VisibleToggleState _connectionBlock;

        [SerializeField]
        private TMP_Text _connectionType;

        protected override void OnBind(CompositeDisposable disposables)
        {
            _connectionBlock.SetState(true);
            _connectionType.text = ViewModel;
        }
    }
}