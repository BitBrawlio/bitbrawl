using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GUIWarningController : MonoBehaviour
{
    [SerializeField]
    private Text warningText = default;

    public void ShowWarning(string warningMessage)
    {
        this.gameObject.SetActive(true);
        this.warningText.text = warningMessage;
    }

    public void HideWarning()
    {
        this.gameObject.SetActive(false);
    }
}
