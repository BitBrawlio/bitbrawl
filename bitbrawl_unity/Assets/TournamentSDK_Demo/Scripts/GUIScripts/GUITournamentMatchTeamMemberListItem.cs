using Gimmebreak.Backbone.Tournaments;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GUITournamentMatchTeamMemberListItem : GUIGroupListItemController<GUITournamentMatchTeamMemberListItem.TournamentMatchTeamMemberItem>
{
    public struct TournamentMatchTeamMemberItem
    {
        public TournamentMatch.User user;
        public bool isConnected;
        public bool isReady;
        public bool showPoints;
    }

    [SerializeField]
    private GameObject disconnectIndicator = default;
    [SerializeField]
    private GameObject readyIndicator = default;
    [SerializeField]
    private TextMeshProUGUI nick = default;
    [SerializeField]
    private TextMeshProUGUI points = default;
    [SerializeField]
    private Color connectedTextColor = default;
    [SerializeField]
    private Color disconnectedTextColor = default;
    [SerializeField]
    private Color notCheckedInTextColor = default;

    public void BindData(TournamentMatchTeamMemberItem item)
    {
        if (item.user != null)
        {
            if (this.disconnectIndicator != null) this.disconnectIndicator.SetActive(item.user.IsCheckedIn && !item.isConnected);
            if (this.readyIndicator != null) this.readyIndicator.SetActive(item.user.IsCheckedIn && item.isConnected && item.isReady);
            if (this.nick != null)
            {
                this.nick.text = item.user.Nick;
                if (item.user.IsCheckedIn)
                {
                    if (item.isConnected)
                    {
                        this.nick.color = this.connectedTextColor;
                    }
                    else
                    {
                        this.nick.color = this.disconnectedTextColor;
                    }
                }
                else
                {
                    this.nick.color = this.notCheckedInTextColor;
                }
            }
            if (this.points != null) this.points.text = item.showPoints ? item.user.UserPoints.ToString() : string.Empty;
        }
        else
        {
            if (this.disconnectIndicator != null) this.disconnectIndicator.SetActive(false);
            if (this.readyIndicator != null) this.readyIndicator.SetActive(false);
            if (this.nick != null)
            {
                this.nick.text = "TBD";
                this.nick.color = this.notCheckedInTextColor;
            }
            if (this.points != null) this.points.text = string.Empty;
        }
    }

    protected override void OnInitializeItem(TournamentMatchTeamMemberItem item)
    {
        BindData(item);
    }

    protected override void OnRefreshItem(TournamentMatchTeamMemberItem item)
    {
        BindData(item);
    }
}
