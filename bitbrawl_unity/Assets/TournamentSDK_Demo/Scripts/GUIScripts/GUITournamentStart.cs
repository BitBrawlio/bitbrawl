using System.Collections;
using System.Collections.Generic;
using Gimmebreak.Backbone.Tournaments;
using UnityEngine;
using UnityEngine.UI;

public class GUITournamentStart : GUITournamentComponent
{
    private Tournament tournament;

    [SerializeField]
    private GUITimer timer = default;
    [SerializeField]
    private Text status = default;
    [SerializeField]
    private GUIProgressHandlerComponent progressHandler = default;

    private void OnDisable()
    {
        this.tournament = null;
    }

    public override void BindData(Tournament tournament)
    {
        this.tournament = tournament;
    }

    public override void Initialize(Tournament tournament)
    {
        this.tournament = tournament;
    }

    public override void OnHubStatusChanged(TournamentHubStatus newStatus)
    {
        if (this.tournament != null)
        {
            string date = this.tournament.Time.ToLocalTime().ToString("dd. MMM");
            string time = this.tournament.Time.ToLocalTime().ToString("t");
            switch (newStatus)
            {
                case TournamentHubStatus.RegistrationClosed:
                case TournamentHubStatus.RegistrationOpening:
                case TournamentHubStatus.RegistrationOpened:
                case TournamentHubStatus.RegistrationClosing:
                    if (this.timer != null) this.timer.StartCountdown(string.Format("| <b>{0}</b> {1} | {{0}}", date, time), this.tournament.Time.AddSeconds(15), this.status);
                    if (this.progressHandler != null) this.progressHandler.OnPreProgress();
                    break;
                case TournamentHubStatus.WaitingForTournamentStart:
                    if (this.timer != null) this.timer.StartCountdown(string.Format("| <b>{0}</b> {1} | {{0}}", date, time), this.tournament.Time.AddSeconds(15), this.status);
                    if (this.progressHandler != null) this.progressHandler.OnInProgress();
                    break;
                case TournamentHubStatus.Starting:
                case TournamentHubStatus.Started:
                    if (this.timer != null) this.timer.StopCountdown();
                    if (this.status != null) this.status.text = string.Format("| <b>{0}</b> {1} | Room will be ready soon", date, time);
                    if (this.progressHandler != null) this.progressHandler.OnInProgress();
                    break;
                default:
                    if (this.timer != null) this.timer.StopCountdown();
                    if (this.status != null) this.status.text = string.Format("| <b>{0}</b> {1}", date, time);
                    if (this.progressHandler != null) this.progressHandler.OnPostProgress();
                    break;
            }
        }
    }
}
