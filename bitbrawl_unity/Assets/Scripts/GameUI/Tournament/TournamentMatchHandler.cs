using Gimmebreak.Backbone.Core;
using Gimmebreak.Backbone.GameSessions;
using Gimmebreak.Backbone.Tournaments;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Core.Network;
using System.Runtime.CompilerServices;
using Photon.Realtime;

public class TournamentMatchHandler : TournamentMatchCallbackHandler
{
    public string newRoomID;

    public string secretID;

    public long matchID;
    public long sessionID;
    public bool isRoomFull = false;
    private Tournament tournament;
    private TournamentMatch match;
    private ITournamentMatchController controller;
    private DateTime joinedTime;
    private GameSession gameSession;
    private bool isLoadingGameSession;
    [SerializeField]
    private bool isSpectator;
    private bool isConnectingToRoom;
    private bool isInGameScene;
    private float gameTime;

    public GUITournamentHubScreen GetTournamentHubScreen()
    {
        if (TournamentSingleton.instance)
        {
            return TournamentSingleton.instance.hubScreen;
        }
        return null;
    }

    public GUISubmitResultScreen GetSubmitResultScreen()
    {
        if (TournamentSingleton.instance)
        {
            return TournamentSingleton.instance.submitScreen;
        }
        return null;
    }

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

    private void Update()
    {
        if (this.match != null)
        {
            gameTime += Time.deltaTime;
        }

    }

    private void OnEnable()
    {
        InvokeRepeating("StatusChange", 1, 10);
    }

    public void SetSpectator()
    {
        isSpectator= true;
    }

    public void ParticipateSpectator(string secretID)
    {
        isSpectator = true;
        Debug.Log("start join");

        var tournamentScreenViewModel = TournamentSingleton.instance.screenView;
        Debug.Log("ParticipateSpectator" + tournamentScreenViewModel);
        Core.Network.Interface.IMatchmaker matchMaker = tournamentScreenViewModel.localMatchmaker;
            var loadBalancingClient = matchMaker.Client.Value;
            matchMaker.IsTournamentMatch.Value = true;

            isSpectator=true;

        this.isInGameScene = true;
        matchMaker.TournamentRoomMatchmaker.Value.SpectatorJoinRoom(secretID);
        Debug.Log("call join");
    }

    public override bool IsConnectedToGameServerNetwork()
    {
        return this.joinedTime.AddSeconds(2) < DateTime.UtcNow;
    }

    public override bool IsGameSessionInProgress()
    {
        return this.gameSession != null;
    }

    public override bool IsUserConnectedToMatch(long userId)
    {
        Debug.Log("IsUserConnectedToMatch");
        return this.joinedTime.AddSeconds(4) < DateTime.UtcNow;
    }

    public override bool IsUserReadyForMatch(long userId)
    {
        Debug.Log("IsUserReadyForMatch");
        return this.joinedTime.AddSeconds(10) < DateTime.UtcNow;
    }

    public override void OnJoinTournamentMatch(Tournament tournament, TournamentMatch match, ITournamentMatchController controller)
    {
        Debug.Log("OnJoinTournamentMatch");
        Debug.Log($"Users : {String.Join(",",match.Users.Select(x=>x.ToString()))}");
        this.tournament = tournament;
        this.match = match;
        this.controller = controller;
        this.joinedTime = DateTime.UtcNow;
        this.gameSession = null;
        //this.isSpectator = match.GetMatchUserById(BackboneManager.Client.User.UserId) == null;
        this.isConnectingToRoom = false;
        Invoke("UserJoined", 4);

        if(this.match.Secret!=null)
            print("secret id "+this.match.Secret);

        var _guiTournamentActiveMatch = GameObject.FindObjectOfType<GUITournamentActiveMatch>();

        if (_guiTournamentActiveMatch.isWatch)
        {
            //implement spectator here
            print("secret id " + this.match.Secret);
            print("participate secret id");

           // ParticipateSpectator();
            return;
        }

        StartCoroutine(CheckIfAllTeamCheckedIn());

    }

//10 menit gameplay
//1 menit char select
//3 menit checkin
//1 menit total submit request dll


    public override void OnLeaveTournamentMatch()
    {
        Debug.Log("OnLeaveTournamentMatch");

        this.tournament = null;
        this.match = null;
        this.controller = null;
        this.gameSession = null;
        this.isSpectator = false;
    }

