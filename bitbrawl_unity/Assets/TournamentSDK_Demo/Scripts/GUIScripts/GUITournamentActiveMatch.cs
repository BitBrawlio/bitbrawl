using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Gimmebreak.Backbone.Core;
using Gimmebreak.Backbone.Tournaments;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using GameUI.EssentialComponents;

public class GUITournamentActiveMatch : GUITournamentComponent
{
    public TextMeshProUGUI textPlayer1;
    public TextMeshProUGUI textPlayer2;

    private WaitForSeconds waitForSetReady = new WaitForSeconds(5);
    private List<GUITournamentMatchTeamListItem.TournamentMatchTeamItem> teams = new List<GUITournamentMatchTeamListItem.TournamentMatchTeamItem>();
    private ITournamentHubController hubController;
    private TournamentMatch match;
    private bool isEnabled;

    private TournamentHubStatus _hubStatus;
    private TournamentHubMatchStatus _hubMatchStatus;


    [SerializeField]
    private GenericTimer hubTimerMatch = default;
    [SerializeField]
    private GenericTimer waitingTimerMatch = default;
    [SerializeField]
    private Text titleStatus = default;
    [SerializeField]
    private Button playButton = default;
    [SerializeField]
    private Button watchButton = default;
    [SerializeField]
    private TextMeshProUGUI playButtonStatus = default;
    [SerializeField]
    private GameObject winningDisplay = default;
    [SerializeField]
    private GameObject activeMatchContainer = default;
    private GameObject ActiveMatchContainer { get { return activeMatchContainer; } }
    [SerializeField]
    private GameObject contentContainer = default;
    [SerializeField]
    private GameObject showGroupContainer = default;
    [SerializeField]
    private GameObject loadingIndicator = default;
    [SerializeField]
    private Text loadingIndicatorStatus = default;
    [SerializeField]
    private GameObject matchStatusIndicator = default;
    [SerializeField]
    private Text matchStatus = default;
    [SerializeField]
    private GUITimer matchTimer = default;
    [SerializeField]
    private GUIWarningController warning = default;
    [SerializeField]
    private GUITournamentMatchTeamListItem myTeam = default;
    //[SerializeField]
    private TournamentMatchCallbackHandler matchHandler = TournamentMatchCallbackHandler.instance;
    [SerializeField]
    private GUITournamentMatchTeamList teamList = default;
    [SerializeField]
    private GUITimer loadingIndicatorTimer = default;

    [SerializeField]
    private TournamentMatchActionEvent onTournamentMatchJoin = default;
    [SerializeField]
    private TournamentMatchActionEvent onTournamentMatchLeave = default;

    public bool isWatch = false;

    private Rect windowRect = new Rect(20, 20, 400, 400);
    private Rect resizeHandleRect;
    // Flag to indicate whether the window is being resized
    private bool isResizing = false;

    // Resize handle size
    private const float ResizeHandleSize = 10f;

    private Coroutine checkInDeadlineCoroutine;
    private Coroutine checkDeadlineWaitingMatch;

    private void OnEnable()
    {
        textPlayer1.text = "(No Player)";
        textPlayer2.text = "(No Player)";
        this.PlayButtonSetEnable(false);
        this.watchButton.gameObject.SetActive(false);
    }

#if UNITY_EDITOR
    private void OnGUI()
    {
        windowRect = GUI.Window(0, windowRect, DebugWindowFunction, "Debug Window");
        // Draw the resizing handle in the bottom-right corner
        resizeHandleRect = new Rect(windowRect.x + windowRect.width - ResizeHandleSize, windowRect.y + windowRect.height - ResizeHandleSize, ResizeHandleSize, ResizeHandleSize);
        GUI.Box(resizeHandleRect, GUIContent.none);
        EditorGUIUtility.AddCursorRect(resizeHandleRect, MouseCursor.ResizeUpLeft);

        // Handle resizing events
        HandleResizeEvents(resizeHandleRect);
    }

    void HandleResizeEvents(Rect resizeHandleRect)
    {

        Event currentEvent = Event.current;

        switch (currentEvent.type)
        {
            case EventType.MouseDown:
                if (resizeHandleRect.Contains(currentEvent.mousePosition))
                {
                    isResizing = true;
                    currentEvent.Use();
                }
                break;

            case EventType.MouseUp:
                isResizing = false;
                break;

            case EventType.MouseDrag:
                if (isResizing)
                {
                    windowRect.width = Mathf.Max(currentEvent.mousePosition.x - windowRect.x, 50);
                    windowRect.height = Mathf.Max(currentEvent.mousePosition.y - windowRect.y, 50);
                    currentEvent.Use();
                }
                break;
        }
    }

