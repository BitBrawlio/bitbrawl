using Gimmebreak.Backbone.Tournaments;
using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class GUITournamentInfo : GUITournamentComponent
{
    private const string TIME_FORMAT_D = "{0:00}d {1:00}h {2:00}m {3:00}s";
    private const string TIME_FORMAT_H = "{0:00}h {1:00}m {2:00}s";
    private const string TIME_FORMAT_M = "{0:00}m {1:00}s";

    private WaitForSeconds waitOneSec = new WaitForSeconds(1);

    private Tournament tournament;
    private string loadedIconUrl;
    private string loadedImageUrl;
    
    [SerializeField] private GUIUrlImage tournamentIcon = default;
    
    [SerializeField] private TMP_Text tournamentName = default;
    [SerializeField] private TMP_Text tournamentDate = default;
    [SerializeField] private TMP_Text tournamentTimer = default;
    [SerializeField] private TMP_Text tournamentSignupCount = default;
    [SerializeField] private TMP_Text tournamentSignupStatus = default;
    
    private void OnEnable()
    {
        StartCoroutine(Timer());
        if (this.tournament != null)
        {
            if (this.tournamentIcon != null) this.tournamentIcon.LoadImage(this.tournament.IconUrl);
        }
    }

    private void OnDisable()
    {
        this.tournament = null;
    }

    private IEnumerator Timer()
    {
        while (true)
        {
            if (this.tournament != null &&
                this.tournamentTimer != null)
            {
                var time = this.tournament.Time.AddSeconds(15) - DateTime.UtcNow;
                if (this.tournament.Status == TournamentStatus.Canceled)
                {
                    this.tournamentTimer.text = "Canceled";
                }
                else if (time <= TimeSpan.Zero)
                {
                    switch (this.tournament.Status)
                    {
                        case TournamentStatus.Finished:
                            this.tournamentTimer.text = "Finished";
                            break;
                        case TournamentStatus.Canceled:
                            this.tournamentTimer.text = "Canceled";
                            break;
                        default:
                            this.tournamentTimer.text = "In progress";
                            break;
                    }
                }
                else if (time.Days > 0)
                {
                    this.tournamentTimer.text = string.Format(TIME_FORMAT_D, time.Days, time.Hours, time.Minutes, time.Seconds);
                }
                else if (time.Hours > 0)
                {
                    this.tournamentTimer.text = string.Format(TIME_FORMAT_H, time.Hours, time.Minutes, time.Seconds);
                }
                else
                {
                    this.tournamentTimer.text = string.Format(TIME_FORMAT_M, time.Minutes, time.Seconds);
                }
            }
            yield return waitOneSec;
        }
    }

    private void BindData()
    {
        if (this.tournament != null)
        {
            if (this.tournamentName != null) this.tournamentName.text = this.tournament.TournamentName;
            if (this.tournamentDate != null)
            {
                string date = this.tournament.Time.ToLocalTime().ToString("dd. MMM");
                string time = this.tournament.Time.ToLocalTime().ToString("t");
                this.tournamentDate.text = string.Format("<b>{0}</b> {1}", date, time);
            }
            if (this.tournamentSignupCount != null)
            {
                if (TournamentMatchHandler.instance.isRoomFull)
                {
                    this.tournamentSignupCount.text = string.Format("{0}/{1}", this.tournament.MaxInvites, this.tournament.MaxInvites);
                }
                else
                {
                    this.tournamentSignupCount.text = string.Format("{0}/{1}", this.tournament.CurrentInvites, this.tournament.MaxInvites);
                }
            }
            if (this.tournamentSignupStatus != null) this.tournamentSignupStatus.text = GetSignupStatus();
            if (isActiveAndEnabled)
            {
                if (this.tournamentIcon != null) this.tournamentIcon.LoadImage(this.tournament.IconUrl);
            }
            
        }
    }

    private string GetSignupStatus()
    {
        if (this.tournament.Invite != null)
        {
            switch (this.tournament.Invite.Status)
            {
                case TournamentUserStatus.Unkown:
                    return "-";
                case TournamentUserStatus.Invited:
                    return "Not signed up";
                case TournamentUserStatus.Confirmed:
                    return "Signed up";
                case TournamentUserStatus.Declined:
                    return "Signed out";
                case TournamentUserStatus.PartyNotFull:
                    return "Party not full";
                case TournamentUserStatus.ProcessingSignup:
                case TournamentUserStatus.ProcessingSignout:
                    return "Processing...";
                case TournamentUserStatus.ProcessingSignupFail:
                case TournamentUserStatus.ProcessingSignoutFail:
                    return "Failed";
                default:
                    return "-";
            }
        }
        else
        {
            return "Not signed up";
        }
    }

    public override void Initialize(Tournament tournament)
    {
        this.tournament = tournament;
    }

    public override void BindData(Tournament tournament)
    {
        this.tournament = tournament;
        BindData();
    }

}
