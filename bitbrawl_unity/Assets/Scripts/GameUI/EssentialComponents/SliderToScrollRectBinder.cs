using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace GameUI.EssentialComponents
{
    public class SliderToScrollRectBinder : MonoBehaviour
    {
        [SerializeField]
        private Slider _slider;

        [SerializeField]
        private ScrollRect _scrollRect;

        private async void OnEnable()
        {
            _slider.onValueChanged.AddListener(OnSliderValueChanged);
            _scrollRect.onValueChanged.AddListener(OnScrollRectValueChanged);

            await UniTask.Yield();

            if (isActiveAndEnabled)
            {
                OnScrollRectValueChanged(default);
            }
        }

        private void OnDisable()
        {
            _slider.onValueChanged.RemoveListener(OnSliderValueChanged);
        }

        private void OnSliderValueChanged(float value)
        {
            switch (_slider.direction)
            {
                case Slider.Direction.TopToBottom:
                    _scrollRect.verticalNormalizedPosition = 1f - value;
                    break;
                case Slider.Direction.LeftToRight:
                    _scrollRect.horizontalNormalizedPosition = 1f - value;
                    break;
                case Slider.Direction.RightToLeft:
                    _scrollRect.horizontalNormalizedPosition = value;
                    break;
                case Slider.Direction.BottomToTop:
                    _scrollRect.verticalNormalizedPosition = value;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void OnScrollRectValueChanged(Vector2 _)
        {
            switch (_slider.direction)
            {
                case Slider.Direction.TopToBottom:
                    _slider.value = 1f - _scrollRect.verticalNormalizedPosition;
                    break;
                case Slider.Direction.LeftToRight:
                    _slider.value = 1f - _scrollRect.horizontalNormalizedPosition;
                    break;
                case Slider.Direction.RightToLeft:
                    _slider.value = _scrollRect.horizontalNormalizedPosition;
                    break;
                case Slider.Direction.BottomToTop:
                    _slider.value = _scrollRect.verticalNormalizedPosition;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}