    void DebugWindowFunction(int windowID)
    {
        if (this.hubController == null) return;

        // Display the fields from the class
        GUILayout.Label("Hub Status : " + _hubStatus);
        GUILayout.Label("hubMatchStatus : " + _hubMatchStatus);

        var tempTournament = this.hubController.Tournament;

        if (tempTournament == null)
        {
            GUILayout.Label("Tournament not found");
        }
        else
        {
            GUILayout.Label($"IsConnectedToGameServerNetwork : {this.hubController.IsConnectedToGameServerNetwork}");
            GUILayout.Label($"tournament.PhaseId : {tempTournament.CurrentPhaseId}");
            GUILayout.Label($" this.hubController.Tournament.PhaseCount : {tempTournament.PhaseCount}");
            GUILayout.Label($"tournament status : {tempTournament.Status} ");
            GUILayout.Label($"tournament CurrentPhaseStarted : {tempTournament.CurrentPhaseStarted} ");
            GUILayout.Label($"tournament GetCurrentTournamentPhase : {tempTournament.GetCurrentTournamentPhase()} ");
            GUILayout.Label($"tournament RoundCount : {tempTournament.RoundCount}");
        }


        var tempMatch = tempTournament.UserActiveMatch;

        if (tempMatch == null)
        {
            GUILayout.Label("No Active match");

        }
        else
        {
            GUILayout.Label($"match.Status : {tempMatch.Status}");
            GUILayout.Label($"match.PhaseId : {tempMatch.PhaseId}");
            GUILayout.Label($"match user count :{tempMatch.Users.Count}");
            GUILayout.Label($"match RoundId : {tempMatch.RoundId}");

        }


        GUI.DragWindow();
    }
#endif




    private void OnDisable()
    {
        this.hubController = null;
        this.match = null;
        SetComponentActive(false);

        watchButton.gameObject.SetActive(false);
        isWatch = false;
        if (checkDeadlineWaitingMatch != null) EndWaitingMatchCountDown();
        TournamentEndTimer();
    }

    private IEnumerator SetUserReadyRoutine()
    {
        while (isActiveAndEnabled)
        {
            if (this.hubController != null &&
                this.hubController.Status == TournamentHubStatus.WaitingForUserReadyConfirmation &&
                this.hubController.Tournament.PartySize > 1 &&
                !this.hubController.Tournament.Party.IsPartyLeader)
            {
                this.hubController.SetUserReady();
            }
            yield return this.waitForSetReady;
        }


    }

    private void DisablePlayButton()
    {
        EndCoroutineCheckInDeadline();

        this.PlayButtonSetEnable(false);
    }

    private IEnumerator CheckForCheckInDeadline(DateTime checkInDeadline)
    {
        hubTimerMatch.SetActive(true);
        var userActiveMatch = this.hubController.Tournament.UserActiveMatch;

        while (checkInDeadline > ServerTime.UtcNow)
        {
            yield return new WaitForSeconds(1);

            checkInDeadline = TournamentMatchHandler.instance.CalculateMatchCheckinDeadline(this.hubController.Tournament.UserActiveMatch, this.hubController.Tournament);

            TimeSpan timeSpan = checkInDeadline - ServerTime.UtcNow;
            if (timeSpan.TotalSeconds >= 0)
            {
                hubTimerMatch.UpdateTimerText(timeSpan.Minutes.ToString("00") + ":" + timeSpan.Seconds.ToString("00"));
            }
            else
                hubTimerMatch.UpdateTimerText("00:00");
        }


        if (!userActiveMatch.IsTeamFullyCheckedIn(GetUserTeamId(userActiveMatch)))
        {
            DisablePlayButton();
            this.playButtonStatus.text = "Missed checkin deadline";
        }
        EndCheckInDeadline();
    }

    void EndCoroutineCheckInDeadline(bool condition = true)
    {
        if (checkInDeadlineCoroutine != null && condition)
        {
            StopCoroutine(checkInDeadlineCoroutine);
            checkInDeadlineCoroutine = null;
            EndCheckInDeadline();
        }
    }


    void EndCheckInDeadline()
    {
        hubTimerMatch.SetActive(false);
        if (this.hubController != null)
            this.hubController.RefreshActiveMatch();
    }

    IEnumerator TimerWaitingMatchCountDown(DateTime deadline, string descriptionText)
    {
        waitingTimerMatch.SetActive(true);
        waitingTimerMatch.UpdateDescText(descriptionText);

        var gap = deadline - ServerTime.UtcNow;

        while (gap.TotalSeconds > 0)
        {
            yield return new WaitForSeconds(0.01f);

            gap = deadline - ServerTime.UtcNow;

            if (gap.TotalSeconds >= 0)
            {
                waitingTimerMatch.UpdateTimerText(gap.Minutes.ToString("00") + ":" + gap.Seconds.ToString("00"));
            }
            else
                waitingTimerMatch.UpdateTimerText("00:00");
        }

        EndWaitingMatchCountDown();
        yield return null;
    }

    void EndWaitingMatchCountDown()
    {
        waitingTimerMatch.SetActive(false);
        checkDeadlineWaitingMatch = null;
        if (this.hubController != null)
            this.hubController.RefreshActiveMatch();
    }

