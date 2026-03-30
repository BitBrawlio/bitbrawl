using Gimmebreak.Backbone.Core;
using Gimmebreak.Backbone.Tournaments;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GUITournamentListScreen : GUIScreen
{
    [SerializeField]
    public GameObject content;
    [SerializeField]
    public GameObject currentTournamentTitle;
    [SerializeField]
    private GUITournamentList currentTournamentList = default;
    [SerializeField]
    public GameObject upcomingTournamentTitle;
    [SerializeField]
    private GUITournamentList upcomingTournamentList = default;
    [SerializeField]
    public GameObject pastTournamentTitle;
    [SerializeField]
    private GUITournamentList pastTournamentList = default;
    [SerializeField]
    private GameObject tournamentListContainer = default;
    [SerializeField]
    private GameObject loadingIndicator = default;
    [SerializeField]
    private GUITournamentHubScreen tournamentHubScreen = default;
    [SerializeField]
    private int showMaxPreviousTournamentMonth = 1;
    [SerializeField]
    private int showMaxNextTournamentMonth = 6;
    [SerializeField]
    private int showMaxFinished = 4;
    [SerializeField]
    private int showMaxUpcoming = 4;
    public Button refreshButton;

    private List<Tournament> currentList = new List<Tournament>();
    private List<Tournament> upcomingList = new List<Tournament>();
    private List<Tournament> pastList = new List<Tournament>();
    Coroutine currentCoroutine;

    private void OnEnable()
    {
        currentCoroutine = StartCoroutine(LoadTournamentList());
    }

    private void OnDisable()
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
            currentCoroutine = null;
        }
    }

    private IEnumerator LoadTournamentList()
    {
        // Hide list and show loading indicator
        this.tournamentListContainer.SetActive(false);
        this.loadingIndicator.SetActive(true);

        // Load tournaments
        yield return BackboneManager.Client.LoadTournamentList();
        var tempList = BackboneManager.Client.Tournaments.TournamentList.Where(tournament => tournament.Status != TournamentStatus.Canceled && tournament.Status != TournamentStatus.Finished).OrderBy(t => t.Time).Take(this.showMaxUpcoming).OrderBy(t => t.Time);

        //Initialize and show tournament list
        this.tournamentListContainer.SetActive(true);
        this.loadingIndicator.SetActive(false);
        this.currentTournamentList.gameObject.SetActive(true);
        this.currentList.Clear();
        this.upcomingList.Clear();
        this.pastList.Clear();
        this.currentList.AddRange(BackboneManager.Client.Tournaments.TournamentList.Where(tournament => (tournament.Time < ServerTime.UtcNow && tournament.Status != TournamentStatus.Canceled && tournament.Status != TournamentStatus.Finished) || tournament.Status == TournamentStatus.Running).OrderBy(t => t.Time).Take(this.showMaxUpcoming).OrderBy(t => t.Time));
        this.upcomingList.AddRange(BackboneManager.Client.Tournaments.TournamentList.Where(tournament => tournament.Status != TournamentStatus.Canceled && tournament.Status != TournamentStatus.Finished && tournament.Status != TournamentStatus.Running && tournament.Time > ServerTime.UtcNow).OrderBy(t => t.Time).Take(this.showMaxUpcoming).OrderBy(t => t.Time));
        this.pastList.AddRange(BackboneManager.Client.Tournaments.TournamentList.Where(tournament => tournament.Status == TournamentStatus.Finished || tournament.Status == TournamentStatus.Canceled).Take(this.showMaxFinished).OrderByDescending(t => t.Time));
        this.currentTournamentTitle.SetActive(this.currentList.Count > 0);
        this.currentTournamentList.InitializeList(this.currentList);
        this.currentTournamentList.RefreshList();
        this.upcomingTournamentTitle.SetActive(this.upcomingList.Count > 0);
        this.upcomingTournamentList.InitializeList(this.upcomingList);
        this.upcomingTournamentList.RefreshList();
        this.pastTournamentTitle.SetActive(this.pastList.Count > 0);
        this.pastTournamentList.InitializeList(this.pastList);
        this.pastTournamentList.RefreshList();
        currentCoroutine = null;
    }

    public void OpenTournamentHubScreen(Tournament tournament)
    {
        if (this.tournamentHubScreen != null)
        {
            this.gameObject.SetActive(false);
            this.tournamentHubScreen.Initialize(tournament.Id);
            this.tournamentHubScreen.gameObject.SetActive(true);
        }
    }

    public void ExitTournament()
    {
        TournamentSingleton.instance.SetActive(false);
    }

    public void DisableButtonRefresh(bool state)
    {
        refreshButton.gameObject.SetActive(!state);
    }

    public void RefreshDisable()
    {
        var currentList = content.GetComponentsInChildren<GUITournamentListItem>();

        foreach (var item in currentList)
        {
            item.gameObject.SetActive(false);
        }
        this.currentTournamentTitle.gameObject.SetActive(false);
        this.upcomingTournamentTitle.gameObject.SetActive(false);
        this.pastTournamentTitle.gameObject.SetActive(false);
    }

    public void RefreshList() 
    {
        // initialize to update tournament list data
        BackboneController.instance.RunInitializeBackBone();
    }

    public void AfterLogin() // get tournament list after relogin
    {
        if (currentCoroutine == null && gameObject.activeInHierarchy)
        {
            currentCoroutine = StartCoroutine(LoadTournamentList());
        }
    }

}
