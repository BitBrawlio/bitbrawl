using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChangeTimerToSprite : MonoBehaviour
{
    [SerializeField] private Sprite[] timerSprites;
    private TextMeshProUGUI _livesText;
    [SerializeField]private Image livesImage;

    private void Awake()
    {
        _livesText = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        var currentText = int.Parse(_livesText.text);
        if(livesImage != null)
        {
            if(timerSprites.Length > currentText)
            {
                livesImage.sprite = timerSprites[currentText];
            }
        }
    }
}
