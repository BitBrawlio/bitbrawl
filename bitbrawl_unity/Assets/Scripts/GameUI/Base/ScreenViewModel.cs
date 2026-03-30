using System;
using UniRx;

namespace GameUI.Base
{
    public class ScreenViewModel : IDisposable
    {
        protected readonly CompositeDisposable Disposables = new();

        public void Dispose()
        {
            Disposables.Dispose();
        }
    }
}