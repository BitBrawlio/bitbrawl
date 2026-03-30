using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameUI.Base;

public class TournamentSingleton : MonoBehaviour
{
    public static TournamentSingleton instance;
    [HideInInspector]
    public GameUI.ViewModels.Screens.TournamentScreenViewModel screenView;
    public CanvasGroup canvasGroup;
    public GameObject _tournamentUI;
    GameObject[] _subMenus;
    public GUITournamentListScreen listScreen;
    public GUITournamentHubScreen hubScreen;
    public GUISubmitResultScreen submitScreen;
    public GUITournamentInvitesScreen invitesScreen;
    public GUITournamentSeasonStatsScreen seasonStatsScreen;
    public UnityEngine.UI.Button backButton;
    [HideInInspector]
    public PopupsFactory popupsFactory;

    void Awake()
    {
        instance = this;
        DontDestroyOnLoad(this.gameObject);
        _subMenus = new GameObject[5];
        _subMenus[0] = listScreen.gameObject;
        _subMenus[1] = hubScreen.gameObject;
        _subMenus[2] = submitScreen.gameObject;
        _subMenus[3] = invitesScreen.gameObject;
        _subMenus[4] = seasonStatsScreen.gameObject;
    }

    public void SetupUI()
    {
        foreach(var menu in _subMenus)
        {
            menu.SetActive(false);
        }

    }

    public void SetActive(bool isActive, bool selectionMenu = false)
    {
        canvasGroup.alpha = (isActive ? 1 : 0);
        canvasGroup.interactable = isActive;
        canvasGroup.blocksRaycasts = isActive;
        if (selectionMenu && isActive)
        {
            SetupUI();
            listScreen.gameObject.SetActive(true);
        }
    }

    public bool IsActive()
    {
        return canvasGroup.blocksRaycasts;
    }

    public void ExitTournamentHub()
    {
        hubScreen.gameObject.SetActive(false);
        listScreen.gameObject.SetActive(true);
    }

    public void CloseTournament()
    {
        submitScreen.LeaveMatch();
        SetActive(false);
    }

}