    private void BindDataPlayButton()
    {
        if (this.hubController != null)
        {
            bool isSignedUp = this.hubController.Tournament.Invite != null &&
                              this.hubController.Tournament.Invite.Status == TournamentUserStatus.Confirmed &&
                              this.hubController.Tournament.Party.PartyUsers.Count == this.hubController.Tournament.PartySize;
            isWatch = !isSignedUp;

            // validate if play button need to be show or not
            this.PlayButtonSetEnable(false);
            this.watchButton.gameObject.SetActive(false);
            this.winningDisplay.SetActive(false);
            switch (this.hubController.Status)
            {
                case TournamentHubStatus.RegistrationClosed:
                case TournamentHubStatus.RegistrationOpening:
                    if (this.playButtonStatus != null) this.playButtonStatus.text = "Registration has not opened yet, come back later to sign up for this tournament.";
                    break;
                case TournamentHubStatus.RegistrationOpened:
                case TournamentHubStatus.RegistrationClosing:
                case TournamentHubStatus.WaitingForTournamentStart:
                    if (this.playButton != null)
                    {
                        this.PlayButtonSetEnable(isSignedUp);
                    }
                    if (isSignedUp)
                    {
                        if (this.playButtonStatus != null) this.playButtonStatus.text = "You are all set, just wait or come back when tournament begins.";
                    }
                    else
                    {
                        if (this.playButtonStatus != null) this.playButtonStatus.text = "Tournament has not started yet.";
                    }
                    break;
                case TournamentHubStatus.Starting:
                    if (this.playButton != null)
                    {
                        this.PlayButtonSetEnable(isSignedUp);
                    }
                    if (isSignedUp)
                    {
                        if (this.playButtonStatus != null) this.playButtonStatus.text = "Room is being created, you'll be able to join shortly.";
                    }
                    else
                    {
                        if (this.playButtonStatus != null) this.playButtonStatus.text = "Tournament has not started yet.";
                    }
                    break;
                case TournamentHubStatus.Started:
                    if (this.playButton != null)
                    {
                        this.PlayButtonSetEnable(isSignedUp);
                    }
                    if (this.playButtonStatus != null)
                    {
                        if (isSignedUp)
                        {
                            this.playButtonStatus.text = "Room is being created, you'll be able to join shortly.";
                        }
                        else
                        {
                            this.playButtonStatus.text = "Tournament has not started yet.";
                        }
                    }
                    break;
                case TournamentHubStatus.MatchInProgress:
                    if (isSignedUp)
                    {
                        var checkInDeadline = TournamentMatchHandler.instance.CalculateMatchCheckinDeadline(this.hubController.Tournament.UserActiveMatch, this.hubController.Tournament);

                        //check if missed deadline, or knockedout
                        var tournament = this.hubController.Tournament;
                        var userActiveMatch = tournament.UserActiveMatch;
                        TournamentPhase phase = tournament.GetTournamentPhaseById(this.hubController.Tournament.CurrentPhaseId);

                        if (checkInDeadline < ServerTime.UtcNow && !userActiveMatch.IsTeamFullyCheckedIn(GetUserTeamId(userActiveMatch)))
                        {
                            DisablePlayButton();
                            this.playButtonStatus.text = "Missed checkin deadline";
                        }
                        else if (IsUserKnockedOut(tournament, phase))
                        {
                            DisablePlayButton();
                            this.playButtonStatus.text = "You have been eliminated";
                        }
                        else 
                        {
                            this.PlayButtonSetEnable(true, true); 

                            checkInDeadlineCoroutine = StartCoroutine(CheckForCheckInDeadline(checkInDeadline));
                        }

                    }
                    else
                    {
                        // set enable watch button here
                        //this.playButtonStatus.text = "Tournament is in progress. You can watch the tournament#";
                        /*this.watchButton.gameObject.SetActive(true);
                        this.watchButton.interactable = true;*/
                    }
                    this.playButtonStatus.text = "Tournament is in progress.#";
                    break;
                case TournamentHubStatus.WaitingForUserReadyConfirmation:
                case TournamentHubStatus.ResolvingPartiallyFilledMatch:
                case TournamentHubStatus.ClosingOverdueMatch:
                    if (isSignedUp)
                    {
                        if (this.hubController.Status == TournamentHubStatus.WaitingForUserReadyConfirmation)
                        {
                            if (!this.hubController.IsUserReadyForMatch(BackboneManager.Client.User.UserId))
                            {
                                this.hubController.SetUserReady();
                            }
                        }

                        if (this.playButton != null)
                        {
                            var tournament = this.hubController.Tournament;
                            TournamentPhase phase = tournament.GetTournamentPhaseById(this.hubController.Tournament.CurrentPhaseId);
                            if (IsUserKnockedOut(tournament, phase))
                            {
                                if (this.playButtonStatus != null) this.playButtonStatus.text = "You have been eliminated";
                            }
                            else
                            {
                                this.PlayButtonSetEnable(true, true);

                                if (this.playButtonStatus != null) this.playButtonStatus.text = "Join your match, not being present in match lobby can lead to autolose.";
                            }
                        }
                    }
                    break;
                case TournamentHubStatus.WaitingForNextPhase:
                    if (this.playButton != null)
                    {
                        this.PlayButtonSetEnable(isSignedUp, isSignedUp);
                    }
                    if (this.playButtonStatus != null) this.playButtonStatus.text = "Current phase is about to finish, next phase will start shortly.";
                    break;
                case TournamentHubStatus.KickedOutByAdmin:
                    if (this.playButton != null) this.PlayButtonSetEnable(false);
                    if (this.playButtonStatus != null) this.playButtonStatus.text = "You have been kicked out by administrators.";
                    break;
                case TournamentHubStatus.WaitingForTournamentToFinish:
                case TournamentHubStatus.Finishing:
                case TournamentHubStatus.Finished:
                    if (this.playButton != null) this.PlayButtonSetEnable(false);
                    if (this.playButtonStatus != null) this.playButtonStatus.text = string.Empty;
                    if (this.hubController.Tournament.Winner != null && this.hubController.Tournament.Winner.Users.Count >= 1)
                    {
                        foreach (var user in this.hubController.Tournament.Winner.Users)
                        {
                            if (user.UserId == BackboneManager.Client.User.UserId)
                            {
                                this.winningDisplay.SetActive(true);
                                break;
                            } 
                        }
                    }
                    break;
                default:
                    break;
            }
        }
    }

