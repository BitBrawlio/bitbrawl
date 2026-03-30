using Gimmebreak.Backbone.Core;
using Gimmebreak.Backbone.Tournaments;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GUIMainScreen : GUIScreen
{
    [SerializeField]
    private Text subtitleText = default;
    [SerializeField]
    private GUILoginScreen loginScreen = default;

    private void OnEnable()
    {
        if (BackboneManager.IsUserLoggedIn)
        {
            this.subtitleText.text = string.Format("Logged as <color=#57C2F2>{0}{1}</color>", BackboneManager.Client.User.UserNick, BackboneManager.Client.User.UserNickHash);

        }
    }

    private string GetSignupStatus(Tournament tournament)
    {
        if (tournament.Invite != null)
        {
            switch (tournament.Invite.Status)
            {
                case TournamentUserStatus.Unkown:
                    return "-";
                case TournamentUserStatus.Invited:
                    return "Not signed up";
                case TournamentUserStatus.Confirmed:
                    return "<color=#006D07>Signed up</color>";
                case TournamentUserStatus.Declined:
                    return "<color=#8E0707>Signed out</color>";
                case TournamentUserStatus.PartyNotFull:
                    return "<color=#8E0707>Party not full</color>";
                case TournamentUserStatus.ProcessingSignup:
                case TournamentUserStatus.ProcessingSignout:
                    return "Processing...";
                case TournamentUserStatus.ProcessingSignupFail:
                case TournamentUserStatus.ProcessingSignoutFail:
                    return "<color=#8E0707>Failed</color>";
                default:
                    return "-";
            }
        }
        else
        {
            return "Not signed up";
        }
    }


    public void Logout()
    {
        StartCoroutine(LogoutRoutine());
    }

    private IEnumerator LogoutRoutine()
    {
        if (BackboneManager.IsUserLoggedIn)
        {
            yield return BackboneManager.Client.Logout();
        }
        this.gameObject.SetActive(false);
        this.loginScreen.gameObject.SetActive(true);
    }
}
