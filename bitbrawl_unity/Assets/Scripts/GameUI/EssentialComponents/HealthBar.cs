using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameUI.EssentialComponents
{
    public class HealthBar : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text _text;

        public void UpdateValue(string value)
        {
            _text.text = value;
        }
    }
}