    private void BindDataTournamentMatch()
    {
        if (this.match != null)
        {
            TournamentMatch.User myUser = this.match.GetMatchUserById(BackboneManager.Client.User.UserId);
            if (myUser != null)
            {
                if (this.myTeam != null)
                {
                    this.myTeam.gameObject.SetActive(true);
                    this.myTeam.BindData(new GUITournamentMatchTeamListItem.TournamentMatchTeamItem()
                    {
                        controller = this.hubController,
                        tournamentId = this.hubController.Tournament.Id,
                        tournamentMatchId = this.match.Id,
                        teamId = myUser.TeamId
                    });
                }
                if (this.teamList != null)
                {
                    this.teams.Clear();
                    this.teams.AddRange(
                        this.match.Users
                            .Where(user => user.TeamId != myUser.TeamId)
                            .Select(user => user.TeamId)
                            .Distinct()
                            .Select(teamId => new GUITournamentMatchTeamListItem.TournamentMatchTeamItem()
                            {
                                controller = this.hubController,
                                tournamentId = this.hubController.Tournament.Id,
                                tournamentMatchId = this.match.Id,
                                teamId = teamId
                            }));
                    this.teamList.InitializeList(this.teams);
                }
            }
            else
            {
                if (this.myTeam != null)
                {
                    this.myTeam.gameObject.SetActive(false);
                }
                if (this.teamList != null)
                {
                    this.teams.Clear();
                    this.teams.AddRange(
                        this.match.Users
                            .Select(user => user.TeamId)
                            .Distinct()
                            .Select(teamId => new GUITournamentMatchTeamListItem.TournamentMatchTeamItem()
                            {
                                controller = this.hubController,
                                tournamentId = this.hubController.Tournament.Id,
                                tournamentMatchId = this.match.Id,
                                teamId = teamId
                            }));
                    this.teamList.InitializeList(this.teams);
                }
            }
        }
    }

    public void JoinSpectatorMatch()
    {
        // implement spectator match here

        var tournamentid = this.hubController.Tournament.Id;
        var phaseid = this.hubController.Tournament.GetCurrentTournamentPhase().Id;
        //var roundid = this.hubController.Tournament.LastMatchRoundId;

        var roomcode = "TrnmBB" + tournamentid + "" + phaseid;
        TournamentMatchHandler.instance.newRoomID = roomcode;

        //var roomcode = this.hubController.Tournament.AllMatches.Where(match => match.Id==tournamentid).FirstOrDefault().Secret;

        print("my room code" + roomcode);


        isWatch = true;
        TournamentMatchHandler.instance.ParticipateSpectator(roomcode);
    }

    public void JoinTournamentMatch(Tournament tournament, TournamentMatch match)
    {
        hubTimerMatch.SetActive(false);

        if (this.hubController != null &&
            this.hubController.Tournament.Id == tournament.Id &&
            this.hubController.Tournament.GetTournamentMatchById(match.Id) != null)
        {
            this.match = match;

            this.hubController.JoinTournamentMatch(match, this.matchHandler);


            if (this.hubController.IsMatchHandlerInitialized)
            {
                SetComponentActive(true);
                if (this.matchStatusIndicator != null) this.matchStatusIndicator.SetActive(false);
                if (this.warning != null) this.warning.HideWarning();
                BindData();

                this.onTournamentMatchJoin.Invoke(tournament, match);
            }
        }
    }

