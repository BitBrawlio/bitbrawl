using TMPro;
using UnityEngine;

namespace GameUI.EssentialComponents
{
    public class InfoDisplayUI : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text _pingText;

        [SerializeField] 
        private TMP_Text _fpsText;

        private void Update()
        {
            if (QuantumRunner.Default)
            {
                var gameInstance = QuantumRunner.Default.Game;
                _pingText.text = gameInstance.Session.Stats.Ping.ToString();
            }

            _fpsText.text = ((int)(1.0f / Time.smoothDeltaTime)).ToString();
        }
    }
}