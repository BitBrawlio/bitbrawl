using System;
using Cysharp.Threading.Tasks;
using GameUI.Base.Animations;
using UnityEngine;

namespace GameUI.Base
{
    public class ViewRoot : MonoBehaviour
    {
        [SerializeField]
        private Canvas _canvas;

        [SerializeField]
        private CanvasGroup _canvasGroup;

        [SerializeField]
        private ViewAnimations _viewAnimations;

        public bool IsActive { get; private set; }

        public ViewOptions Options { get; private set; }

        private void OnValidate()
        {
            if (!_canvas)
            {
                _canvas = GetComponent<Canvas>();
            }

            if (!_canvasGroup)
            {
                _canvasGroup = GetComponent<CanvasGroup>();
            }

            if (!_viewAnimations)
            {
                _viewAnimations = GetComponentInChildren<ViewAnimations>();
            }
        }

        public async UniTask Show(ViewOptions options)
        {
            if (IsActive)
            {
                throw new InvalidOperationException("View is already active");
            }

            Options = options;

            IsActive = true;

            _canvas.sortingOrder = options.SortingOrder;

            SetInteractable(true);

            if (_viewAnimations != null)
            {
                await _viewAnimations.PlayIn();
            }
        }

        public async UniTask Hide()
        {
            if (!IsActive)
            {
                throw new InvalidOperationException("View is already hidden");
            }

            //Options = null;

            IsActive = false;

            SetInteractable(false);

            if (_viewAnimations != null)
            {
                await _viewAnimations.PlayOut();
            }
        }

        public async UniTask HideAndDestroy()
        {
            if (!IsActive)
            {
                return;
            }

            await Hide();

            Destroy(gameObject);
        }

        private void SetInteractable(bool interactable)
        {
            _canvasGroup.interactable = interactable;
            _canvasGroup.blocksRaycasts = interactable;
        }
    }
}