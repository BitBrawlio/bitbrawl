using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameUI.EssentialComponents
{
    public class CountdownTimer : MonoBehaviour
    {
        [SerializeField] private Sprite[] timerImages;
        
        [SerializeField]
        private TMP_Text _timerText;

        [SerializeField]
        private string _format = @"mm\:ss";

        public void UpdateTimer(float timer,bool fromSprites)
        {
            if (fromSprites)
            {
                var time = TimeSpan.FromSeconds(timer);
                var spriteIndex = int.Parse(time.ToString(_format));
                if(spriteIndex > timerImages.Length-1) return;
                GetComponent<Image>().sprite = timerImages[spriteIndex];
            }
            else
            {
                _timerText.gameObject.SetActive(true);
                var time = TimeSpan.FromSeconds(timer);
                _timerText.text = time.ToString(_format);
            }
        }
    }
}