using Gimmebreak.Backbone.Tournaments;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GUITournamentJoin : MonoBehaviour
{
    [SerializeField]
    private InputField privateCodeInput = default;
    [SerializeField]
    private Button joinButton = default;
    [SerializeField]
    private GUIErrorController error = default;
    [SerializeField]
    private GameObject processingIndicator = default;
    [SerializeField]
    private GameObject privateCodeJoinContainer = default;
    [SerializeField]
    private TournamentActionEvent onTournamentJoined = default;


    private IEnumerator JoinTournamentRoutine(string privateCode)
    {
        if (this.joinButton != null) this.joinButton.gameObject.SetActive(false);
        if (this.processingIndicator != null) this.processingIndicator.gameObject.SetActive(true);

        var joinOperation = BackboneManager.Client.SignupForTournament(privateCode);
        yield return joinOperation;
        switch (joinOperation.ReturnValue.ProcessStatus)
        {
            case TournamentSignUpStatus.NotSigned:
                if (this.error != null) this.error.ShowError("Operation not attempted.");
                break;
            case TournamentSignUpStatus.Ok:
                if (joinOperation.ReturnValue.InviteStatus == TournamentUserStatus.Confirmed)
                {
                    var tournament = BackboneManager.Client.Tournaments.TournamentList.FirstOrDefault(t => t.PrivateCode == privateCode);
                    if (tournament != null)
                    {
                        this.onTournamentJoined.Invoke(tournament);
                    }
                    else
                    {
                        if (this.error != null) this.error.ShowError("Signed up for private tournament however it could not be found in current list.");
                    }
                }
                else
                {
                    if (this.error != null) this.error.ShowError("Join tournament failed.");
                }
                break;
            case TournamentSignUpStatus.InvalidTournamentIdOrData:
                if (this.error != null) this.error.ShowError("Tournament does not exist.");
                break;
            case TournamentSignUpStatus.RequirementsNotMet:
                if (this.error != null) this.error.ShowError("Not met requirements.");
                break;
            case TournamentSignUpStatus.NotEnoughtForEntry:
                if (this.error != null) this.error.ShowError("Not enough for entry.");
                break;
            case TournamentSignUpStatus.NotOpenedForSignUp:
                if (this.error != null) this.error.ShowError("Tournament is not opened for signups.");
                break;
            case TournamentSignUpStatus.TournamentIsFull:
                if (this.error != null) this.error.ShowError("Tournament is full.");
                break;
            case TournamentSignUpStatus.DatabaseError:
                if (this.error != null) this.error.ShowError("Error has occured while processing the request.");
                break;
            default:
                break;
        }

        if (this.joinButton != null) this.joinButton.gameObject.SetActive(true);
        if (this.processingIndicator != null) this.processingIndicator.gameObject.SetActive(false);
    }

    public void JoinTournament()
    {
        if (this.error != null) this.error.HideError();
        if (this.privateCodeInput != null)
        {
            var privateCode = this.privateCodeInput.text;
            if (string.IsNullOrEmpty(privateCode))
            {
                if (this.error != null) this.error.ShowError("Code cannot be empty.");
            }
            else
            {
                if (privateCode.Length == 6)
                {
                    StartCoroutine(JoinTournamentRoutine(privateCode));
                }
                else
                {
                    if (this.error != null) this.error.ShowError("Entered code has invalid format.");
                }
            }
        }
    }

    public void Initialize()
    {
        if (this.privateCodeJoinContainer != null) this.privateCodeJoinContainer.gameObject.SetActive(true);
        if (this.privateCodeInput != null) this.privateCodeInput.text = string.Empty;
        if (this.error != null) this.error.HideError();
    }
}
