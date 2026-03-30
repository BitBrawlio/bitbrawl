using System.Collections;
using UnityEngine;
using Gimmebreak.Backbone.Core;
using Gimmebreak.Backbone.User;

public class BackboneController : MonoBehaviour
{
    public static BackboneController instance;
    public BackboneClientSetting backboneClientSetting;
    
    // Start is called before the first frame update
    public string playerName = "player";

    private const string UNIQUE_ID_KEY = "uniqueID";

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        RunInitializeBackBone(); 
    }

    public void RunInitializeBackBone()
    {
        StartCoroutine(InitializeBackbone());
    }

    private IEnumerator InitializeBackbone()
    {
        if (BackboneManager.IsUserLoggedIn)
        {
            // Logout
            yield return BackboneManager.Client.Logout();
        }

        // start initialize async operation
        var initializeOperation = BackboneManager.Initialize(this.backboneClientSetting);
        yield return initializeOperation;

        // check result
        try
        {
            if (initializeOperation.ReturnValue)
            {
                LoginUser();
            }
            else
            {
                //failed initialization
            }
        }
        catch (System.Exception e)
        {
            Debug.Log(e.GetBaseException().Message);
        }

    }

    void LoginUser()
    {
        if (!BackboneManager.IsInitialized)
        {
            Debug.Log("Client is not initialized, cannot log in.");
        }
        if (string.IsNullOrEmpty(playerName))
        {
            Debug.Log("User nickname cannot be null or empty. Please enter valid nickname.");
            return;
        }
        StartCoroutine(LoginUserRoutine());
    }


    private IEnumerator LoginUserRoutine()
    {
        // this code added to replace previous static unique code with random string saved in playfab
        string prefixUnique = GetUniqueId();
        string uniqueId = prefixUnique + GetPlayerName();


        var loginOperation = BackboneManager.Client.Login(LoginProvider.Anonym(true, this.GetPlayerName(), uniqueId));
        yield return loginOperation;

        if (TournamentSingleton.instance != null) TournamentSingleton.instance.listScreen.AfterLogin();

        // check result
        try
        {
            if (loginOperation.ReturnValue != null && !loginOperation.ReturnValue.HasError)
            {
                // Logged in
            }
            else
            {
                // Not logged in
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError(e);
        }
    }

    // Prevents hijacking by checking its unique (random) id, for further development, make sure to change to specific unique id such as google and others
    private static string GetUniqueId()
    {
        if (!PlayerPrefs.HasKey(UNIQUE_ID_KEY))
            PlayerPrefs.SetString(UNIQUE_ID_KEY, GenerateRandomAlphaNumericString(128));
        
        return PlayerPrefs.GetString(UNIQUE_ID_KEY);
    }

    private string GetPlayerName()
    {
        playerName = BackboneManager.Instance.playerName;
        return playerName;
    }

    public void UpdatePlayerName(string newName)
    {
        playerName = newName;
        BackboneManager.Instance.playerName = newName;
        RunInitializeBackBone();
    }

    private static string GenerateRandomAlphaNumericString(int length)
    {
        System.Random random = new System.Random();
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder(length);

        for (int i = 0; i < length; i++)
        {
            int randomNumber = random.Next(chars.Length);
            stringBuilder.Append(chars[randomNumber]);
        }

        return stringBuilder.ToString();
    }
}
