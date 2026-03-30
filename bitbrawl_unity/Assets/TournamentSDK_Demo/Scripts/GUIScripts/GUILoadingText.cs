using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GUILoadingText : MonoBehaviour
{
    private Text loadingText;
    private string[] loadingPhrases = new string[] {
        "Insert Coin to Continue",
        "Entering cheat codes",
        "Rushing B... database",
        "Pressing random buttons",
        "Spinning to win",
        "We don't need a healer for this, right?",
        "Wubba Lubba Dub Dub",
        "Dispatching carrier pigeons",
        "Carving data into stone",
        "Eating mom's spaghetti",
        "Stop Poking Me",
        "On Your Mark, Get Set... Bang",
        "Taming delivery horse",
        "Shovelling coal into the server",
        "Take a moment and win our lovely prizes",
        "It's still faster than you could draw it"
    };

    private void Awake()
    {
        this.loadingText = GetComponent<Text>();
    }

    private void OnEnable()
    {
        if (this.loadingText != null)
        {
            this.loadingText.text = this.loadingPhrases[Random.Range(0, this.loadingPhrases.Length)];
        }
    }
}
