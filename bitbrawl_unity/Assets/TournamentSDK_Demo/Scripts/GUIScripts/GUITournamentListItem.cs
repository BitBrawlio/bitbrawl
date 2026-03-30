using System;
using System.Collections;
using System.Collections.Generic;
using Gimmebreak.Backbone.Core;
using Gimmebreak.Backbone.Tournaments;
using UnityEngine;
using UnityEngine.UI;

public class GUITournamentListItem : GUIGroupListItemController<Tournament>
{
    private Tournament tournament;

    [SerializeField]
    private GUITournamentInfo tournamentInfo = default;
    [SerializeField]
    private GameObject openButtonContainer = default;
    [SerializeField]
    private GameObject playButtonContainer = default;
    [SerializeField]
    private GameObject watchButtonContainer = default;
    [SerializeField]
    private TournamentActionEvent onTournamentOpen = default;

    private void OnDisable()
    {
        this.tournament = null;
    }

    private void BindData()
    {
        if (this.tournament != null)
        {
            if (this.playButtonContainer != null &&
                this.openButtonContainer != null &&
                this.tournament.Time <= DateTime.UtcNow &&
                this.tournament.Status != TournamentStatus.Finished &&
                this.tournament.Status != TournamentStatus.Canceled)
            {
                if (this.tournament.Invite != null &&
                this.tournament.Invite.Status == TournamentUserStatus.Confirmed)
                {
                    SetButton(TournamentListStatusEnum.play);
                }
                else
                {
                    SetButton(TournamentListStatusEnum.watch);
                }
            }
            else
            {
                SetButton(TournamentListStatusEnum.open);
            }
        }
    }

    protected override void OnInitializeItem(Tournament item)
    {
        this.tournament = item;
        if (this.tournamentInfo != null) this.tournamentInfo.Initialize(item);
        BindData();
    }

    protected override void OnRefreshItem(Tournament item)
    {
        this.tournament = item;
        if (this.tournamentInfo != null) this.tournamentInfo.BindData(item);
        BindData();
    }

    public void OpenTournament()
    {
        if (this.tournament != null)
        {
            this.onTournamentOpen.Invoke(this.tournament);
        }
    }

    public void SetButton(TournamentListStatusEnum listStatusEnum)
    {
        this.openButtonContainer.SetActive(listStatusEnum == TournamentListStatusEnum.open);
        this.playButtonContainer.SetActive(listStatusEnum == TournamentListStatusEnum.play);
        this.watchButtonContainer.SetActive(listStatusEnum == TournamentListStatusEnum.watch);
    }

}

public enum TournamentListStatusEnum
{
    open,
    play,
    watch
}
