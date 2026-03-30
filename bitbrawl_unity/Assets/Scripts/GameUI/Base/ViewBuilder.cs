using System;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using UniRx;
using UniRx.Triggers;
using Zenject;

namespace GameUI.Base
{
    [UsedImplicitly]
    public class ViewBuilder<TView, TViewModel> : IBuilder, IDisposable
        where TView : MonoView<TViewModel> where TViewModel : IDisposable
    {
        private readonly CompositeDisposable _objectDisposables = new();
        private readonly IPrefabLoader<TView> _prefabLoader;
        private readonly UIWorld _uiWorld;
        private readonly IFactory<TViewModel> _viewModelFactory;

        public ViewBuilder
        (
            IPrefabLoader<TView> prefabLoader,
            UIWorld uiWorld,
            PlaceholderFactory<TViewModel> viewModelFactory
        )
        {
            _prefabLoader = prefabLoader;
            _uiWorld = uiWorld;
            _viewModelFactory = viewModelFactory;
        }

        public async UniTask Build()
        {
            var viewDisposable = new CompositeDisposable();
            viewDisposable.AddTo(_objectDisposables);

            var viewModel = _viewModelFactory.Create();
            viewModel.AddTo(viewDisposable);

            var viewPrefab = await _prefabLoader.Load();

            var view = viewPrefab is PopupView<TViewModel>
                ? _uiWorld.InstantiatePopupView<TView>(viewPrefab.gameObject)
                : _uiWorld.InstantiateScreenView<TView>(viewPrefab.gameObject);

            view.BindViewModel(viewModel).AddTo(viewDisposable);

            view.OnDestroyAsObservable().Subscribe(_ => viewDisposable.Dispose()).AddTo(_objectDisposables);
        }

        public void Dispose()
        {
            _objectDisposables.Dispose();
        }
    }
}