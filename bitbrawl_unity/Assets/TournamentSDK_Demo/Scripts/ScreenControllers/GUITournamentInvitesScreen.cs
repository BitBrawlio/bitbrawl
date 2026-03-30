using Gimmebreak.Backbone.Core;
using Gimmebreak.Backbone.Notifications;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GUITournamentInvitesScreen : GUIScreen
{
    private List<TournamentPartyInviteNotification> partyInvites = new List<TournamentPartyInviteNotification>();

    [SerializeField]
    private GUITournamentPartyInviteList partyInviteList = default;
    [SerializeField]
    private GameObject tournamentInvitesContainer = default;
    [SerializeField]
    private GameObject loadingIndicator = default;

    private void OnEnable()
    {
        StartCoroutine(LoadTournamentInvites());
    }

    private IEnumerator LoadTournamentInvites()
    {
        // Hide list and show loading indicator
        this.tournamentInvitesContainer.SetActive(false);
        this.loadingIndicator.SetActive(true);

        // Load tournaments
        yield return BackboneManager.Client.LoadTournamentList();
        // Load tournaments invites
        yield return BackboneManager.Client.LoadNotifications();

        //Initialize and show tournament list
        this.tournamentInvitesContainer.SetActive(true);
        this.loadingIndicator.SetActive(false);
        BindData();
    }

    public void BindData()
    {
        if (this.partyInviteList != null)
        {
            this.partyInvites.Clear();
            this.partyInvites.AddRange(BackboneManager.Client.Notifications.GetNotificationByType(NotificationType.TournamentPartyInvite).ConvertAll(notification => (TournamentPartyInviteNotification)notification));
            this.partyInvites.RemoveAll(invite => invite.IsDismissed);
            this.partyInviteList.InitializeList(this.partyInvites);
            this.partyInviteList.RefreshList();
        }
    }

    public void ProcessPartyInvite(TournamentPartyInviteNotification partyInvite, bool isAccepted)
    {
        if (isAccepted)
        {
            BackboneManager.Client.AcceptPartyInvite(partyInvite.TournamentId, partyInvite.PartyInviteId)
                .FinishCallback(() => {
                    BindData();
                })
                .Run(this);
        }
        else
        {
            BackboneManager.Client.DeclinePartyInvite(partyInvite.PartyInviteId)
                .FinishCallback(() => {
                    BindData();
                })
                .Run(this);
        }
        if (this.partyInviteList != null)
        {
            this.partyInviteList.RefreshList();
        }
    }
}
