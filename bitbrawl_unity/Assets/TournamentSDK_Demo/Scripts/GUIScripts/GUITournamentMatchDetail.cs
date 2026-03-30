using Gimmebreak.Backbone.Core;
using Gimmebreak.Backbone.Tournaments;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GUITournamentMatchDetail : MonoBehaviour
{
    private TournamentMatch tournamentMatch;
    private Tournament tournament;
    private List<GUITournamentMatchTeamListItem.TournamentMatchTeamItem> teams = new List<GUITournamentMatchTeamListItem.TournamentMatchTeamItem>();
    private List<GUIGameSessionListItem.GameSessionItem> gameSessions = new List<GUIGameSessionListItem.GameSessionItem>();


    [SerializeField]
    private GameObject matchDetailContainer = default;
    [SerializeField]
    private Text matchTitle = default;
    [SerializeField]
    private GUITournamentMatchTeamList matchTeamList = default;
    [SerializeField]
    private GUIGameSessionList gameSessionList = default;
    [SerializeField]
    private GameObject gameSessionLoadingIndicator = default;
    [SerializeField]
    private Text gameSessionStatus = default;
    [SerializeField]
    private GameObject adminContainer = default;
    [SerializeField]
    private GameObject joinMatchButton = default;

    [SerializeField]
    private TournamentMatchActionEvent onJoinTournamentMatch = default;

    private void OnDisable()
    {
        this.tournamentMatch = null;
        this.tournament = null;
        this.teams.Clear();
    }

    public void BindData()
    {
        if (this.tournamentMatch != null)
        {
            var match = this.tournamentMatch;
            var matchRoundId = match.RoundId;
            TournamentPhase phase = tournament.GetTournamentPhaseById(match.PhaseId);
            if (phase != null)
            {
                if (this.matchTitle != null)
                {
                    switch (match.Status)
                    {
                        case TournamentMatchStatus.Unkown:
                        case TournamentMatchStatus.Created:
                        case TournamentMatchStatus.WaitingForOpponent:
                            this.matchTitle.text = string.Format("BO{0} | Not started", match.MaxGameCount);
                            break;
                        case TournamentMatchStatus.GameReady:
                        case TournamentMatchStatus.GameInProgress:
                        case TournamentMatchStatus.GameFinished:
                            this.matchTitle.text = string.Format("BO{0} | Game {1}", match.MaxGameCount, match.CurrentGameCount + 1);
                            break;
                        case TournamentMatchStatus.MatchFinished:
                        case TournamentMatchStatus.Closed:
                            this.matchTitle.text = string.Format("BO{0} | Finished", match.MaxGameCount);
                            break;
                        default:
                            break;
                    }
                }
                if (this.matchTeamList != null)
                {
                    this.teams.Clear();
                    for (int i = 0; i < phase.MaxTeamsPerMatch; i++)
                    {
                        this.teams.Add(new GUITournamentMatchTeamListItem.TournamentMatchTeamItem()
                        {
                            controller = null,
                            tournamentId = this.tournament.Id,
                            tournamentMatchId = this.tournamentMatch.Id,
                            teamId = (byte)(i + 1)
                        });
                    }
                    this.matchTeamList.InitializeList(this.teams);
                }
            }

            if (this.gameSessionList != null)
            {
                this.gameSessions.Clear();
                for (int i = 0; i < this.tournamentMatch.GameSessions.Count; i++)
                {
                    this.gameSessions.Add(new GUIGameSessionListItem.GameSessionItem() {
                        index = i,
                        session = this.tournamentMatch.GameSessions[i]
                    });
                }
                this.gameSessionList.InitializeList(this.gameSessions);
            }

            if (this.gameSessionLoadingIndicator != null) this.gameSessionLoadingIndicator.SetActive(false);
            if (this.gameSessionStatus != null)
            {
                if (this.gameSessions.Count == 0)
                {
                    this.gameSessionStatus.gameObject.SetActive(true);
                    this.gameSessionStatus.text = "No games found";
                }
                else
                {
                    this.gameSessionStatus.gameObject.SetActive(false);
                }
            }

            if (this.adminContainer != null) this.adminContainer.SetActive(this.tournament.IsAdministrator);
            if (this.joinMatchButton != null) this.joinMatchButton.SetActive(this.tournamentMatch.Status != TournamentMatchStatus.MatchFinished && this.tournamentMatch.Status != TournamentMatchStatus.Closed);
        }
    }

    public void ShowMatchDetail(Tournament tournament, TournamentMatch match)
    {
        this.tournamentMatch = match;
        this.tournament = tournament;
        if (this.tournament != null &&
            this.tournamentMatch != null &&
            this.matchDetailContainer != null)
        {
            this.matchDetailContainer.SetActive(true);
            BindData();
            if (this.gameSessionLoadingIndicator != null) this.gameSessionLoadingIndicator.SetActive(true);
            if (this.gameSessionStatus != null) this.gameSessionStatus.gameObject.SetActive(false);
            BackboneManager.Client.LoadTournamentMatchGameSessions(this.tournamentMatch)
                .FinishCallback(BindData)
                .Run(this);
        }
    }

    public void CloseMatchDetail()
    {
        if (this.matchDetailContainer != null)
        {
            this.matchDetailContainer.SetActive(false);
        }
    }

    public void JoinMatch()
    {
        this.onJoinTournamentMatch.Invoke(this.tournament, this.tournamentMatch);
    }
}
