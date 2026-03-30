using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GUITournamentSeasonStatsScreen : GUIScreen
{

    [SerializeField]
    private GameObject statsContainer = default;
    [SerializeField]
    private Text statTournamentsPlayed = default;
    [SerializeField]
    private Text statTournamentsWon = default;
    [SerializeField]
    private Text statGameSessionPlayed = default;
    [SerializeField]
    private GUITournamentSeasonWinningsList seasonWinningsList = default;
    [SerializeField]
    private GameObject loadingIndicator = default;
    public GameUI.Views.Components.TournamentUsernameBlock usernameBlock;

    private void OnEnable()
    {
        StartCoroutine(LoadUserSeasonProfile());
    }

    private IEnumerator LoadUserSeasonProfile()
    {

        // Hide stats and show loading indicator
        this.statsContainer.SetActive(false);
        this.loadingIndicator.SetActive(true);

        yield return BackboneManager.Client.LoadUserSeasonProfile(BackboneManager.Client.User.UserId, BackboneManager.Client.Season.Season);

        //Initialize and show tournament stats
        this.statsContainer.SetActive(true);
        this.loadingIndicator.SetActive(false);
        BindData();
    }

    private void BindData()
    {
        if (BackboneManager.Client.Season.UserSeasonProfile != null)
        {
            var userSeasonProfile = BackboneManager.Client.Season.UserSeasonProfile;
            if (this.statTournamentsPlayed) this.statTournamentsPlayed.text = /*string.Format("Tournaments played: <b>{0}</b>", userSeasonProfile.TournamentsPlayedCount)*/userSeasonProfile.TournamentsPlayedCount.ToString();
            if (this.statTournamentsWon) this.statTournamentsWon.text = /*string.Format("Tournaments won: <b>{0}</b>", userSeasonProfile.TournamentsWinCount)*/userSeasonProfile.TournamentsWinCount.ToString();
            if (this.statGameSessionPlayed) this.statGameSessionPlayed.text = /*string.Format("Games played: <b>{0}</b>", userSeasonProfile.GameSessionTypeCountStats.Count == 0 ? 0 : userSeasonProfile.GameSessionTypeCountStats[0].TotalGames)*/(userSeasonProfile.GameSessionTypeCountStats.Count == 0 ? 0 : userSeasonProfile.GameSessionTypeCountStats[0].TotalGames).ToString();
            if (this.seasonWinningsList) this.seasonWinningsList.InitializeList(userSeasonProfile.TournamentWinnings);
        }
    }
}