    public void EndAutoWinSession()
    {
        var userActiveMatch = tournament.UserActiveMatch;

        var matchUsers = userActiveMatch.Users.Where(user => user.IsCheckedIn).ToList();

        matchUsers.OrderBy(o => o.TeamPoints).ToList();
        var matchId = userActiveMatch.Id;

        List<GameSession.User> gameSessionUsers = new List<GameSession.User>();
        Debug.Log("matchid" + matchId);

        //loop through sorted users from best to worst
        for (var i = 0; i < matchUsers.Count; i++)
        {
            var userId = matchUsers[i].UserId;
            var teamId = matchUsers[i].TeamId;

            gameSessionUsers.Add(new GameSession.User() { UserId = matchUsers[i].UserId, TeamId = matchUsers[i].TeamId, Nick = matchUsers[i].Nick, Place = 1 });
        }

        //create game session
        BackboneManager.Client.CreateGameSession(match.GetCheckInTeamUsers(), userActiveMatch.Id)
            //set result callback
            .ResultCallback((gameSession) =>
            {
                if (gameSession != null)
                {
                    Debug.Log("create game session success");
                    //game session was successfuly submitted
                }
                else
                {
                    TournamentSingleton.instance.ExitTournamentHub();
                    //TournamentSingleton.instance.SetActive(false);
                    Debug.Log("create game session failed");
                    return;
                }
                //get game session id and distribute it to other clients
                //NB: this is up to developer, e.g. use custom room/lobby properties
                //or broadcast message
                this.gameSession = gameSession;

                this.gameSession.PlayDate = DateTime.UtcNow;
                this.gameSession.PlayTime = (decimal)gameTime;
                Debug.Log("sessionuser" + gameSessionUsers);

                SubmitAutoWinSession();
            })
            //run async operation on this MonoBehaviour
            .Run(this);
   
    }

    void SubmitAutoWinSession()
    {
        TournamentSingleton.instance.popupsFactory.OpenPopup<GameUI.Views.Popups.ConnectionPopupView, string>(string.Format("Submitting Result"));

        //submit game session to server
        BackboneManager.Client.SubmitGameSession(this.gameSession)
        .ResultCallback((result) => {
            if (result)
            {
                Debug.Log("submit success");
                TournamentSingleton.instance.ExitTournamentHub();
                        //game session was successfuly submitted
                    }
            else
            {
                TournamentSingleton.instance.SetActive(false);
                Debug.Log("submit failed");
                return;
            }
        })
        .Run(this);
        Debug.Log("tournament , match , gamesession " + this.tournament + " " + this.match + " " + this.gameSession);


        this.GetSubmitResultScreen().Initialize(this.tournament, this.match, this.gameSession);
        TournamentSingleton.instance.popupsFactory.ClosePopup<GameUI.Views.Popups.ConnectionPopupView>();
    }


    public override void StartGameSession(IEnumerable<TournamentMatch.User> checkedInUsers)
    {
        if (!this.isLoadingGameSession &&
           !this.isSpectator)
        {
            Debug.Log("StartGameSession");

            this.isLoadingGameSession = true;

            print("length " + tournament.UserActiveMatch.Users.ToArray().Length);

            foreach (var user in tournament.UserActiveMatch.Users)
            {
                Debug.Log("AI#beforegamesessioncreated UserID" + user.UserId + "nick" + user.Nick);
            }

            BackboneManager.Client.CreateGameSession(this.tournament.UserActiveMatch.Users, this.match.Id)
                .FinishCallback(() => this.isLoadingGameSession = false)
                .ResultCallback((gameSession) =>
                {
                    if (gameSession != null)
                    {
                        
                        Debug.Log("create game session success with " + gameSession.Users[0].UserId);
                        //game session was successfuly submitted
                    }
                    else
                    {
                        TournamentSingleton.instance.SetActive(false);
                        Debug.Log("create game session failed");
                        return;
                    }



                    for (int i = 0; i < gameSession.Users.Count; i++)
                    {
                        var newUser = new GameSession.User();
                        newUser = gameSession.Users[i];
                        newUser.Nick = tournament.UserActiveMatch.Users[i].Nick;

                        gameSession.Users.RemoveAt(i);

                        gameSession.Users.Insert(i, newUser);

                    }

                    print("AI#length " + tournament.UserActiveMatch.Users.ToArray().Length + " and " + gameSession.Users.Count);

                    foreach (var user in gameSession.Users)
                    {
                        Debug.Log("AI#22afterGameSessioncreated UserID" + user.UserId + "nick" + user.Nick);
                        Debug.Log("AI#22afterGameSessioncreated UserID" + user.UserId + "nick" + user.UserId);
                    }

                    Debug.Log("TournamentMatchHandler 0");
                    this.gameSession = gameSession;

                    if (gameSession != null) this.sessionID = gameSession.Id;
                    Debug.Log("TournamentMatchHandler" + (this.GetTournamentHubScreen() != null));
                    if (this.GetTournamentHubScreen() != null) this.GetTournamentHubScreen().gameObject.SetActive(false);
                    Debug.Log("TournamentMatchHandler" + (this.GetSubmitResultScreen() != null));
                    if (this.GetSubmitResultScreen() != null)
                    {
                        this.GetSubmitResultScreen().Initialize(this.tournament, this.match, this.gameSession);
                        this.GetSubmitResultScreen().gameObject.SetActive(true);

                        if (this.match.Secret != null)
                            print("secret id " + this.match.Secret);

                    }
                })
                .Run(this);
        }
    }

