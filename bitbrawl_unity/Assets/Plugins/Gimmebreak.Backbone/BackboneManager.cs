using Gimmebreak.Backbone.Core;
using Gimmebreak.Backbone.GameSessions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Events;

[Serializable]
public class BackboneClientOnInitializeEvent : UnityEvent<BackboneClient>
{
}

[Serializable]
public class BackboneClientOnLoginEvent : UnityEvent<bool>
{
}

[Serializable]
public class BackboneClientOnLogoutEvent : UnityEvent
{
}

public class BackboneManager : MonoBehaviour, IBackboneClientCallbackHandler
{
    private BackboneClient client;
    private static BackboneManager instance;
    private static bool isInitalizing;

    [SerializeField]
    [Tooltip("Determine if client is auto initialized on start.")]
    private bool initializeOnStart = default;
    [SerializeField]
    [Tooltip("Determine if http errors should be written to console.")]
    private bool logHttpErrors = default;
    [Header("Events")]
    [SerializeField]
    [Tooltip("Event fired when client is successfully initialized.")]
    private BackboneClientOnInitializeEvent onInitialize = default;

    [Tooltip("Event fired when user is successfully logged in. The bool parameter indicates if login is fresh/new or reused.")]
    public BackboneClientOnLoginEvent onLogin;
    [Tooltip("Event fired when user is logged out.")]
    public BackboneClientOnLogoutEvent onLogout;
    [Tooltip("Event fired when user is Http Error.")]
    public BackboneClientOnLogoutEvent onHttpError;

    public static BackboneManager Instance { get { return BackboneManager.instance; } }
    public static BackboneClient Client { get { return BackboneManager.instance != null ? BackboneManager.instance.client : null; } }
    public static bool IsInitialized { get { return Client != null && Client.IsInitialized; } }
    public static bool IsUserLoggedIn { get { return IsInitialized && Client.IsUserLoggedIn; } }
    [HideInInspector]
    public string playerName;

    private void Awake()
    {
        if (BackboneManager.instance == null)
        {
            BackboneManager.instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Debug.LogWarning("BackboneManager already exists in the scene. Destroying redundant gameobject with BackboneManager script.");
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (this.initializeOnStart)
        {
            Initialize().Run(this);
        }
    }

    private void LogError(string message)
    {
        Debug.LogError(string.Format("Backbone client: {0}", message));
    }

    public static AsyncOperation<bool> Initialize()
    {
        return Initialize(null);
    }

    public static AsyncOperation<bool> Initialize(BackboneClientSetting setting)
    {
        return new AsyncOperation<bool>(InitializeRoutine(setting));
    }

    private static IEnumerator InitializeRoutine(BackboneClientSetting setting)
    {
        while (BackboneManager.isInitalizing)
        {
            yield return null;
        }
        if (BackboneManager.instance != null &&
            !IsInitialized)
        {
            BackboneManager.isInitalizing = true;
            AsyncOperation<BackboneClient> initializeOperation;
            if (setting == null)
            {
                initializeOperation = BackboneClient.Initialize(BackboneManager.instance);
            }
            else
            {
                initializeOperation = BackboneClient.Initialize(setting, BackboneManager.instance);
            }
            yield return initializeOperation;
            BackboneManager.isInitalizing = false;
            if (initializeOperation.ReturnValue == null)
            {
                Debug.LogError("Backbone client did NOT initialize successfully. Check console log for more info.");
            }
            yield return new AsyncOperation<bool>.Result(IsInitialized);
        }
        else if (IsInitialized)
        {
            yield return new AsyncOperation<bool>.Result(true);
        }
        yield return new AsyncOperation<bool>.Result(false);
    }

    public void OnHttpError(BackboneHttpResult httpResult)
    {
        if (this.logHttpErrors &&
            httpResult.HasError)
        {
            if (httpResult.ConnectionUnavailable)
            {
                LogError(string.Format("Could not finish request due to unavailable connection. (ErrorCode:{0} , ErrorMessage:{1})", httpResult.ErrorCode, httpResult.ErrorMessage));
            }
            else if (httpResult.IsNetworkError)
            {
                LogError(string.Format("Could not finish request due to network error. (ErrorCode:{0} , ErrorMessage:{1})", httpResult.ErrorCode, httpResult.ErrorMessage));
            }
            else if (httpResult.IsHttpError)
            {
                LogError(string.Format("Request finished with http error. (ErrorCode:{0} , ErrorMessage:{1}, ErrorReference:{2}, HttpStatus:{3})", httpResult.ErrorCode, httpResult.ErrorMessage, httpResult.ErrorReference, httpResult.ResponseCode));
            }
            this.onHttpError.Invoke();
        }
    }

    public void OnInitialize(BackboneClient client)
    {
        this.client = client;
        this.onInitialize.Invoke(client);
    }

    public void OnLogin(bool freshLogin)
    {
        this.onLogin.Invoke(freshLogin);
    }

    public void OnLogout()
    {
        this.onLogout.Invoke();
    }
}
