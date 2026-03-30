using Gimmebreak.Backbone.Tournaments;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GUITournamentMatchTeamListItem : GUIGroupListItemController<GUITournamentMatchTeamListItem.TournamentMatchTeamItem>
{
    public struct TournamentMatchTeamItem
    {
        public ITournamentHubController controller;
        public long tournamentId;
        public long tournamentMatchId;
        public byte teamId;
    }

    private List<GUITournamentMatchTeamMemberListItem.TournamentMatchTeamMemberItem> teamMembers = new List<GUITournamentMatchTeamMemberListItem.TournamentMatchTeamMemberItem>();

    [SerializeField]
    private GameObject winIndicator = default;
    [SerializeField]
    private TextMeshProUGUI teamPoints = default;
    [SerializeField]
    private GUITournamentMatchTeamMemberList teamMemberList = default;

    private void OnDisable()
    {
        this.teamMembers.Clear();
    }

    public void BindData(TournamentMatchTeamItem item)
    {
        var tournament = BackboneManager.Client.Tournaments.GetTournamentById(item.tournamentId);
        if (tournament != null)
        {
            TournamentMatch match = tournament.GetTournamentMatchById(item.tournamentMatchId);
            if (match != null &&
                match.Users.Any((user) => user.TeamId == item.teamId))
            {
                this.teamMembers.Clear();
                this.teamMembers.AddRange(
                    match.Users
                        .Where((user) => user.TeamId == item.teamId)
                        .Select((user) => new GUITournamentMatchTeamMemberListItem.TournamentMatchTeamMemberItem()
                        {
                            user = user,
                            isConnected = item.controller == null ? true : item.controller.IsUserConnectedToMatch(user.UserId),
                            isReady = item.controller == null ? false : item.controller.IsUserReadyForMatch(user.UserId),
                            showPoints = tournament.PartySize > 1
                        }));
                if (this.teamPoints != null) this.teamPoints.text = this.teamMembers[0].user.TeamPoints.ToString();
                if (this.winIndicator != null) this.winIndicator.SetActive(this.teamMembers[0].user.IsWinner);
                if (this.teamMemberList != null) this.teamMemberList.InitializeList(this.teamMembers);
            }
            else
            {
                this.teamMembers.Clear();
                for (int i = 0; i < tournament.PartySize; i++)
                {
                    this.teamMembers.Add(new GUITournamentMatchTeamMemberListItem.TournamentMatchTeamMemberItem()
                    {
                        user = null,
                        isConnected = true,
                        isReady = false,
                        showPoints = false
                    });
                }
                if (this.teamPoints != null) this.teamPoints.text = "0";
                if (this.winIndicator != null) this.winIndicator.SetActive(false);
                if (this.teamMemberList != null) this.teamMemberList.InitializeList(this.teamMembers);
            }
        }
    }

    protected override void OnInitializeItem(TournamentMatchTeamItem item)
    {
        BindData(item);
    }

    protected override void OnRefreshItem(TournamentMatchTeamItem item)
    {
        BindData(item);
    }
}