    public void EndGameSession(List<PlayerMatchScoreResult> playersScore)
    {
        Debug.Log("EndGameSession");

        //get ideal deadline for next game session

        //sort users based on your game session results, e.g. kills, deaths etc.

        //create list for game session users

        foreach (var player in playersScore)
        {
            Debug.Log("AI#EndGame PlayerName" + player.UserID);
            for (var j = 0; j < this.gameSession.Users.Count; j++)
            {
                Debug.Log("AI#EndGame UserID" + this.gameSession.Users[j].UserId + "nick" + this.gameSession.Users[j].Nick);
                if (this.gameSession.Users[j].UserId == player.UserID)
                {
                    this.gameSession.Users[j] = new GameSession.User() { UserId = gameSession.Users[j].UserId, TeamId = gameSession.Users[j].TeamId, Nick = gameSession.Users[j].Nick, Place = ((player.IsWin)?1:2) };
                    Debug.Log("AI#EndGame iswin" + player.IsWin + "Place" + this.gameSession.Users[j].Place);
                    break;
                }
            }
        }

        //get user active match id
        //create game session using id that was obtained from 'CreateGameSession' call as
        //well as passing tournament match id
        //set played date and game session duration
        this.gameSession.PlayDate = DateTime.UtcNow;
        this.gameSession.PlayTime = (decimal)gameTime; 
        //submit game session to server
        this.GetSubmitResultScreen().Initialize(this.tournament, this.match, this.gameSession);
        this.GetSubmitResultScreen().SubmitResult();
    }

    private void UserJoined()
    {
        this.controller.ReportJoinedUser(BackboneManager.Client.User.UserId);
    }

    public DateTime CalculateMatchCheckinDeadline(TournamentMatch match, Tournament tournament)
    {
        if(match == null || tournament == null)
        {
            return DateTime.MinValue;
        }

        var tournamentPhase = tournament.GetTournamentPhaseById(tournament.CurrentPhaseId);
       
        var currentRound = tournamentPhase.GetRoundById(match.RoundId);

        var deadline = match.Deadline;

        // subtract char select 1 minute, request etc 1 minute
        var checkInDeadline = deadline.AddMinutes(-2 - currentRound.MinGameLength);

        return checkInDeadline;
    }

    public float GetTimeUntilDeadline()
    {
        if (match == null || tournament == null)
        {
            return 0;
        }
        var deadline = match.Deadline;
        var gap = deadline.AddMinutes(-1) - ServerTime.UtcNow;
        return (float)gap.TotalSeconds;
    }

    public float GetMinGameLength()
    {
        if (this.match == null)
        {
            return -1;
        }
        var tournamentPhase = this.tournament.GetTournamentPhaseById(this.tournament.CurrentPhaseId);
        var currentRound = tournamentPhase.GetRoundById(this.match.RoundId);
        return currentRound.MinGameLength;
    }

    private IEnumerator CheckIfAllTeamCheckedIn()
    {
        var tournamentPhase = this.tournament.GetCurrentTournamentPhase();
        var minTeam = tournamentPhase.MinTeamsPerMatch;

        var checkInDeadline = CalculateMatchCheckinDeadline(this.match,this.tournament);

        while (this.match != null && this.tournament != null &&  this.match.FullyCheckedInTeamCount !=  minTeam && checkInDeadline > ServerTime.UtcNow)
        {
            Debug.Log($"Deadline Checkin : {checkInDeadline} Server UTC : {ServerTime.UtcNow}" +
                $" Fully CheckedIn : {this.tournament.UserActiveMatch.FullyCheckedInTeamCount} " +
                $"Min Teams : {this.tournament.GetCurrentTournamentPhase().MinTeamsPerMatch} " +
                $"match status : {match.Status}");

            yield return new WaitForSeconds(0.5f);
        }

         
        Debug.Log($"CheckIfAllTeamCheckedIn total : {this.match.FullyCheckedInTeamCount} minTeam : {minTeam}");

        if(this.match != null && this.tournament != null)
        {
            if (this.match.FullyCheckedInTeamCount == minTeam)
            {
                StartCoroutine(JoinRoomRoutine());
            }else
            {
                EndAutoWinSession();
            }
        }
 

    }

