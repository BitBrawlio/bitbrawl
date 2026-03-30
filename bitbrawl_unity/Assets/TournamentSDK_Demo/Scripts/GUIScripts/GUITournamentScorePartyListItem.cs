using Gimmebreak.Backbone.Tournaments;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GUITournamentScorePartyListItem : GUIGroupListItemController<TournamentParty.User>
{    
    [SerializeField]
    private TextMeshProUGUI nickName = default;
    [SerializeField]
    private Color checkedInTextColor = default;
    [SerializeField]
    private Color notCheckedInTextColor = default;
    [SerializeField]
    private Color userHighlightTextColor = default;

    protected override void OnInitializeItem(TournamentParty.User item)
    {
        BindData(item);
    }

    protected override void OnRefreshItem(TournamentParty.User item)
    {
        BindData(item);
    }

    public void BindData(TournamentParty.User user)
    {
        if (this.nickName != null)
        {
            this.nickName.text = user.Nick;
            if (user.IsCheckedIn)
            {
                if (user.UserId == BackboneManager.Client.User.UserId)
                {
                    this.nickName.color = this.userHighlightTextColor;
                }
                else
                {
                    this.nickName.color = this.checkedInTextColor;
                }
            }
            else
            {
                this.nickName.color = this.notCheckedInTextColor;
            }
        }
    }
}
