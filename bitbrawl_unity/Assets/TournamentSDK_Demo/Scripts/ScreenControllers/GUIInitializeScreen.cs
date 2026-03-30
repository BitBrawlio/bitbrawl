using Gimmebreak.Backbone.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GUIInitializeScreen : GUIScreen
{
    private BackboneClientSetting demoSetting;

    [SerializeField]
    private InputField clientIdInput = default;
    [SerializeField]
    private Button initializeButton = default;
    [SerializeField]
    private GUIErrorController errorController = default;
    [SerializeField]
    private GameObject loadingIndicator = default;
    [SerializeField]
    private GUILoginScreen loginScreen = default;
    [SerializeField]
    private GUIMainScreen mainScreen = default;

    void Start()
    {
        this.errorController.HideError();
        this.initializeButton.gameObject.SetActive(true);
        this.clientIdInput.interactable = true;
        this.loadingIndicator.SetActive(false);
        demoSetting = Resources.Load<BackboneClientSetting>("BackboneClientSetting_demo");
        if (demoSetting == null)
        {
            this.initializeButton.gameObject.SetActive(false);
            this.errorController.ShowError("Client setting file is missig. Create BackboneClientSetting in Resource folder named 'BackboneClientSetting_demo'.");
        }
        else
        {
            this.clientIdInput.text = demoSetting.gameId;
        }
    }

    public void InitializeClient()
    {
        this.errorController.HideError();
        if (string.IsNullOrEmpty(this.clientIdInput.text))
        {
            this.errorController.ShowError("Game client ID cannot be null or empty. Please enter valid game client ID.");
            return;
        }
        StartCoroutine(InitializeClientRoutine());
    }

    private IEnumerator InitializeClientRoutine()
    {
        // deactivate inputs
        this.initializeButton.gameObject.SetActive(false);
        this.loadingIndicator.SetActive(true);
        this.clientIdInput.interactable = false;

        // start initialize async operation
        this.demoSetting.gameId = this.clientIdInput.text;
        var initializeOperation = BackboneManager.Initialize(this.demoSetting);
        yield return initializeOperation;

        // check result
        try
        {
            if (initializeOperation.ReturnValue)
            {
                this.gameObject.SetActive(false);
                if (BackboneManager.IsUserLoggedIn)
                {
                    Debug.Log("mainScreen SetActive");
                    this.mainScreen.gameObject.SetActive(true);
                }
                else
                {
                    this.loginScreen.gameObject.SetActive(true);
                }
            }
            else
            {
                this.errorController.ShowError("Initialization failed.");
            }
        }
        catch (System.Exception e)
        {
            this.errorController.ShowError(e.GetBaseException().Message);
            Debug.LogError(e);
        }

        // re-enable inputs
        this.initializeButton.gameObject.SetActive(true);
        this.loadingIndicator.SetActive(false);
        this.clientIdInput.interactable = true;
    }
}
