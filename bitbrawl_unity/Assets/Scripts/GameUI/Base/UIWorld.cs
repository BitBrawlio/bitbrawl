using System;
using System.Collections.Generic;
using System.Linq;
using Core.Audio;
using Cysharp.Threading.Tasks;
using GameUI.Base.Extension;
using Sirenix.Utilities;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace GameUI.Base
{
    public class UIWorld : IInitializable, IDisposable
    {
        private readonly Dictionary<Type, ViewRoot> _popups = new();
        private GameObject _root;
        private ViewRoot _screen;

        private DiContainer _container;
        private IAudioManager _audioManager;
        
        public void Dispose()
        {
            if (_root == null)
            {
                return;
            }

            Object.Destroy(_root);
            _root = null;
        }

        [Inject]
        public void Construct(DiContainer container, IAudioManager manager)
        {
            _container = container;
            _audioManager = manager;
        }

        public void Initialize()
        {
            _root = new GameObject("UI");
            Object.DontDestroyOnLoad(_root);
        }

        public TView InstantiateScreenView<TView>(GameObject prefab)
        {
            var oldScreen = _screen;
            var screen = _container.InstantiatePrefab(prefab, _root.transform);
            if (!screen.TryGetComponent(out _screen))
            {
                throw new Exception($"'{prefab.name}' screen must have ViewRoot component attached");
            }

            if (oldScreen != null)
            {
                oldScreen.HideAndDestroy().Forget();
            }

            _popups.Values.ForEach(popup =>
            {
                if (popup != null && popup.IsActive)
                {
                    popup.HideAndDestroy().Forget();
                }
            });

            _popups.Clear();

            _screen.Show(new ViewOptions()).Forget();

            return _screen.GetComponent<TView>();
        }

        public TView InstantiatePopupView<TView>(GameObject prefab)
        {
            if (!_popups.TryGetValue(typeof(TView), out var popup))
            {
                var popupNew = _container.InstantiatePrefab(prefab, _root.transform);
                if (!popupNew.TryGetComponent(out popup))
                {
                    throw new Exception($"'{prefab.name}' popup must have ViewRoot component attached");
                }

                _popups.Add(typeof(TView), popup);
            }

            var sortingOrder = 1;

            var currentPopup = _popups.Values.LastOrDefault(p => p.IsActive);

            if (currentPopup != null)
            {
                sortingOrder = currentPopup.Options.SortingOrder;
            }
            else if (_screen != null)
            {
                sortingOrder = _screen.Options.SortingOrder + 1;
            }

            sortingOrder += 1;

            popup.Show(new ViewOptions(sortingOrder)).Forget();

            return popup.GetComponent<TView>();
        }

        public bool ClosePopup<TView>()
        {
            if (!_popups.TryGetValue(typeof(TView), out var popup))
            {
                return false;
            }

            popup.HideAndDestroy().Forget();

            _popups.Remove(typeof(TView));

            return true;
        }

        public bool ClosePopup<TView>(TView view)
        {
            if (!_popups.TryGetValue(view.GetType(), out var popup))
            {
                return false;
            }

            popup.HideAndDestroy().Forget();

            _popups.Remove(typeof(TView));

            return true;
        }

        public bool CloseCurrentScreen()
        {
            if (!_screen)
            {
                return false;
            }

            _screen.HideAndDestroy().Forget();
            _screen = null;

            return true;
        }

        private async UniTask CloseAndDestroyView(ViewRoot view)
        {
            if (!view)
            {
                return;
            }

            await view.Hide();
            if (view != null)
            {
                view.DestroyObject();
            }
        }
    }
}