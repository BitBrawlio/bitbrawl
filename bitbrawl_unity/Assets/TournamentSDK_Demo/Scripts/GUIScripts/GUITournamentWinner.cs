using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Gimmebreak.Backbone.Tournaments;
using UnityEngine;
using UnityEngine.UI;

public class GUITournamentWinner : GUITournamentComponent
{
    [SerializeField]
    private Text title = default;
    [SerializeField]
    private Text status = default;
    [SerializeField]
    private Color cancelStatusColor = default;
    [SerializeField]
    private GUIProgressHandlerComponent progressHandler = default;


    public override void BindData(Tournament tournament)
    {
        if (this.title != null) this.title.text = tournament.PartySize > 1 ? "Winners" : "Winner";
        switch (tournament.Status)
        {
            case TournamentStatus.Canceled:
                if (this.progressHandler != null) this.progressHandler.OnPostProgress();
                if (this.status != null) this.status.text = string.Format("| <color=#{0}>Canceled</color>", ColorUtility.ToHtmlStringRGB(this.cancelStatusColor));
                break;
            case TournamentStatus.Finished:
                if (this.progressHandler != null) this.progressHandler.OnPostProgress();
                if (tournament.Winner != null)
                {
                    if (this.status != null) this.status.text = "| " + string.Join(", ", tournament.Winner.Users.Select(user => user.Nick));
                    if (this.progressHandler != null) this.progressHandler.OnPostProgress();
                }
                else
                {
                    if (this.status != null) this.status.text = "| -";
                }
                break;
            default:
                if (this.progressHandler != null) this.progressHandler.OnPreProgress();
                if (this.status != null) this.status.text = "| not decided yet";
                break;
        }
    }

    public override void Initialize(Tournament tournament)
    {
    }
}
