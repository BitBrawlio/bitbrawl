using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GUINavigateButton : MonoBehaviour
{
    private GUIScreen parentScreen;
    [SerializeField]
    private GUIScreen navigateToScreen = default;

    void Start()
    {
        this.parentScreen = GetParentScreen(this.gameObject);
        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(NavigateToScreen);
        }
    }

    public void NavigateToScreen()
    {
        if (this.navigateToScreen != null)
        {
            if (this.parentScreen != null && !navigateToScreen.isPanel)
            {
                this.parentScreen.gameObject.SetActive(false);
            }
            this.navigateToScreen.gameObject.SetActive(true);
        }
    }

    private GUIScreen GetParentScreen(GameObject obj)
    {
        GUIScreen parentScreen = obj.GetComponent<GUIScreen>();
        if (parentScreen == null && obj.transform.parent != null)
        {
            return GetParentScreen(obj.transform.parent.gameObject);
        }
        return parentScreen;
    }
}