    public void JoinTournamentMatch()
    {

        if (this.hubController != null)
        {
            var tournamentid = this.hubController.Tournament.Id;
            var phaseid = this.hubController.Tournament.GetCurrentTournamentPhase().Id;

            var roomcode = "TrnmBB" + tournamentid + "" + phaseid;
            TournamentMatchHandler.instance.newRoomID = roomcode;

            SetComponentActive(true);
            if (this.matchStatusIndicator != null) this.matchStatusIndicator.SetActive(false);
            if (this.warning != null) this.warning.HideWarning();

            BindData();

            StartCoroutine(SetUserReadyRoutine());

            var checkInDeadline = TournamentMatchHandler.instance.CalculateMatchCheckinDeadline(this.hubController.Tournament.UserActiveMatch, this.hubController.Tournament);

            TimeSpan timeSpan = checkInDeadline - ServerTime.UtcNow;

            if (timeSpan.TotalSeconds > 0)
            {
                if (checkDeadlineWaitingMatch == null)
                {
                    checkDeadlineWaitingMatch = StartCoroutine(TimerWaitingMatchCountDown(TournamentMatchHandler.instance.CalculateMatchCheckinDeadline(this.hubController.Tournament.UserActiveMatch, this.hubController.Tournament), "Waiting for next Match"));
                }
            }
        }
    }

    public void LeaveTournamentMatch()
    {
        if (this.hubController != null)
        {
            SetComponentActive(false);
            this.hubController.LeaveTournamentMatch();
            this.onTournamentMatchLeave.Invoke(this.hubController.Tournament, this.match);
        }
    }

    private void BindData()
    {
        if (this.isEnabled &&
            this.hubController != null)
        {
            switch (this.hubController.Status)
            {
                case TournamentHubStatus.RegistrationClosed:
                case TournamentHubStatus.RegistrationOpening:
                case TournamentHubStatus.RegistrationOpened:
                case TournamentHubStatus.RegistrationClosing:
                case TournamentHubStatus.WaitingForTournamentStart:
                case TournamentHubStatus.Starting:
                    if (this.contentContainer != null) this.contentContainer.SetActive(false);
                    if (this.loadingIndicator != null) this.loadingIndicator.SetActive(true);
                    if (this.loadingIndicatorStatus != null) this.loadingIndicatorStatus.text = "Waiting for tournament to start.";
                    break;
                case TournamentHubStatus.Started:
                    if (this.hubController.IsMatchHandlerInitialized)
                    {
                        if (this.contentContainer != null) this.contentContainer.SetActive(true);
                        if (this.loadingIndicator != null) this.loadingIndicator.SetActive(false);
                    }
                    else
                    {
                        if (this.contentContainer != null) this.contentContainer.SetActive(false);
                        if (this.loadingIndicator != null) this.loadingIndicator.SetActive(true);
                        if (this.loadingIndicatorStatus != null) this.loadingIndicatorStatus.text = "No match loaded.";
                    }
                    break;
                case TournamentHubStatus.ResolvingPartiallyFilledMatch:
                case TournamentHubStatus.MatchInProgress:
                    if (this.hubController.Tournament.UserActiveMatch != null &&
                        (!this.hubController.IsMatchHandlerInitialized ||
                        this.match == null ||
                        this.match.Id != this.hubController.Tournament.UserActiveMatch.Id))
                    {
                        this.match = this.hubController.Tournament.UserActiveMatch;

                        List<TextMeshProUGUI> playerText = new List<TextMeshProUGUI>();
                        playerText.Add(textPlayer1);
                        playerText.Add(textPlayer2);

                        int indexPlayer = 0;
                        foreach (var player in this.hubController.Tournament.UserActiveMatch.Users)
                        {
                            playerText[indexPlayer].text = player.Nick;
                            indexPlayer++;
                        }

                        if (!isWatch)
                        {
                            // Player join match
                            this.hubController.JoinTournamentMatch(this.hubController.Tournament.UserActiveMatch, this.matchHandler);
                        }

                        if (this.contentContainer != null) this.contentContainer.SetActive(false);
                        if (this.loadingIndicator != null) this.loadingIndicator.SetActive(true);
                        if (this.loadingIndicatorStatus != null) this.loadingIndicatorStatus.text = "Joining tournament match...";
                    }
                    else if (this.hubController.Tournament.UserActiveMatch == null)
                    {
                        if (this.contentContainer != null) this.contentContainer.SetActive(false);
                        if (this.loadingIndicator != null) this.loadingIndicator.SetActive(true);
                        if (this.loadingIndicatorStatus != null) this.loadingIndicatorStatus.text = "Loading active match...";
                    }
                    break;
                case TournamentHubStatus.ClosingOverdueMatch:
                    this.hubController.LeaveTournamentMatch();
                    if (this.contentContainer != null) this.contentContainer.SetActive(false);
                    if (this.loadingIndicator != null) this.loadingIndicator.SetActive(true);
                    if (this.loadingIndicatorStatus != null) this.loadingIndicatorStatus.text = "Current match is overdue and will be closed shortly, wait for next match.";
                    break;
                case TournamentHubStatus.KickedOutByAdmin:
                    LeaveTournamentMatch();
                    break;
                case TournamentHubStatus.WaitingForUserReadyConfirmation:
                    if (this.contentContainer != null) this.contentContainer.SetActive(false);
                    if (this.loadingIndicator != null) this.loadingIndicator.SetActive(true);
                    if (this.hubController.Tournament.Party.IsPartyLeader)
                    {
                        if (this.loadingIndicatorStatus != null) this.loadingIndicatorStatus.text = "Loading next match...";
                    }
                    else
                    {
                        if (this.loadingIndicatorStatus != null) this.loadingIndicatorStatus.text = "Loading next match... (Waiting for captain)";
                    }
                    this.hubController.SetUserReady();
                    break;
                case TournamentHubStatus.WaitingForNextPhase:
                    if (this.contentContainer != null) this.contentContainer.SetActive(false);
                    if (this.loadingIndicator != null) this.loadingIndicator.SetActive(true);
                    if (this.loadingIndicatorStatus != null) this.loadingIndicatorStatus.text = "Current phase is about to finish, next phase will start shortly.";
                    if (this.loadingIndicatorTimer != null) this.loadingIndicatorTimer.StartCountdown("Current phase is about to finish, next phase will start shortly.\r\nRemaining time {0}", this.hubController.Tournament.NextPhase, this.loadingIndicatorStatus);
                    break;
                case TournamentHubStatus.WaitingForTournamentToFinish:
                case TournamentHubStatus.Finishing:
                case TournamentHubStatus.Finished:
                    LeaveTournamentMatch();
                    break;
                default:
                    break;
            }
            if (this.match != null)
            {
                if (this.titleStatus != null) this.titleStatus.text = string.Format("Phase {0} | Round {1} | BO{2} series", this.match.PhaseId, this.match.RoundId, this.match.MaxGameCount);
            }
            else
            {
                if (this.titleStatus != null) this.titleStatus.text = string.Empty;
            }
        }
    }

