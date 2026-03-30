using Gimmebreak.Backbone.Tournaments;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GUITournamentRoundListItem : GUIGroupListItemController<GUITournamentRoundListItem.TournamentRoundItem>
{
    public struct TournamentRoundItem
    {
        public long tournamentId;
        public int phaseId;
        public int roundId;
    }

    [SerializeField]
    private Text roundInfo = default;
    [SerializeField]
    private Text matchStatus = default;
    [SerializeField]
    private Color winColor = default;
    [SerializeField]
    private Color loseColor = default;

    public void BindData(TournamentRoundItem item)
    {
        Tournament tournament = BackboneManager.Client.Tournaments.GetTournamentById(item.tournamentId);
        if (tournament != null)
        {
            TournamentPhase phase = tournament.GetTournamentPhaseById(item.phaseId);
            if (phase != null)
            {
                TournamentRound round = phase.GetRoundById(item.roundId);
                if (round != null)
                {
                    if (this.roundInfo != null) this.roundInfo.text = string.Format("Round {0} - BO{1}", round.Id, round.MaxGameCount);
                    if (this.matchStatus != null) this.matchStatus.text = GetMatchStatus(tournament, phase, round);
                }
            }
        }
    }

    private string GetMatchStatus(Tournament tournament, TournamentPhase phase, TournamentRound round)
    {
        if (phase.UserIsParticipating)
        {
            var userMatch = tournament.UserMatches.FirstOrDefault(match => match.PhaseId == phase.Id && match.RoundId == round.Id);
            if (userMatch != null)
            {
                Debug.Log("Current match status " + userMatch.Status);
                switch (userMatch.Status)
                {
                    case TournamentMatchStatus.Created:
                    case TournamentMatchStatus.WaitingForOpponent:
                    case TournamentMatchStatus.GameReady:
                    case TournamentMatchStatus.GameInProgress:
                    case TournamentMatchStatus.GameFinished:
                        return "in progress";
                    case TournamentMatchStatus.MatchFinished:
                    case TournamentMatchStatus.Closed:
                        var matchUser = userMatch.GetMatchUserById(BackboneManager.Client.User.UserId);
                        if (phase.MaxTeamsPerMatch == 2)
                        {
                            bool hasMatchWinner = userMatch.Users.Any(user => user.IsWinner);
                            if (hasMatchWinner)
                            {
                                if (matchUser.IsWinner)
                                {
                                    return string.Format("<color=#{0}>win</color> | {1}pts", ColorUtility.ToHtmlStringRGB(this.winColor), matchUser.MatchPoints);
                                }
                                else
                                {
                                    return string.Format("<color=#{0}>lose</color> | {1}pts", ColorUtility.ToHtmlStringRGB(this.loseColor), matchUser.MatchPoints);
                                }
                            }
                            else
                            {
                                return string.Format("draw | {1}pts", ColorUtility.ToHtmlStringRGB(this.loseColor), matchUser.MatchPoints);
                            }
                        }
                        else
                        {
                            int betterTeamsCount = userMatch.Users.Where(user => user.TeamPoints > matchUser.TeamPoints).GroupBy(user => user.TeamId).Count();
                            return string.Format("placed #{0} | {1}pts", betterTeamsCount + 1, matchUser.MatchPoints);
                        }
                    case TournamentMatchStatus.Unkown:
                    default:
                        return "-";
                }
            }
            else if (phase.UserPlayedRoundCount >= round.Id)
            {
                if (phase.Type == TournamentPhaseType.DoubleEliminationBracket)
                {
                    return "skipped";
                }
                return string.Format("<color=#{0}>not played</color>", ColorUtility.ToHtmlStringRGB(this.loseColor));
            }
            else
            {
                return "TBD";
            }
        }
        else
        {
            return string.Empty;
        }
    }

    protected override void OnInitializeItem(TournamentRoundItem item)
    {
        BindData(item);
    }

    protected override void OnRefreshItem(TournamentRoundItem item)
    {
        BindData(item);
    }
}
