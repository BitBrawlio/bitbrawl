using GameUI.Base;
using GameUI.ViewModels.Components;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace GameUI.Views.Components
{
    public class PlayerTrackerView : MonoView<GamePlayerViewModel>
    {
        [SerializeField]
        private GameObject _rightArrow;

        [SerializeField]
        private GameObject _rightFrame;

        [SerializeField]
        private GameObject _leftArrow;

        [SerializeField]
        private GameObject _leftFrame;

        [SerializeField]
        private GameObject _upArrow;

        [SerializeField]
        private GameObject _upFrame;

        [SerializeField]
        private GameObject _downArrow;

        [SerializeField]
        private GameObject _downFrame;

        [SerializeField]
        private Image _characterIcon;

        protected override void OnBind(CompositeDisposable disposables)
        {
            bool IsOutOfBounds(Vector2 viewport)
            {
                return viewport.x < 0 || viewport.x > 1 || viewport.y < 0 || viewport.y > 1;
            }

            ViewModel.CharacterInfo
                .Select(c => c?.Icon)
                .Subscribe(icon => _characterIcon.sprite = icon)
                .AddTo(disposables);

            ViewModel.PositionInViewport
                .Select(IsOutOfBounds)
                .Subscribe(gameObject.SetActive)
                .AddTo(disposables);

            ViewModel.PositionInViewport.Subscribe(viewport =>
            {
                _rightArrow.SetActive(viewport.x > 1);
                _rightFrame.SetActive(viewport.x > 1);
                _leftArrow.SetActive(viewport.x < 0);
                _leftFrame.SetActive(viewport.x < 0);
                _upArrow.SetActive(viewport.y > 1);
                _upFrame.SetActive(viewport.y > 1);
                _downArrow.SetActive(viewport.y < 0);
                _downFrame.SetActive(viewport.y < 0);
            }).AddTo(disposables);

            ViewModel.PositionInViewport
                .SubscribeWithState2(GetComponent<RectTransform>(), transform.parent.GetComponent<RectTransform>(),
                    (viewportPosition, rt, parentRt) =>
                    {
                        var parentSize = parentRt.rect.size;
                        var halfSize = rt.rect.size / 2f;

                        var x = Mathf.Lerp(0, parentSize.x, viewportPosition.x);
                        var y = Mathf.Lerp(0, parentSize.y, viewportPosition.y);

                        x = Mathf.Clamp(x, halfSize.x, parentSize.x - halfSize.x);
                        y = Mathf.Clamp(y, halfSize.y, parentSize.y - halfSize.y);

                        var screenPosition = new Vector2(x, y);

                        rt.anchoredPosition = screenPosition;
                    }).AddTo(disposables);
        }
    }
}