    public override void BindData(Tournament tournament)
    {
        BindDataPlayButton();
        BindData();
    }

    public override void Initialize(Tournament tournament)
    {
        BackboneManager.Client.LoadTournament(tournament.Id);
    }

    public override void OnHubInitialized(ITournamentHubController controller)
    {
        this.hubController = controller;
        base.OnHubInitialized(controller);
        this.hubController.RefreshActiveMatch();
    }

    public override void OnHubStatusChanged(TournamentHubStatus newStatus)
    {
        if (_hubStatus != newStatus)
        {
            switch (_hubStatus)
            {
                case TournamentHubStatus.WaitingForNextPhase:
                    {
                        if (checkDeadlineWaitingMatch != null) EndWaitingMatchCountDown();
                        break;
                    }
            }
        }
        _hubStatus = newStatus;
        switch (_hubStatus)
        {
            case TournamentHubStatus.RegistrationClosed:
            case TournamentHubStatus.RegistrationOpening:
            case TournamentHubStatus.RegistrationOpened:
            case TournamentHubStatus.RegistrationClosing:
            case TournamentHubStatus.WaitingForTournamentStart:
            case TournamentHubStatus.Starting:
            case TournamentHubStatus.Started:
                {
                    var time = this.hubController.Tournament.Time.AddSeconds(15) - DateTime.UtcNow;
                    if (time <= TimeSpan.Zero)
                    {
                        QuickUpdateButtonStatus();
                        TournamentEndTimer();
                    }
                    else
                    {
                        startTimerCoroutine = StartCoroutine(TournamentStartTimer(this.hubController.Tournament.Time.AddSeconds(15)));
                    }
                    break;
                }
            case TournamentHubStatus.WaitingForNextPhase:
                {
                    if (checkDeadlineWaitingMatch != null) EndWaitingMatchCountDown();
                    checkDeadlineWaitingMatch = StartCoroutine(TimerWaitingMatchCountDown(this.hubController.Tournament.NextPhase, "Next phase will start shortly"));
                    break;
                }
        }
        BindDataPlayButton();
        BindData();
    }

