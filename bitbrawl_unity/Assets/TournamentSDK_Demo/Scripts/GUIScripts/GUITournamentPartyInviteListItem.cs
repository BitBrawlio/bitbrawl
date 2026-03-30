using System;
using System.Collections;
using System.Collections.Generic;
using Gimmebreak.Backbone.Notifications;
using Gimmebreak.Backbone.Tournaments;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Serializable]
public class PartyInviteResolveEvent : UnityEvent<TournamentPartyInviteNotification, bool>
{

}

public class GUITournamentPartyInviteListItem : GUIGroupListItemController<TournamentPartyInviteNotification>
{
    [SerializeField]
    private Text messageText = default;
    [SerializeField]
    private Color nickNameColor = default;
    [SerializeField]
    private Button acceptButton = default;
    [SerializeField]
    private Button declineButton = default;
    [SerializeField]
    private GameObject processingIndicator = default;
    [SerializeField]
    private GUITournamentInfo tournamentInfo = default;

    [SerializeField]
    private PartyInviteResolveEvent onPartyInviteResolve = default;

    protected override void OnInitializeItem(TournamentPartyInviteNotification item)
    {
        BindData(item);
    }

    protected override void OnRefreshItem(TournamentPartyInviteNotification item)
    {
        BindData(item);
    }

    public void BindData(TournamentPartyInviteNotification item)
    {
        if (this.tournamentInfo != null)
        {
            Tournament tournament = BackboneManager.Client.Tournaments.GetTournamentById(item.TournamentId);
            if (tournament != null)
            {
                this.tournamentInfo.BindData(tournament);
            }
        }
        this.acceptButton.gameObject.SetActive(!item.Processing);
        this.declineButton.gameObject.SetActive(!item.Processing);
        this.processingIndicator.SetActive(item.Processing);
        this.messageText.text = string.Format("User <color=#{0}>{1}</color> would like to party up!", ColorUtility.ToHtmlStringRGB(this.nickNameColor), item.Message);
    }

    public void AcceptInvite()
    {
        this.onPartyInviteResolve.Invoke(ListItem, true);
    }

    public void DeclineInvite()
    {
        this.onPartyInviteResolve.Invoke(ListItem, false);
    }
}
