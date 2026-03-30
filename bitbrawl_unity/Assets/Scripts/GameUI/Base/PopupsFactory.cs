using System;
using GameUI.Installers;
using UniRx;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GameUI.Base
{
    public class PopupsFactory
    {
        private readonly DynamicMonoViewPopups _dynamicMonoViewPopups;
        private readonly UIWorld _uiWorld;

        public PopupsFactory(UIWorld uiWorld, DynamicMonoViewPopups dynamicMonoViewPopups)
        {
            _uiWorld = uiWorld;
            _dynamicMonoViewPopups = dynamicMonoViewPopups;
        }

        public IDisposable OpenPopup<TView, TViewModel>(TViewModel viewModel) where TView : MonoView<TViewModel>
        {
            if (!_dynamicMonoViewPopups.Popups.TryGetValue(typeof(TView), out var popupPrefab))
            {
                Debug.LogError($"Popup with key {typeof(TView)} doesnt exist. Check UIPopupInstaller");

                return Disposable.Empty;
            }

            var monoView = _uiWorld.InstantiatePopupView<TView>(popupPrefab);

            if (monoView == null)
            {
                Debug.LogError("Popup prefab must have a MonoView component");

                return Disposable.Empty;
            }

            var bindingsDisposer = monoView.BindViewModel(viewModel);

            return StableCompositeDisposable.Create
            (
                bindingsDisposer,
                Disposable.CreateWithState(monoView.gameObject, obj =>
                {
                    if (obj)
                    {
                        Object.Destroy(obj);
                    }
                })
            );
        }

        public bool ClosePopup<TView>()
        {
            if (!_dynamicMonoViewPopups.Popups.ContainsKey(typeof(TView)))
            {
                Debug.LogError($"Popup with key {typeof(TView)} doesnt exist. Check UIPopupInstaller");

                return false;
            }

            return _uiWorld.ClosePopup<TView>();
        }

        public bool ClosePopup<TView>(TView view)
        {
            if (!_dynamicMonoViewPopups.Popups.ContainsKey(typeof(TView)))
            {
                Debug.LogError($"Popup with key {typeof(TView)} doesnt exist. Check UIPopupInstaller");

                return false;
            }

            return _uiWorld.ClosePopup(view);
        }
    }
}