    private IEnumerator JoinRoomRoutine()
    {
        while (this.match != null && (this.match.Status != TournamentMatchStatus.MatchFinished && this.match.Status != TournamentMatchStatus.Closed))
        {
            // If you require specific region for tournament, you can use 
            // tournament custom properties providing the info about required region.
            // string cloudRegion = this.tournament.CustomProperties.Properties["cloud-region"];
            // ...
            // PhotonNetwork.ConnectToRegion(region, gameVersion);
            // ...
            // wait until connected to proper region
            // ...
            // continue connecting to room

            // If tournament match is finished then leave.
  
            if (TournamentSingleton.instance)
            {     

                Core.Network.Interface.IMatchmaker matchMaker = TournamentSingleton.instance.screenView.localMatchmaker;
                var loadBalancingClient = matchMaker.Client.Value;
                Debug.Log($"JoinRoomRoutine IsGameSessionInProgress : {IsGameSessionInProgress()} match.status : {this.match.Status} IsConnectedAndReady : " + loadBalancingClient.IsConnectedAndReady + " InRoom : " + loadBalancingClient.InRoom + " isConnectingToRoom : " + this.isConnectingToRoom);
                if (this.match.Status == TournamentMatchStatus.MatchFinished ||
                    this.match.Status == TournamentMatchStatus.Closed)
                {
                    // Check if connected room is for finished match
                    if (loadBalancingClient.InRoom &&
                        loadBalancingClient.CurrentRoom.Name == this.match.Secret)
                    {
                        this.isConnectingToRoom = false;
                        matchMaker.LeaveRoom();
                    }
                }
                // Try to connect to tournament match room
                else if (loadBalancingClient.IsConnectedAndReady &&
                         !loadBalancingClient.InRoom &&
                         !this.isConnectingToRoom)
                {
                    Debug.Log("IsGameSessionInProgress" + IsGameSessionInProgress());
                    if (IsGameSessionInProgress())
                    {
                        print("CreateOrJoinRoom Secret" + this.match.Secret + "MatchId" +  this.match.MatchId + "RoundId" + this.match.RoundId + "Status" + this.match.Status);
                        if (this.tournament != null) print("CreateOrJoinRoom " + tournament.TournamentName + tournament.Time);
                        TournamentSingleton.instance.SetActive(false);
                        this.isConnectingToRoom = true;
                        this.isInGameScene = true;
                        matchMaker.IsTournamentMatch.Value = true;
                        matchMaker.TournamentRoomMatchmaker.Value.CreateOrJoinRoom(this.match.Secret, (byte)(this.tournament.GetTournamentPhaseById(this.match.PhaseId).MaxTeamsPerMatch * this.tournament.PartySize));
                    }
                    else
                    {
                        StartGameSession(match.GetCheckInTeamUsers());
                    }

                }
                // If we are in wrong room then leave
                else if (loadBalancingClient.InRoom &&
                         loadBalancingClient.CurrentRoom.Name != this.match.Secret)
                {
                    this.isConnectingToRoom = false;
                    matchMaker.LeaveRoom();
                }

                if (this.match.Secret != null)
                    print("secret id " + this.match.Secret);
            }

            yield return new WaitForSeconds(0.2f);
        }
    }

    public bool IsMatchFinish()
    {
        return (this.match != null) && (this.match.Status == TournamentMatchStatus.MatchFinished || this.match.Status == TournamentMatchStatus.Closed);
    }

    public bool ReturningToMatchMenu()
    {
        if (isInGameScene)
        {
            TournamentSingleton.instance.SetActive(true);
            isInGameScene = false;
            OnLeaveTournamentMatch();
            return true;
        }
        return false;
    }

    public bool IsSpectator()
    {
        return this.isSpectator;
    }

    public void DisconnectedPopup()
    {
        TournamentSingleton.instance.screenView.DisconnectedPopup();
    }

    public void MatchClosedPopup()
    {
        TournamentSingleton.instance.screenView.MatchClosePopup();
    }
   
}

public class PlayerMatchScoreResult
{
    public long UserID;
    public bool IsWin;
}