using UnityEngine;
using UnityEngine.UI;

namespace GameUI.EssentialComponents
{
    public class ValueBar : MonoBehaviour
    {
        [SerializeField]
        private Image _fillingImage;

        public void UpdateValue(float value)
        {
            _fillingImage.fillAmount = value;
        }
    }
}