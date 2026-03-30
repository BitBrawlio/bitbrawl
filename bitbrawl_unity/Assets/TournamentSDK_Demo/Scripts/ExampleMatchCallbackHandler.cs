using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gimmebreak.Backbone.Core;
using Gimmebreak.Backbone.GameSessions;
using Gimmebreak.Backbone.Tournaments;
using UnityEngine;

public class ExampleMatchCallbackHandler : TournamentMatchCallbackHandler
{
    private Tournament tournament;
    private TournamentMatch match;
    private ITournamentMatchController controller;
    private DateTime joinedTime;
    private GameSession gameSession;
    private bool isLoadingGameSession;
    private bool isSpectator;

    [SerializeField]
    private GUITournamentHubScreen tournamentHubScreen = default;
    [SerializeField]
    private GUISubmitResultScreen submitResultScreen = default;

    private void OnEnable()
    {
        InvokeRepeating("StatusChange", 1, 10);
    }

    private void StatusChange()
    {
        if (this.controller != null)
        {
            this.controller.ReportStatusChange();
        }
    }

    public override bool IsConnectedToGameServerNetwork()
    {
        return this.joinedTime.AddSeconds(2) < DateTime.UtcNow;
    }

    public override bool IsUserConnectedToMatch(long userId)
    {
        return this.joinedTime.AddSeconds(4) < DateTime.UtcNow;
    }

    public override bool IsGameSessionInProgress()
    {
        return this.gameSession != null;
    }

    public override bool IsUserReadyForMatch(long userId)
    {
        return this.joinedTime.AddSeconds(10) < DateTime.UtcNow;
    }

    public override void OnJoinTournamentMatch(Tournament tournament, TournamentMatch match, ITournamentMatchController controller)
    {
        this.tournament = tournament;
        this.match = match;
        this.controller = controller;
        this.joinedTime = DateTime.UtcNow;
        this.gameSession = null;
        this.isSpectator = match.GetMatchUserById(BackboneManager.Client.User.UserId) == null;
        Invoke("UserJoined", 4);
    }

    private void UserJoined()
    {
        this.controller.ReportJoinedUser(BackboneManager.Client.User.UserId);
    }

    public override void OnLeaveTournamentMatch()
    {
        this.tournament = null;
        this.match = null;
        this.controller = null;
        this.gameSession = null;
    }

    public override void StartGameSession(IEnumerable<TournamentMatch.User> checkedInUsers)
    {
        if (!this.isLoadingGameSession &&
            !this.isSpectator)
        {
            this.isLoadingGameSession = true;
            BackboneManager.Client.CreateGameSession(checkedInUsers, this.match.Id)
                .FinishCallback(() => this.isLoadingGameSession = false)
                .ResultCallback((gameSession) =>
                {
                    this.gameSession = gameSession;
                    if (this.tournamentHubScreen != null) this.tournamentHubScreen.gameObject.SetActive(false);
                    if (this.submitResultScreen != null)
                    {
                        this.submitResultScreen.Initialize(this.tournament, this.match, this.gameSession);
                        this.submitResultScreen.gameObject.SetActive(true);
                    }
                })
                .Run(this);
        }
    }
}
