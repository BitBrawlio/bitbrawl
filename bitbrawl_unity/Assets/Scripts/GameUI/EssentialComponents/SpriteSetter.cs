using System;
using UnityEngine;
using UnityEngine.UI;

namespace GameUI.EssentialComponents
{
    public class SpriteSetter : MonoBehaviour
    {
        [SerializeField]
        private Sprite _sprite;

        [SerializeField]
        private Image[] _destinations;

        private void OnValidate()
        {
            SetSprite(_sprite);
        }

        public void SetSprite(Sprite sprite)
        {
            if (_destinations == null || _destinations.Length == 0)
            {
                return;
            }

            Array.ForEach(_destinations, image =>
            {
                if (image != null)
                {
                    image.sprite = sprite;
                }
            });
        }
    }
}