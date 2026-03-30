using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace GameUI.EssentialComponents
{
    public class TextToggleColor : MonoBehaviour
    {
        [SerializeField]
        private Toggle _toggle;

        [SerializeField]
        private TMP_Text _label;

        [SerializeField]
        private TMP_ColorGradient _activeColor;

        private void Awake()
        {
            _toggle.onValueChanged.AsObservable().Subscribe(OnToggleValueChanged).AddTo(this);
        }

        private void OnToggleValueChanged(bool value)
        {
            _label.enableVertexGradient = value;

            if (value)
            {
                _label.colorGradientPreset = _activeColor;
            }
            else
            {
                _label.color = Color.white;
            }
        }
    }
}