using Gimmebreak.Backbone.Tournaments;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GUITournamentArenaMatchListItem : GUIGroupListItemController<GUITournamentArenaMatchListItem.TournamentMatchItem>
{
    private List<GUITournamentMatchTeamListItem.TournamentMatchTeamItem> teams = new List<GUITournamentMatchTeamListItem.TournamentMatchTeamItem>();

    public struct TournamentMatchItem
    {
        public long tournamentId;
        public long tournamentMatchId;
    }

    private int matchRoundId;

    [SerializeField]
    private Text matchTitle = default;
    [SerializeField]
    private GUITournamentMatchTeamList matchTeamList = default;
    [SerializeField]
    private RectTransform matchRect = default;
    [SerializeField]
    private GridLayoutGroup matchGrid = default;

    [SerializeField]
    private TournamentMatchActionEvent onShowDetail = default;

    protected override void OnInitializeItem(TournamentMatchItem item)
    {
        BindData(item);
    }

    protected override void OnRefreshItem(TournamentMatchItem item)
    {
        if (this.matchGrid != null && 
            this.matchRect != null &&
            this.matchGrid.cellSize.y != this.matchRect.rect.height)
        {
            this.matchGrid.cellSize = new Vector2(this.matchGrid.cellSize.x, this.matchRect.rect.height);
        }
    }

    private void BindData(TournamentMatchItem item)
    {
        Tournament tournament = BackboneManager.Client.Tournaments.GetTournamentById(item.tournamentId);
        if (tournament != null)
        {
            TournamentMatch match = tournament.GetTournamentMatchById(item.tournamentMatchId);
            if (match != null)
            {
                this.matchRoundId = match.RoundId;
                TournamentPhase phase = tournament.GetTournamentPhaseById(match.PhaseId);
                if (phase != null)
                {
                    if (this.matchTitle != null)
                    {
                        Debug.Log("Current match status " + match.Status);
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
                                tournamentId = item.tournamentId,
                                tournamentMatchId = item.tournamentMatchId,
                                teamId = (byte)(i + 1)
                            });
                        }
                        this.matchTeamList.InitializeList(this.teams);
                    }
                }
            }
        }
    }

    public void ShowDetail()
    {
        Tournament tournament = BackboneManager.Client.Tournaments.GetTournamentById(ListItem.tournamentId);
        TournamentMatch match = null;
        if (tournament != null)
        {
            match = tournament.GetTournamentMatchById(ListItem.tournamentMatchId);
        }
        this.onShowDetail.Invoke(tournament, match);
    }
}
