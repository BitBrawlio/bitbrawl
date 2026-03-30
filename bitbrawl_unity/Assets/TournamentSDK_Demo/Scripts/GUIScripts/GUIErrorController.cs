using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GUIErrorController : MonoBehaviour
{
    [SerializeField]
    private Text errorText = default;

    public void ShowError(string errorMessage)
    {
        this.gameObject.SetActive(true);
        this.errorText.text = errorMessage;
    }

    public void HideError()
    {
        this.gameObject.SetActive(false);
    }
}
