using System;
using TMPro;
using UnityEngine;

namespace GameUI.EssentialComponents
{
    public class TextSetter : MonoBehaviour
    {
        [SerializeField]
        private string _text;

        [SerializeField]
        private TMP_Text[] _destinations;

        private void OnValidate()
        {
            SetText(_text);
        }

        public void SetText(string text)
        {
            if (_destinations == null || _destinations.Length == 0)
            {
                return;
            }

            Array.ForEach(_destinations, t =>
            {
                if (t != null)
                {
                    t.SetText(text);
                }
            });
        }
    }
}