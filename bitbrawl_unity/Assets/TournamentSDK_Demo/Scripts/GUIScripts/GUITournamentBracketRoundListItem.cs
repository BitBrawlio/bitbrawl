using Gimmebreak.Backbone.Tournaments;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GUITournamentBracketRoundListItem : GUIGroupListItemController<GUITournamentBracketRoundListItem.TournamentRoundItem>
{

    public struct TournamentRoundItem
    {
        public long tournamentId;
        public int phaseId;
        public int roundId;
        public int groupId;
    }

    List<GUITournamentBracketMatchListItem.TournamentMatchItem> matches = new List<GUITournamentBracketMatchListItem.TournamentMatchItem>();
    private int minRoundMatchId;
    private int maxRoundMatchId;
    private Tournament tournament;
    private TournamentPhase phase;

    [SerializeField]
    private GUITournamentBracketMatchList tournamentMatchList = default;
    [SerializeField]
    private VerticalLayoutGroup verticalLayoutGroup = default;

    protected override void OnInitializeItem(TournamentRoundItem item)
    {
        BindData(item);
    }

    protected override void OnRefreshItem(TournamentRoundItem item)
    {
        this.tournamentMatchList.RefreshList();
        SetVerticalGroupSpacing();
        SetMissingMatchFill();
    }

    private void BindData(TournamentRoundItem item)
    {
        this.tournament = BackboneManager.Client.Tournaments.GetTournamentById(item.tournamentId);
        if (this.tournament != null)
        {
            this.phase = this.tournament.GetTournamentPhaseById(ListItem.phaseId);
            matches.Clear();
            this.minRoundMatchId = int.MaxValue;
            this.maxRoundMatchId = 0;
            for (int i = 0; i < this.tournament.AllMatches.Count; i++)
            {
                if (this.tournament.AllMatches[i].PhaseId == item.phaseId &&
                    this.tournament.AllMatches[i].RoundId == item.roundId &&
                    this.tournament.AllMatches[i].GroupId == item.groupId)
                {
                    matches.Add(new GUITournamentBracketMatchListItem.TournamentMatchItem() {
                        tournamentId = this.tournament.Id,
                        tournamentPhaseId = item.phaseId,
                        tournamentRoundId = item.roundId,
                        tournamentMatchId = this.tournament.AllMatches[i].Id,
                        tournamentMatchIdInRound = this.tournament.AllMatches[i].MatchId });
                    this.minRoundMatchId = Mathf.Min(this.tournament.AllMatches[i].MatchId, this.minRoundMatchId);
                    this.maxRoundMatchId = Mathf.Max(this.tournament.AllMatches[i].MatchId, this.maxRoundMatchId);
                }
            }
            if (this.phase.Type == TournamentPhaseType.DynamicBrackets)
            {
                int matchCount = (int)Mathf.Pow(2, this.phase.Rounds.Count - item.roundId);
                for (int i = 1; i <= matchCount; i++)
                {
                    if (!matches.Exists(match => match.tournamentMatchIdInRound == i))
                    {
                        matches.Add(new GUITournamentBracketMatchListItem.TournamentMatchItem() {
                            tournamentId = this.tournament.Id,
                            tournamentPhaseId = item.phaseId,
                            tournamentRoundId = item.roundId,
                            tournamentMatchId = 0,
                            tournamentMatchIdInRound = i });
                        this.minRoundMatchId = Mathf.Min(i, this.minRoundMatchId);
                        this.maxRoundMatchId = Mathf.Max(i, this.maxRoundMatchId);
                    }
                }
            }
            matches.Sort((match1, match2) => match1.tournamentMatchIdInRound < match2.tournamentMatchIdInRound ? -1 : 1);
            tournamentMatchList.InitializeList(matches);
        }
    }

    private void SetMissingMatchFill()
    {
        if (this.tournamentMatchList.Count == 0)
        {
            this.verticalLayoutGroup.padding.top = 0;
            this.verticalLayoutGroup.padding.bottom = 0;
            return;
        }
        var rect = this.tournamentMatchList[0].GetMatchListItemRect().rect;
        int missingMatchesCount = this.minRoundMatchId - 1;
        if (missingMatchesCount > 0)
        {
            this.verticalLayoutGroup.padding.top = (int)((missingMatchesCount * rect.height) + ((missingMatchesCount) * this.verticalLayoutGroup.spacing));
        }
        else
        {
            this.verticalLayoutGroup.padding.top = 0;
        }
        if (ListItem.roundId == 1)
        {
            if (this.phase != null)
            {
                if (this.phase.Type == TournamentPhaseType.SingleEliminationBracket ||
                    this.phase.Type == TournamentPhaseType.DynamicBrackets)
                {
                    this.verticalLayoutGroup.padding.bottom = 0;
                }
                else if (this.phase.Type == TournamentPhaseType.DoubleEliminationBracket)
                {
                    if (this.phase.IsLoserBracketSeeded)
                    {
                        this.verticalLayoutGroup.padding.bottom = 0;
                    }
                    else
                    {
                        this.verticalLayoutGroup.padding.bottom = (int)((this.maxRoundMatchId * rect.height) + ((this.maxRoundMatchId - 1) * this.verticalLayoutGroup.spacing));
                    }
                }
            }
        }
    }

    private void SetVerticalGroupSpacing()
    {
        if (this.tournamentMatchList.Count == 0)
        {
            this.verticalLayoutGroup.spacing = 0;
            return;
        }
        if (this.phase != null)
        {
            var rect = this.tournamentMatchList[0].GetMatchListItemRect().rect;
            if (this.phase.Type == TournamentPhaseType.SingleEliminationBracket ||
                this.phase.Type == TournamentPhaseType.DynamicBrackets)
            {
                if (this.verticalLayoutGroup != null) this.verticalLayoutGroup.spacing = (Mathf.Pow(2, ListItem.roundId - 1) - 1) * rect.height;
            }
            else if (this.phase.Type == TournamentPhaseType.DoubleEliminationBracket)
            {
                if (this.phase.IsLoserBracketSeeded)
                {
                    if (this.verticalLayoutGroup != null) this.verticalLayoutGroup.spacing = (Mathf.Pow(2, (ListItem.roundId - 1) / 2) - 1) * rect.height;
                }
                else
                {
                    if (this.verticalLayoutGroup != null) this.verticalLayoutGroup.spacing = (Mathf.Pow(2, (ListItem.roundId) / 2) - 1) * rect.height;
                }
            }
        }
    }
}