    public override void OnHubMatchStatusChanged(TournamentHubMatchStatus newStatus)
    {
        _hubMatchStatus = newStatus;
        if (this.hubController != null)
        {
            Debug.Log($"OnHubMatchStatusChanged {newStatus}" +
                $"tournament.PhaseId : {this.hubController.Tournament.CurrentPhaseId}" +
                $"match.Status : {this.hubController.Tournament.UserActiveMatch.Status}" +
                $"match.PhaseId : {this.hubController.Tournament.UserActiveMatch.PhaseId}" +
                $" this.hubController.Tournament.PhaseCount : {this.hubController.Tournament.PhaseCount}");
            switch (newStatus)
            {
                case TournamentHubMatchStatus.NotInitialized:
                    if (this.matchTimer != null) this.matchTimer.StopCountdown();
                    break;
                case TournamentHubMatchStatus.ConnectingToGameServerNetwork:
                    if (this.contentContainer != null) this.contentContainer.SetActive(false);
                    if (this.loadingIndicator != null) this.loadingIndicator.SetActive(true);
                    if (this.loadingIndicatorStatus != null) this.loadingIndicatorStatus.text = "Connecting to game server network...";
                    break;
                case TournamentHubMatchStatus.ConnectingToMatch:
                    if (this.contentContainer != null) this.contentContainer.SetActive(false);
                    if (this.loadingIndicator != null) this.loadingIndicator.SetActive(true);
                    if (this.loadingIndicatorStatus != null) this.loadingIndicatorStatus.text = "Connecting to match...";
                    break;
                case TournamentHubMatchStatus.ConnectedWaitingForTeamatesToCheckIn:
                    if (this.contentContainer != null) this.contentContainer.SetActive(true);
                    if (this.loadingIndicator != null) this.loadingIndicator.SetActive(false);
                    if (this.matchStatusIndicator != null) this.matchStatusIndicator.SetActive(true);
                    if (this.matchTimer != null)
                    {
                        if (this.matchStatus != null) this.matchTimer.StartCountdown("Waiting for your team to check in... | {0}", this.hubController.Tournament.GetMatchStartDeadline(this.match), this.matchStatus);
                    }
                    else
                    {
                        if (this.matchStatus != null) this.matchStatus.text = "Waiting for your team to check in...";
                    }
                    BindDataTournamentMatch();
                    break;
                case TournamentHubMatchStatus.ConnectedWaitingForMatchToFill:
                    TournamentPhase phase = this.hubController.Tournament.GetTournamentPhaseById(this.match.PhaseId);
                    if (this.contentContainer != null) this.contentContainer.SetActive(true);
                    if (this.loadingIndicator != null) this.loadingIndicator.SetActive(false);
                    if (this.matchStatusIndicator != null) this.matchStatusIndicator.SetActive(true);
                    if (this.match.Status == TournamentMatchStatus.WaitingForOpponent)
                    {
                        if (this.matchTimer != null)
                        {
                            if (this.matchStatus != null) this.matchTimer.StartCountdown("Searching opponents... | {0}", this.hubController.Tournament.GetMatchStartDeadline(this.match), this.matchStatus);
                        }
                        else
                        {
                            if (this.matchStatus != null) this.matchStatus.text = "Searching opponents...";
                        }
                    }
                    else
                    {
                        if (this.matchTimer != null)
                        {
                            if (this.matchStatus != null) this.matchTimer.StartCountdown("Waiting for opponents to join... | {0}", this.hubController.Tournament.GetMatchStartDeadline(this.match), this.matchStatus);
                        }
                        else
                        {
                            if (this.matchStatus != null) this.matchStatus.text = "Waiting for opponents to join...";
                        }
                    }
                    if (phase.MinTeamsPerMatch > 2 && this.match.PartiallyCheckedInTeamCount < phase.MinTeamsPerMatch)
                    {
                        if (this.warning != null) this.warning.ShowWarning(string.Format("{0} team are required for match to start.", phase.MinTeamsPerMatch));
                    }
                    else
                    {
                        if (this.warning != null) this.warning.HideWarning();
                    }
                    BindDataTournamentMatch();
                    break;
                case TournamentHubMatchStatus.ConnectedWaitingForStart:
                    if (this.contentContainer != null) this.contentContainer.SetActive(true);
                    if (this.loadingIndicator != null) this.loadingIndicator.SetActive(false);
                    if (this.matchStatusIndicator != null) this.matchStatusIndicator.SetActive(true);
                    if (this.matchTimer != null)
                    {
                        if (this.matchStatus != null) this.matchTimer.StartCountdown("Waiting for players to get ready... | {0}", this.hubController.Tournament.GetMatchNextGameStartDeadline(this.match), this.matchStatus);
                    }
                    else
                    {
                        if (this.matchStatus != null) this.matchStatus.text = "Waiting for players to get ready...";
                    }
                    BindDataTournamentMatch();
                    break;
                case TournamentHubMatchStatus.ConnectedStartingMatch:
                case TournamentHubMatchStatus.ConnectedMatchInProgress:
                    if (this.contentContainer != null) this.contentContainer.SetActive(false);
                    if (this.loadingIndicator != null) this.loadingIndicator.SetActive(true);
                    if (this.loadingIndicatorStatus != null) this.loadingIndicatorStatus.text = "Starting match...";

                    break;
                case TournamentHubMatchStatus.ConnectedMatchFinished:
                    if (this.contentContainer != null) this.contentContainer.SetActive(true);
                    if (this.loadingIndicator != null) this.loadingIndicator.SetActive(false);
                    if (this.matchStatusIndicator != null) this.matchStatusIndicator.SetActive(false);
                    if (this.warning != null) this.warning.HideWarning();
                    BindDataTournamentMatch();
                    break;
                case TournamentHubMatchStatus.PartyNotReadyInTime:
                    if (this.contentContainer != null) this.contentContainer.SetActive(true);
                    if (this.loadingIndicator != null) this.loadingIndicator.SetActive(false);
                    if (this.matchStatusIndicator != null) this.matchStatusIndicator.SetActive(false);
                    if (this.hubController.Tournament.PartySize == 1)
                    {
                        if (this.warning != null) this.warning.ShowWarning("You were not ready in time for this match.");
                    }
                    else
                    {
                        if (this.warning != null) this.warning.ShowWarning("Your party was not ready in time for this match.");
                    }
                    BindDataTournamentMatch();
                    break;


                default:
                    break;
            }
        }
    }

