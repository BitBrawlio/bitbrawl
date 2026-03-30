using Gimmebreak.Backbone.Tournaments;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GUITournamentBracketMatchListItem : GUIGroupListItemController<GUITournamentBracketMatchListItem.TournamentMatchItem>
{
    private List<GUITournamentMatchTeamListItem.TournamentMatchTeamItem> teams = new List<GUITournamentMatchTeamListItem.TournamentMatchTeamItem>();

    public struct TournamentMatchItem
    {
        public long tournamentId;
        public int tournamentPhaseId;
        public int tournamentRoundId;
        public long tournamentMatchId;
        public int tournamentMatchIdInRound;
    }

    private float matchConnectorRectLineBaseWidth;
    private int matchRoundId;
    private Tournament tournament;
    private TournamentPhase phase;
    private TournamentMatch match;

    [SerializeField]
    private TextMeshProUGUI matchTitle = default;
    [SerializeField]
    private GameObject matchConnector = default;
    [SerializeField]
    private RectTransform matchConnectorRect = default;
    [SerializeField]
    private RectTransform matchConnectorLineRect = default;
    [SerializeField]
    private RectTransform matchListItemRect = default;
    [SerializeField]
    private GUITournamentMatchTeamList matchTeamList = default;

    [SerializeField]
    private TournamentMatchActionEvent onShowDetail = default;

    private void Awake()
    {
        if (this.matchConnectorLineRect != null)
        {
            this.matchConnectorRectLineBaseWidth = this.matchConnectorLineRect.rect.width;
        }
    }

    protected override void OnInitializeItem(TournamentMatchItem item)
    {
        BindData(item);
    }

    protected override void OnRefreshItem(TournamentMatchItem item)
    {
        SetMatchConnectorHeight();
    }

    private void BindData(TournamentMatchItem item)
    {
        this.tournament = BackboneManager.Client.Tournaments.GetTournamentById(item.tournamentId);
        if (this.tournament != null)
        {
            this.match = this.tournament.GetTournamentMatchById(item.tournamentMatchId);
            if (item.tournamentMatchId == 0)
            {
                this.match = new TournamentMatch() {
                    MatchId = item.tournamentMatchIdInRound,
                    PhaseId = item.tournamentPhaseId,
                    RoundId = item.tournamentRoundId,
                    Status = TournamentMatchStatus.Unkown
                };
            }
            if (this.match != null)
            {
                this.matchRoundId = this.match.RoundId;
                this.phase = this.tournament.GetTournamentPhaseById(this.match.PhaseId);
                if (this.phase != null)
                {
                    string seriesText = string.Empty;
                    if (this.phase.Type == TournamentPhaseType.SingleEliminationBracket ||
                        this.phase.Type == TournamentPhaseType.DynamicBrackets)
                    {
                        int roundsLeft = this.phase.Rounds.Count - this.match.RoundId;
                        switch (roundsLeft)
                        {
                            case 0:
                                seriesText = "Final |";
                                break;
                            case 1:
                                seriesText = "Semifinals |";
                                break;
                            case 2:
                                seriesText = "Quaterfinals |";
                                break;
                            default:
                                break;
                        }
                    }
                    if (this.phase.Type == TournamentPhaseType.DoubleEliminationBracket)
                    {
                        int roundsLeft = this.phase.Rounds.Count - this.match.RoundId;
                        switch (roundsLeft)
                        {
                            case 0:
                                seriesText = "Grand Final |";
                                break;
                            case 1:
                                seriesText = "LB Final |";
                                break;
                            case 2:
                                if (this.tournament.IsMatchInWinnerBracket(this.match))
                                {
                                    seriesText = "WB Final |";
                                }
                                break;
                            case 4:
                                if (this.tournament.IsMatchInWinnerBracket(this.match))
                                {
                                    seriesText = "WB Semifinals |";
                                }
                                break;
                            case 5:
                            case 6:
                                if (this.tournament.IsMatchInWinnerBracket(this.match))
                                {
                                    seriesText = "WB Quaterfinals |";
                                }
                                break;
                            default:
                                break;
                        }
                    }
                    if (this.matchTitle != null)
                    {
                        switch (this.match.Status)
                        {
                            case TournamentMatchStatus.Unkown:
                                //this.matchTitle.text = string.Format("{0} TBD", seriesText);
                                this.matchTitle.text = string.Format("{0}", seriesText);
                                break;
                            case TournamentMatchStatus.Created:
                            case TournamentMatchStatus.WaitingForOpponent:
                                //this.matchTitle.text = string.Format("{0} BO{1} | Not started", seriesText, this.match.MaxGameCount);
                                this.matchTitle.text = string.Format("{0}", seriesText);
                                break;
                            case TournamentMatchStatus.GameReady:
                            case TournamentMatchStatus.GameInProgress:
                            case TournamentMatchStatus.GameFinished:
                                //this.matchTitle.text = string.Format("{0} BO{1} | Game {2}", seriesText, this.match.MaxGameCount, this.match.CurrentGameCount + 1);
                                this.matchTitle.text = string.Format("{0}", seriesText);
                                break;
                            case TournamentMatchStatus.MatchFinished:
                            case TournamentMatchStatus.Closed:
                                //this.matchTitle.text = string.Format("{0} BO{1} | Finished", seriesText, this.match.MaxGameCount);
                                this.matchTitle.text = string.Format("{0}", seriesText);
                                break;
                            default:
                                break;
                        }
                    }
                    if (this.phase.Type == TournamentPhaseType.SingleEliminationBracket ||
                        this.phase.Type == TournamentPhaseType.DynamicBrackets)
                    {
                        if (this.matchConnector != null) this.matchConnector.SetActive(this.match.MatchId % 2 == 0);
                    }
                    else if (this.phase.Type == TournamentPhaseType.DoubleEliminationBracket)
                    {
                        if (this.tournament.IsMatchInWinnerBracket(this.match))
                        {
                            if (this.matchConnector != null) this.matchConnector.SetActive(this.match.MatchId % 2 == 0 || this.phase.Rounds.Count - this.match.RoundId == 2);
                        }
                        else
                        {
                            if (this.tournament.IsMatchMergingInLoserBracket(this.match))
                            {
                                if (this.matchConnector != null) this.matchConnector.SetActive(this.match.MatchId % 2 == 0);
                            }
                            else
                            {
                                if (this.matchConnector != null) this.matchConnector.SetActive(true);
                            }
                        }
                    }
                    if (this.matchTeamList != null)
                    {
                        this.teams.Clear();
                        for (int i = 0; i < this.phase.MaxTeamsPerMatch; i++)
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

    private void SetMatchConnectorHeight()
    {
        if (this.tournament != null &&
            this.phase != null &&
            this.match != null)
        {
            if (this.phase.Type == TournamentPhaseType.SingleEliminationBracket ||
                this.phase.Type == TournamentPhaseType.DynamicBrackets)
            {
                if (this.matchConnectorRect != null) this.matchConnectorRect.sizeDelta = new Vector2(this.matchConnectorRect.sizeDelta.x, Mathf.Pow(2, this.matchRoundId - 1) * this.matchListItemRect.rect.height);
                if (this.matchConnectorLineRect != null) this.matchConnectorLineRect.sizeDelta = new Vector2(this.matchConnectorRectLineBaseWidth, this.matchConnectorLineRect.sizeDelta.y);
            }
            else if (this.phase.Type == TournamentPhaseType.DoubleEliminationBracket)
            {
                if (this.tournament.IsMatchInWinnerBracket(this.match))
                {
                    if (this.match.MatchId % 2 == 0)
                    {
                        if (this.matchConnectorRect != null) this.matchConnectorRect.sizeDelta = new Vector2(this.matchConnectorRect.sizeDelta.x, Mathf.Pow(2, (this.matchRoundId / 2)) * this.matchListItemRect.rect.height);
                        if (!this.phase.IsLoserBracketSeeded &&
                            this.match.RoundId == 1)
                        {
                            if (this.matchConnectorLineRect != null) this.matchConnectorLineRect.sizeDelta = new Vector2(this.matchConnectorRectLineBaseWidth, this.matchConnectorLineRect.sizeDelta.y);
                        }
                        else
                        {
                            if (this.matchConnectorLineRect != null) this.matchConnectorLineRect.sizeDelta = new Vector2((this.matchConnectorRectLineBaseWidth * 2) + this.matchListItemRect.rect.width + this.matchConnectorRect.rect.width, this.matchConnectorLineRect.sizeDelta.y);
                        }
                    }
                    else
                    {
                        if (this.matchConnectorRect != null) this.matchConnectorRect.sizeDelta = new Vector2(this.matchConnectorRect.sizeDelta.x, 0);
                        if (this.matchConnectorLineRect != null) this.matchConnectorLineRect.sizeDelta = new Vector2(this.matchConnectorRectLineBaseWidth + this.matchListItemRect.rect.width, this.matchConnectorLineRect.sizeDelta.y);
                    }
                }
                else
                {
                    if (this.tournament.IsMatchMergingInLoserBracket(this.match))
                    {
                        if (phase.IsLoserBracketSeeded)
                        {
                            if (this.matchConnectorRect != null) this.matchConnectorRect.sizeDelta = new Vector2(this.matchConnectorRect.sizeDelta.x, Mathf.Pow(2, (this.matchRoundId - 1) / 2) * this.matchListItemRect.rect.height);
                        }
                        else
                        {
                            if (this.matchConnectorRect != null) this.matchConnectorRect.sizeDelta = new Vector2(this.matchConnectorRect.sizeDelta.x, Mathf.Pow(2, this.matchRoundId / 2) * this.matchListItemRect.rect.height);
                        }
                        if (this.matchConnectorLineRect != null) this.matchConnectorLineRect.sizeDelta = new Vector2(this.matchConnectorRectLineBaseWidth, this.matchConnectorLineRect.sizeDelta.y);
                    }
                    else
                    {
                        if (this.matchConnectorRect != null) this.matchConnectorRect.sizeDelta = new Vector2(this.matchConnectorRect.sizeDelta.x, 0);
                        if (this.matchConnectorLineRect != null) this.matchConnectorLineRect.sizeDelta = new Vector2(this.matchConnectorRectLineBaseWidth, this.matchConnectorLineRect.sizeDelta.y);
                    }
                }
            }
        }
    }

    public RectTransform GetMatchListItemRect()
    {
        return this.matchListItemRect;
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