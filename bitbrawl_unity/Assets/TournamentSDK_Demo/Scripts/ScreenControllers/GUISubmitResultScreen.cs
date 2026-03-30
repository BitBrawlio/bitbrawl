using Gimmebreak.Backbone.GameSessions;
using Gimmebreak.Backbone.Tournaments;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GUISubmitResultScreen : MonoBehaviour
{

    private Tournament tournament;
    private TournamentMatch match;
    private GameSession gameSession;
    private bool isSubmitting;
    private bool enableAutoSubmit;

    [SerializeField]
    private Text titleStatus = default;
    [SerializeField]
    private GameObject progressIndicator = default;
    [SerializeField]
    private Text progressIndicatoStatus = default;
    [SerializeField]
    private Button submitButton = default;
    [SerializeField]
    private Button leaveButton = default;
    [SerializeField]
    private Text buttonStatus = default;
    [SerializeField]
    private GUITimer autoSubmitTimer = default;
    [SerializeField]
    private GUITournamentHubScreen tournamentHubScreen = default;

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        this.tournament = null;
        this.match = null;
        this.gameSession = null;
    }

    private void Update()
    {
        if (this.enableAutoSubmit &&
            this.autoSubmitTimer.Countdown == TimeSpan.Zero)
        {
            SubmitResult();
        }
    }

    public void Initialize(Tournament tournament, TournamentMatch match, GameSession gameSession)
    {
        this.tournament = tournament;
        this.match = match;
        this.gameSession = gameSession;
        BindData();
    }

    private void BindData()
    {
        bool isMatchFinished = this.match.Status == TournamentMatchStatus.MatchFinished || this.match.Status == TournamentMatchStatus.Closed;
        if (this.titleStatus != null)
        {
            if (isMatchFinished)
            {
                this.titleStatus.text = string.Format("<b>Match</b> <color=#57C2F2>| BO{0} series | Finished</color>", this.match.MaxGameCount);
            }
            else
            {
                this.titleStatus.text = string.Format("<b>Match</b> <color=#57C2F2>| BO{0} series | Game {1}</color>", this.match.MaxGameCount, this.match.CurrentGameCount + 1);
            }
        }
        if (this.progressIndicator != null) this.progressIndicator.SetActive(!isMatchFinished);
        if (this.progressIndicatoStatus != null) this.progressIndicatoStatus.text = "Simulating mocked game session, pew pew pew...";
        if (this.submitButton != null)
        {
            this.submitButton.gameObject.SetActive(!isMatchFinished);
            this.submitButton.interactable = !this.isSubmitting;
        }
        if (this.leaveButton != null)
        {
            this.leaveButton.gameObject.SetActive(isMatchFinished);
        }
        if (this.buttonStatus != null &&
            this.autoSubmitTimer != null)
        {
            if (!isMatchFinished)
            {
                Debug.Log("Match Start: " + this.tournament.GetMatchStartDeadline(this.match));
                Debug.Log("Match NextGame Deadline: " + this.tournament.GetMatchNextGameFinishDeadline(this.match));
                Debug.Log("Match Deadline: " + this.match.Deadline);
                this.autoSubmitTimer.StartCountdown("Auto submit in {0}", this.tournament.GetMatchNextGameFinishDeadline(this.match), this.buttonStatus);
                this.enableAutoSubmit = true;
            }
            else
            {
                this.buttonStatus.text = "Match is finished, you can leave.";
                this.autoSubmitTimer.StopCountdown();
            }
        }
    }

    public void SubmitResult()
    {
        StartCoroutine(SubmitResultRoutine());
    }

    public void LeaveMatch()
    {
        if (this.tournamentHubScreen != null && this.gameObject.activeSelf)
        {
            this.tournamentHubScreen.Initialize(tournament.Id);
            this.tournamentHubScreen.gameObject.SetActive(true);
            this.gameObject.SetActive(false);
        }
    }

    private IEnumerator SubmitResultRoutine()
    {
        if (!this.isSubmitting && 
            this.gameSession != null)
        {
            TournamentSingleton.instance.popupsFactory.OpenPopup<GameUI.Views.Popups.ConnectionPopupView, string>(string.Format("Submitting Result"));
            this.enableAutoSubmit = false;
            this.isSubmitting = true;
            BindData();
            this.gameSession.PlayDate = DateTime.UtcNow;
            this.gameSession.PlayTime = (decimal)TimeSpan.FromSeconds(73).TotalSeconds;

            var replayData = System.Text.Encoding.UTF8.GetBytes("This represents dummy replay data.");

            if (this.progressIndicatoStatus != null) this.progressIndicatoStatus.text = "Submitting game session result...";
            yield return BackboneManager.Client.SubmitGameSession(this.gameSession, replayData);
            this.gameSession = null;

            if (this.progressIndicatoStatus != null) this.progressIndicatoStatus.text = "Updating tournament status...";
            yield return BackboneManager.Client.LoadTournament(this.tournament);

            if (this.match.Status != TournamentMatchStatus.MatchFinished && 
                this.match.Status != TournamentMatchStatus.Closed &&
                this.match.MaxGameCount > this.match.CurrentGameCount)
            {
                if (this.progressIndicatoStatus != null) this.progressIndicatoStatus.text = "Creating next game session...";
                var createGameSessionOperation = BackboneManager.Client.CreateGameSession(this.match.GetCheckInTeamUsers(), this.match.Id);
                yield return createGameSessionOperation;
                this.gameSession = createGameSessionOperation.ReturnValue;
                this.enableAutoSubmit = true;
            }

            this.isSubmitting = false;
            BindData();
            TournamentSingleton.instance.popupsFactory.ClosePopup<GameUI.Views.Popups.ConnectionPopupView>();
        }
    }

    private void AssignRandomPlaces(GameSession gameSession)
    {
        List<int> places = new List<int>(gameSession.Users.Count);
        for (int i = 0; i < gameSession.Users.Count; i++)
        {
            places.Add(i + 1);
        }
        UnityEngine.Random.InitState((int)gameSession.Id);
        for (int i = 0; i < gameSession.Users.Count; i++)
        {
            var rndIndex = UnityEngine.Random.Range(0, places.Count);
            gameSession.SetPlace(gameSession.Users[i].UserId, places[rndIndex]);
            places.RemoveAt(rndIndex);
        }
    }
}
