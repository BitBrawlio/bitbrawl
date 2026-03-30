using System;
using GameUI.Base;
using TMPro;
using UniRx;
using UnityEngine;
using GameUI.ViewModels.Components;

namespace GameUI.EssentialComponents
{
    public class GenericTimer : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text _timerText;
        [SerializeField]
        private TMP_Text _descrtiptionText;

        bool isActive;
        bool selfUpdate;
        float currentValue;

        private void Awake()
        {
            SetActive(false);
        }

        private void Update()
        {
            if (isActive && selfUpdate)
            {
                currentValue -= Time.deltaTime;
                UpdateText();
                if (currentValue < 0)
                {
                    SetActive(false);
                }
            }
        }

        public void StartTimer(float time)
        {
            currentValue = time;
            selfUpdate = true;
            SetActive(true);
        }

        public void SetActive(bool active)
        {
            isActive = active;
            gameObject.SetActive(active);
            if (!active) selfUpdate = false;
        }

        public void UpdateDescText(string newValue)
        {
            _descrtiptionText.text = newValue;
        }

        public void UpdateTimerText(string newValue)
        {
            _timerText.text = newValue;
        }

        void UpdateText()
        {
            float minutes = Mathf.FloorToInt(currentValue / 60);
            float seconds = Mathf.FloorToInt(currentValue % 60);
            _timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }

    }
}
