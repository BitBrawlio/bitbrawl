using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GUILoginScreen : GUIScreen
{
    [SerializeField]
    private InputField nicknameInput = default;
    [SerializeField]
    private Button loginButton = default;
    [SerializeField]
    private GUIErrorController errorController = default;
    [SerializeField]
    private GameObject loadingIndicator = default;
    [SerializeField]
    private GUIMainScreen mainScreenController = default;

    void Start()
    {
        this.errorController.HideError();
        this.loginButton.gameObject.SetActive(true);
        this.nicknameInput.interactable = true;
        this.loadingIndicator.SetActive(false);
    }

    public void LoginUser()
    {
        this.errorController.HideError();
        if (!BackboneManager.IsInitialized)
        { 
            this.errorController.ShowError("Client is not initialized, cannot log in.");
            return;
        }
        if (string.IsNullOrEmpty(this.nicknameInput.text))
        {
            this.errorController.ShowError("User nickname cannot be null or empty. Please enter valid nickname.");
            return;
        }
        StartCoroutine(LoginUserRoutine());
    }

    private IEnumerator LoginUserRoutine()
    {
        // deactivate inputs
        this.loginButton.gameObject.SetActive(false);
        this.loadingIndicator.SetActive(true);
        this.nicknameInput.interactable = false;

        // arbitrary unique id for anonym login provider
        var uniqueId = "1000000000000000000000000000000000000000000000000000000000000001" + this.nicknameInput.text;
        var loginOperation = BackboneManager.Client.Login(Gimmebreak.Backbone.User.LoginProvider.Anonym(true, this.nicknameInput.text, uniqueId));
        yield return loginOperation;

        // check result
        try
        {
            if (!loginOperation.ReturnValue.HasError)
            {
                this.gameObject.SetActive(false);
                Debug.Log("mainScreenController SetActive");
                this.mainScreenController.gameObject.SetActive(true);
            }
            else
            {
                this.errorController.ShowError(loginOperation.ReturnValue.ErrorMessage);
            }
        }
        catch (System.Exception e)
        {
            this.errorController.ShowError(e.GetBaseException().Message);
            Debug.LogError(e);
        }

        // re-enable inputs
        this.loginButton.gameObject.SetActive(true);
        this.loadingIndicator.SetActive(false);
        this.nicknameInput.interactable = true;
    }
}
