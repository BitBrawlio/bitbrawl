using Gimmebreak.Backbone.Tournaments;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GUITournamentScoreListItem : GUIGroupListItemController<GUITournamentScoreListItem.TournamentScoreListItem>
{
    
    [SerializeField]
    private TextMeshProUGUI place = default;
    [SerializeField]
    private GUITournamentScorePartyList partyList = default;
    [SerializeField]
    private TextMeshProUGUI points = default;
    [SerializeField]
    private TextMeshProUGUI matchWins = default;
    [SerializeField]
    private TextMeshProUGUI matchLoses = default;
    [SerializeField]
    private TextMeshProUGUI gameWins = default;
    [SerializeField]
    private TextMeshProUGUI gameLoses = default;
    [SerializeField]
    private TextMeshProUGUI stat1Sum = default;
    [SerializeField]
    private TextMeshProUGUI stat2Sum = default;
    [SerializeField]
    private TextMeshProUGUI loseWeight = default;
    [SerializeField]
    private TextMeshProUGUI rounds = default;
    [SerializeField]
    private GameObject finishIndicator = default;

    public struct TournamentScoreListItem
    {
        public bool isFinished;
        public TournamentScore score;
    }

    protected override void OnInitializeItem(TournamentScoreListItem item)
    {
        BindData(item);
    }

    protected override void OnRefreshItem(TournamentScoreListItem item)
    {
        BindData(item);
    }

    public void BindData(TournamentScoreListItem item)
    {
        if (this.finishIndicator != null) this.finishIndicator.SetActive(item.isFinished);
        if (this.place != null) this.place.text = string.Format("#{0}", item.score.Position);
        if (this.partyList != null) this.partyList.InitializeList(item.score.Users);
        if (item.score.IsCheckedIn)
        {
            if (this.points != null) this.points.text = string.Format("{0}pts", item.score.TotalPoints);
            if (this.matchWins != null) this.matchWins.text = item.score.MatchWins.ToString();
            if (this.matchLoses != null) this.matchLoses.text = item.score.MatchLoses.ToString();
            if (this.gameWins != null) this.gameWins.text = item.score.GameWins.ToString();
            if (this.gameLoses != null) this.gameLoses.text = item.score.GameLoses.ToString();
            if (this.stat1Sum != null) this.stat1Sum.text = item.score.Stat1Summed.ToString("0.00");
            if (this.stat2Sum != null) this.stat2Sum.text = item.score.Stat2Summed.ToString("0.00");
            if (this.loseWeight != null) this.loseWeight.text = item.score.LoseWeight.ToString();
            if (this.rounds != null) this.rounds.text = item.score.TotalRounds.ToString();
        }
        else
        {
            /*if (this.points != null) this.points.text = "-";
            if (this.matchWins != null) this.matchWins.text = "-";
            if (this.matchLoses != null) this.matchLoses.text = "-";
            if (this.gameWins != null) this.gameWins.text = "-";
            if (this.gameLoses != null) this.gameLoses.text = "-";
            if (this.stat1Sum != null) this.stat1Sum.text = "-";
            if (this.stat2Sum != null) this.stat2Sum.text = "-";
            if (this.loseWeight != null) this.loseWeight.text = "-";
            if (this.rounds != null) this.rounds.text = "-";*/

            if (this.points != null) this.points.text = string.Format("{0}pts", item.score.TotalPoints);
            if (this.matchWins != null) this.matchWins.text = item.score.MatchWins.ToString();
            if (this.matchLoses != null) this.matchLoses.text = item.score.MatchLoses.ToString();
            if (this.gameWins != null) this.gameWins.text = item.score.GameWins.ToString();
            if (this.gameLoses != null) this.gameLoses.text = item.score.GameLoses.ToString();
            if (this.stat1Sum != null) this.stat1Sum.text = item.score.Stat1Summed.ToString("0.00");
            if (this.stat2Sum != null) this.stat2Sum.text = item.score.Stat2Summed.ToString("0.00");
            if (this.loseWeight != null) this.loseWeight.text = item.score.LoseWeight.ToString();
            if (this.rounds != null) this.rounds.text = item.score.TotalRounds.ToString();
        }
    }
}
