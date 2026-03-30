using System;
using Core.Audio;
using UniRx;
using UnityEngine;
using Zenject;

namespace GameUI.Base
{
    public abstract class MonoView<TViewModel> : MonoBehaviour
    {
        private CompositeDisposable _disposables = new();
        protected TViewModel ViewModel { get; private set; }

        protected IAudioManager AudioManager { get; private set; }

        [Inject]
        public void Construct(IAudioManager manager)
        {
            AudioManager = manager;
        }

        protected virtual void OnDestroy()
        {
            _disposables.Dispose();
        }

        public IDisposable BindViewModel(TViewModel viewModel)
        {
            _disposables.Dispose();
            _disposables = new CompositeDisposable();
            _disposables.AddTo(this);

            ViewModel = viewModel;

            OnBind(_disposables);

            return _disposables;
        }

        protected abstract void OnBind(CompositeDisposable disposables);
    }
}