    public override void OnHubMatchUpdate()
    {
        BindDataTournamentMatch();
    }

    protected override void SetComponentActive(bool setActive)
    {
        EndCoroutineCheckInDeadline(!setActive);

        this.isEnabled = setActive;
        if (this.ActiveMatchContainer != null) this.ActiveMatchContainer.SetActive(setActive);
        if (this.showGroupContainer != null) this.showGroupContainer.SetActive(!setActive);
        base.SetComponentActive(setActive);
    }

    protected override void OnOtherComponentActive()
    {
        base.OnOtherComponentActive();
    }

    public TournamentHubMatchStatus GetCurrentTournamentHubMatchStatus()
    {
        return _hubMatchStatus;
    }

    public byte GetUserTeamId(TournamentMatch currentMatch)
    {
        foreach (var session in currentMatch.GameSessions)
        {
            foreach (var user in session.Users)
            {
                if (user.UserId == BackboneManager.Client.User.UserId)
                {
                    return user.TeamId;
                }
            }
        }

        return byte.MaxValue;
    }


    private bool IsUserKnockedOut(Tournament tournament, TournamentPhase phase)
    {
        if (phase.UserIsParticipating)
        {
            // check if user met elimination criteria
            switch (phase.Type)
            {
                case TournamentPhaseType.Arena:
                case TournamentPhaseType.RoundRobin:
                    if (phase.MaxLoses > 0 && phase.UserLoses >= phase.MaxLoses)
                    {
                        return true;
                    }
                    break;
                case TournamentPhaseType.SingleEliminationBracket:
                case TournamentPhaseType.DynamicBrackets:
                    if (phase.UserLoses > 0)
                    {
                        return true;
                    }
                    break;
                case TournamentPhaseType.DoubleEliminationBracket:
                    if (phase.UserLoses > 1)
                    {
                        return true;
                    }
                    break;
            }
            // check if user is not in next pahse (got eliminated by poor final score)
            if (phase.Id < tournament.PhaseCount &&
                phase.Id < tournament.CurrentPhaseId)
            {
                TournamentPhase nextPhase = tournament.GetTournamentPhaseById(phase.Id + 1);
                return !nextPhase.UserIsParticipating;
            }
        }
        return false;
    }

    // enable ready to play when tournament start
    Coroutine startTimerCoroutine = null;
    private IEnumerator TournamentStartTimer(DateTime targetDateTime)
    {
        while (true)
        {
            var time = targetDateTime - DateTime.UtcNow;
            if (time <= TimeSpan.Zero)
            {
                QuickUpdateButtonStatus();
                TournamentEndTimer();
            }
            yield return new WaitForSeconds(1);
        }
    }

    void QuickUpdateButtonStatus()
    {
        switch (_hubStatus)
        {
            case TournamentHubStatus.Starting:
            case TournamentHubStatus.Started:
                bool isSignedUp = this.hubController.Tournament.Invite != null &&
                      this.hubController.Tournament.Invite.Status == TournamentUserStatus.Confirmed &&
                      this.hubController.Tournament.Party.PartyUsers.Count == this.hubController.Tournament.PartySize;
                if (isSignedUp)
                {
                    this.playButtonStatus.text = "Room is being created, you'll be able to join shortly.";
                }
                else
                {
                    this.playButtonStatus.text = "Tournament has not started yet.";
                }
                break;
        }
    }

    void TournamentEndTimer()
    {
        if (startTimerCoroutine != null) StopCoroutine(startTimerCoroutine);
        startTimerCoroutine = null;
    }

    void PlayButtonSetEnable(bool isEnable, bool isInteractable = false) // always set play button from here
    {
        this.playButton.gameObject.SetActive(isEnable);
        if (!isEnable) isInteractable = false;
        this.playButton.interactable = isInteractable;
    }
}
