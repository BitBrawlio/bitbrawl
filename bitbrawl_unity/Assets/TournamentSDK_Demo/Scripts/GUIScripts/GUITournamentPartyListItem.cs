using Gimmebreak.Backbone.Core;
using Gimmebreak.Backbone.Tournaments;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Serializable]
public class RemovePartyMemberEvent : UnityEvent<long>
{

}

[Serializable]
public class InvitePartyMemberEvent : UnityEvent<long>
{

}

public class GUITournamentPartyListItem : GUIGroupListItemController<GUITournamentPartyListItem.PartyMemeber>
{
    public struct PartyMemeber
    {
        public long tournamentId;
        public long userId;
        public TournamentParty.User user;
        public bool isProcessing;
        public bool showInviteButton;
    }

    [SerializeField]
    private GameObject signupConfirmIndicator = default;
    [SerializeField]
    private Text nickName = default;
    [SerializeField]
    private Button leavePartyButton = default;
    [SerializeField]
    private Button kickUserButton = default;
    [SerializeField]
    private Button inviteToPartyButton = default;
    [SerializeField]
    private GameObject processingIndicator = default;

    [SerializeField]
    private RemovePartyMemberEvent onRemovePartyMember = default;
    [SerializeField]
    private RemovePartyMemberEvent onInvitePartyMember = default;

    protected override void OnInitializeItem(PartyMemeber item)
    {
        BindData(item);
    }

    protected override void OnRefreshItem(PartyMemeber item)
    {
        BindData(item);
    }

    public void BindData(PartyMemeber item)
    {
        bool showLeavePartyButon = false;
        bool showKickUserButton = false;
        bool showInviteToPartyButton = false;
        var tournament = BackboneManager.Client.Tournaments.GetTournamentById(item.tournamentId);
        bool isPartyLeader = tournament.Party.PartyUsers.First(user => user.IsPartyLeader).UserId == item.userId;
        if (tournament.Status == TournamentStatus.InvitationOpen)
        {
            if (item.user == null)
            {
                showInviteToPartyButton = item.showInviteButton;
            }
            else if (item.user.UserId == BackboneManager.Client.User.UserId)
            {
                showLeavePartyButon = true;
            }
            else
            {
                showKickUserButton = tournament.Party.IsPartyLeader;
            }
        }
        this.signupConfirmIndicator.SetActive(item.user != null && item.user.Status == TournamentUserStatus.Confirmed);
        this.nickName.text = string.Format("<b>{0}</b>{1}", item.user != null ? item.user.Nick : "Free slot", isPartyLeader ? " <size=12>(Captain)</size>" : string.Empty);
        this.inviteToPartyButton.gameObject.SetActive(showInviteToPartyButton);
        this.leavePartyButton.gameObject.SetActive(showLeavePartyButon && !item.isProcessing);
        this.kickUserButton.gameObject.SetActive(showKickUserButton && !item.isProcessing);
        this.processingIndicator.gameObject.SetActive(item.isProcessing);
    }    

    public void RemoveUser()
    {
        this.onRemovePartyMember.Invoke(ListItem.userId);
    }

    public void InviteToParty()
    {
        this.onInvitePartyMember.Invoke(ListItem.tournamentId);
    }
}
