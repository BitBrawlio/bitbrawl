using GameUI.ViewModels.Components;
using GameUI.Views.Components;
using GameUI.Views.Screens;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AIMenuController : MonoBehaviour
{
    public static AIMenuController Instance;
    public bool isAIBuild;

    private bool _isClickedOnBattleButton;
    private bool _isClickedOnQueueButton;
    private bool _isClickedOnCharacterButton;
    private bool _isClickedOnReadyButton;
    private bool _isClickedOnHomeButton;
    private bool _isClickedOnEnemyPlayerLeftTheRoomButton;
    private Coroutine _corClickLeaveButtonOnEnemyLeaveTheRoom;
    private Coroutine _corClickReadyButton;
    private Coroutine _corClickRandomCharacterButton;
    private bool _forceClosed = false;
    public void ResetAllButtons()
    {
        if (_corClickLeaveButtonOnEnemyLeaveTheRoom != null)
        {
            Debug.Log("_corClickLeaveButtonOnEnemyLeaveTheRoom stopped");
            StopCoroutine(_corClickLeaveButtonOnEnemyLeaveTheRoom);
        }
        if (_corClickReadyButton != null)
        {
            Debug.Log("_corClickReadyButton stopped");
            StopCoroutine(_corClickReadyButton);
        }
        if (_corClickRandomCharacterButton != null)
        {
            Debug.Log("_corClickRandomCharacterButton stopped");
            StopCoroutine(_corClickRandomCharacterButton);
        }
        _isClickedOnBattleButton = false;
        _isClickedOnQueueButton = false;
        _isClickedOnCharacterButton = false;
        _isClickedOnReadyButton = false;
        _isClickedOnHomeButton = false;
        _isClickedOnEnemyPlayerLeftTheRoomButton = false;
        
        PlayerPrefs.SetString("Username", $"Player[{System.Guid.NewGuid().ToString()[..8]}]");
        Debug.Log("All buttons reseted.");
    }

    public void PrepareToLeaveRoom()
    {
        Debug.Log("PrepareToLeaveRoom");
        Invoke("StartToLeaveRoom", 3);
    }

    public void StartToLeaveRoom()
    {
        var RoomScreenView = UnityEngine.Object.FindObjectOfType<GameUI.Views.Screens.RoomScreenView>();
        RoomScreenView._backButton.onClick.Invoke();
        ResetAllButtonsAfterDelay();
        Debug.Log("HEYY!!");
    }

    public void ResetAllButtonsAfterDelay()
    {
        int randomGroup = UnityEngine.Random.Range(0, 3);
        float randomSec = 0;
        if (randomGroup == 0)
        {
            randomSec = UnityEngine.Random.Range(10f, 28f);
        }
        else if (randomGroup == 1)
        {
            randomSec = UnityEngine.Random.Range(20f, 34f);
        }
        else if (randomGroup == 2)
        {
            randomSec = UnityEngine.Random.Range(8f, 14f);
        }
        Debug.Log(randomSec);
        StartCoroutine(ResetAllButtonsAfterDelayEnum(randomSec));
    }

    private IEnumerator ResetAllButtonsAfterDelayEnum(float waitTime)
    {
        bool done = false;
        while (true && done == false)
        {
            yield return new WaitForSeconds(waitTime);
            if (_corClickLeaveButtonOnEnemyLeaveTheRoom != null)
            {
                Debug.Log("_corClickLeaveButtonOnEnemyLeaveTheRoom stopped");
                StopCoroutine(_corClickLeaveButtonOnEnemyLeaveTheRoom);
            }
            if (_corClickReadyButton != null)
            {
                Debug.Log("_corClickReadyButton stopped");
                StopCoroutine(_corClickReadyButton);
            }
            if (_corClickRandomCharacterButton != null)
            {
                Debug.Log("_corClickRandomCharacterButton stopped");
                StopCoroutine(_corClickRandomCharacterButton);
            }
            _isClickedOnBattleButton = false;
            _isClickedOnQueueButton = false;
            _isClickedOnCharacterButton = false;
            _isClickedOnReadyButton = false;
            _isClickedOnHomeButton = false;
            _isClickedOnEnemyPlayerLeftTheRoomButton = false;
            PlayerPrefs.SetString("Username", $"Player[{System.Guid.NewGuid().ToString()[..8]}]");
            done = true;
        }
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        if (isAIBuild == false)
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (FindObjectOfType<GreetingMenuScreenView>())
        {
            if (_isClickedOnBattleButton == false)
            {
                var greetingsScreen = FindObjectOfType<GreetingMenuScreenView>();
                var battleButton = greetingsScreen.transform.Find("ScreenRoot").Find("BattleButtonBlock").GetChild(0).GetComponent<Button>();

                battleButton.onClick.Invoke();
                SetClickedOnBattleButton();
            }
        }
        
        if (_isClickedOnBattleButton)
        {
            if (FindObjectOfType<SelectGameMenuScreenView>())
            {
                if (_isClickedOnQueueButton == false)
                {
                    var selectGameMenuScreen = FindObjectOfType<SelectGameMenuScreenView>();
                    var queueButton = selectGameMenuScreen.transform.Find("MainButtonsBlock").Find("MatchmakingButton").Find("Root").Find("NormalStateBlock").GetComponent<Button>();
                    queueButton.onClick.Invoke();

                    _isClickedOnQueueButton = true;
                    Debug.Log("_isClickedOnQueueButton set to true!");
                }
            }
        }
        
        if (_isClickedOnQueueButton && _isClickedOnCharacterButton == false)
        {
            if (FindObjectOfType<RoomScreenView>())
            {
                if (_isClickedOnCharacterButton == false)
                {
                    Debug.Log("Starting ClickRandomCharacterButton coroutine");
                    _isClickedOnCharacterButton = true;
                    _corClickRandomCharacterButton = StartCoroutine(ClickRandomCharacterButton(UnityEngine.Random.Range(1f, 1.5f)));
                }
                Debug.Log("_isClickedOnCharacterButton is false!");
            }
        }
        else
        {
            //Debug.Log("Conditions are not match!" + _isClickedOnQueueButton + " - " + _isClickedOnCharacterButton);
        }

        if (FindObjectOfType<EndGameScreenView>())
        {
            if (_isClickedOnHomeButton == false)
            {
                string serverArg = "";
                //Force server select.
                //Autopick Region from Command Line Arguments
                string[] args = System.Environment.GetCommandLineArgs();
                for (int i = 0; i < args.Length; i++)
                {
                    if (args[i].Contains("-region"))
                    {
                        serverArg = " -region " + args[i + 1];
                        break;
                    }
                }

                if(!_forceClosed)
                {
                    System.Diagnostics.Process.Start(Application.dataPath.Replace("_Data", ".exe"), "-batchmode -nographics" + serverArg); //new program
                    Application.Quit(); //kill current process
                    _forceClosed = true;
                    return;
                }
                

                var endGameScreen = FindObjectOfType<EndGameScreenView>();
                var homeButton = endGameScreen.transform.Find("HomeButtonBlock").Find("SquareHomeButton")
                    .GetComponent<Button>();

                homeButton.onClick.Invoke();
                _isClickedOnHomeButton = true;

                //Invoke(nameof(ResetAllButtons), 1f);
            }
        }

        var SimplePopupView = FindObjectOfType<GameUI.Views.Popups.SimplePopupView>();
        if(SimplePopupView != null)
        {
            if(SimplePopupView._buttonText.text == "Main menu" && SimplePopupView._text.text == "The opponent left room")
            {
                if(!_isClickedOnEnemyPlayerLeftTheRoomButton)
                {
                    string serverArg = "";
                    //Force server select.
                    //Autopick Region from Command Line Arguments
                    string[] args = System.Environment.GetCommandLineArgs();
                    for (int i = 0; i < args.Length; i++)
                    {
                        if (args[i].Contains("-region"))
                        {
                            serverArg = " -region " + args[i + 1];
                            break;
                        }
                    }
                    Debug.Log("stop appplica");
                    Debug.Log(Application.dataPath.Replace("_Data", ".exe"));
                    if (!_forceClosed)
                    {
                        System.Diagnostics.Process.Start(Application.dataPath.Replace("_Data", ".exe"), "-batchmode -nographics" + serverArg); //new program
                        Application.Quit(); //kill current process
                        _forceClosed = true;
                        return;
                    }

                    //_corClickLeaveButtonOnEnemyLeaveTheRoom = StartCoroutine(ClickLeaveButtonOnEnemyLeaveTheRoom(UnityEngine.Random.Range(3f, 3.5f)));
                    //Debug.Log("Start coroutinee!!!");
                    //_isClickedOnEnemyPlayerLeftTheRoomButton = true;
                }
                
                //SimplePopupView._confirmButton.onClick.Invoke();
                //ResetAllButtons();
            }
        }
    }

    private IEnumerator ClickLeaveButtonOnEnemyLeaveTheRoom(float waitTime)
    {
        bool done = false;
        while (true && done == false)
        {
            yield return new WaitForSeconds(waitTime);
            ResetAllButtons();
            var SimplePopupView = FindObjectOfType<GameUI.Views.Popups.SimplePopupView>();
            if (SimplePopupView != null)
            {
                if (SimplePopupView._buttonText.text == "Main menu" && SimplePopupView._text.text == "The opponent left room")
                {
                    Debug.Log("Pressed to main menu!");
                    SimplePopupView._confirmButton.onClick.Invoke();
                }
            }
            done = true;
        }
    }

    private IEnumerator ClickRandomCharacterButton(float waitTime)
    {
        bool done = false;
        while (true && done == false)
        {
            yield return new WaitForSeconds(waitTime);
            var roomScreen = FindObjectOfType<RoomScreenView>();
            var buttons = roomScreen.transform.Find("RoomRoot").Find("CharactersPickBlock").Find("Buttons");
            var randomIndex = UnityEngine.Random.Range(0, 3);
            Debug.Log(buttons.GetChild(randomIndex).GetComponent<Button>().gameObject.name);
            buttons.GetChild(randomIndex).GetComponent<Button>().onClick.Invoke();

            Debug.Log("Starting ClickReadyButton coroutine");

            _corClickReadyButton = StartCoroutine(ClickReadyButton(UnityEngine.Random.Range(3f, 3.5f)));

            done = true;
        }
    }

    private void ClickReadyButton()
    {
        var roomScreen = FindObjectOfType<RoomScreenView>();
        var readyButton = roomScreen.transform.Find("ReadyButtonBlock").Find("ReadyButton");

        readyButton.GetComponent<Button>().onClick.Invoke();
        _isClickedOnReadyButton = true;
        //_isClickedOnCharacterButton = false;
    }

    private IEnumerator ClickReadyButton(float waitTime)
    {
        bool done = false;
        while (true && done == false)
        {
            yield return new WaitForSeconds(waitTime);
            var roomScreen = FindObjectOfType<RoomScreenView>();
            var readyButton = roomScreen.transform.Find("ReadyButtonBlock").Find("ReadyButton");

            readyButton.GetComponent<Button>().onClick.Invoke();
            _isClickedOnReadyButton = true;
            //_isClickedOnCharacterButton = false;
            done = true;
        }
    }

    private void SetClickedOnBattleButton()
    {
        _isClickedOnBattleButton = true;
    }

    private void SetClickedOnQueueButton()
    {
        _isClickedOnQueueButton = true;
    }

    private void SetClickedOnCharacterButton()
    {
        _isClickedOnCharacterButton = true;
    }

    private void SetClickedOnReadyButton()
    {
        _isClickedOnReadyButton = true;
    }

    private void SetClickedOnHomeButton()
    {
        _isClickedOnHomeButton = true;
    }
}