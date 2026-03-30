using TMPro;
using UniRx;
using UnityEngine;

namespace GameUI.EssentialComponents
{
    public class TextToDropdownBinder : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text _text;

        [SerializeField]
        private TMP_Dropdown _dropdown;

        private void Awake()
        {
            _text.text = _dropdown.options[_dropdown.value].text;
            _dropdown.onValueChanged.AsObservable()
                .Subscribe(value => _text.text = _dropdown.options[value].text)
                .AddTo(this);
        }
    }
}