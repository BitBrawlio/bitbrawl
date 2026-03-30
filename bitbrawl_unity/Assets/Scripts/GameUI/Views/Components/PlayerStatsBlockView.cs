using GameUI.Base;
using GameUI.ViewModels.Components;
using UniRx;
using UnityEngine;

namespace GameUI.Views.Components
{
    public class PlayerStatsBlockView : MonoView<PlayerStatsViewModel>
    {
        [SerializeField]
        private PlayerStatsDisplayView _displayView;

        protected override void OnBind(CompositeDisposable disposables)
        {
            _displayView.BindViewModel(ViewModel).AddTo(disposables);
        }
    }
}