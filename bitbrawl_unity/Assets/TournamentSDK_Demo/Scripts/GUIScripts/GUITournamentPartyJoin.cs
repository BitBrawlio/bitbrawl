using System.Collections;
using System.Collections.Generic;
using Gimmebreak.Backbone.Tournaments;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GUITournamentPartyJoin : MonoBehaviour
{
    private long tournamentId;

    [SerializeField]
    private InputField partyCodeInput = default;
    [SerializeField]
    private Button joinButton = default;
    [SerializeField]
    private GUIErrorController error = default;
    [SerializeField]
    private GameObject processingIndicator = default;
    [SerializeField]
    private GameObject joinPartyContainer = default;
    [SerializeField]
    private UnityEvent onPartyJoined = default;


    private IEnumerator JoinPartyRoutine(string partyCode)
    {
        if (this.joinButton != null) this.joinButton.gameObject.SetActive(false);
        if (this.processingIndicator != null) this.processingIndicator.gameObject.SetActive(true);

        var inviteOperation = BackboneManager.Client.AcceptPartyInvite(this.tournamentId, partyCode);
        yield return inviteOperation;
        switch (inviteOperation.ReturnValue)
        {
            case TournamentAcceptPartyStatus.Ok:
                if (this.joinPartyContainer != null) this.joinPartyContainer.gameObject.SetActive(false);
                this.onPartyJoined.Invoke();
                break;
            case TournamentAcceptPartyStatus.InviteIsMalformed:
                if (this.error != null) this.error.ShowError("Could not join the party because invite is malformed.");
                break;
            case TournamentAcceptPartyStatus.PartyIsFull:
                if (this.error != null) this.error.ShowError("Could not join the party because it is full.");
                break;
            case TournamentAcceptPartyStatus.InviteNotExits:
            case TournamentAcceptPartyStatus.PartyNoLongerExits:
                if (this.error != null) this.error.ShowError("Could not join the party because it no longer exists.");
                break;
            case TournamentAcceptPartyStatus.TournamentRegistrationClosed:
                if (this.error != null) this.error.ShowError("Could not join the party because registration is already closed.");
                break;
            case TournamentAcceptPartyStatus.UserIsNotSignedUp:
                if (this.error != null) this.error.ShowError("Could not join the party because you are not signed up.");
                break;
            case TournamentAcceptPartyStatus.Unknown:
            case TournamentAcceptPartyStatus.NotAttempted:
            default:
                if (this.error != null) this.error.ShowError("Could not join the party due to an error.");
                break;
        }

        if (this.joinButton != null) this.joinButton.gameObject.SetActive(true);
        if (this.processingIndicator != null) this.processingIndicator.gameObject.SetActive(false);
    }

    public void JoinParty()
    {
        if (this.error != null) this.error.HideError();
        if (this.partyCodeInput != null)
        {
            var partyCode = this.partyCodeInput.text;
            if (string.IsNullOrEmpty(partyCode))
            {
                if (this.error != null) this.error.ShowError("Code cannot be empty.");
            }
            else
            {
                if (partyCode.Length == 6)
                {
                    StartCoroutine(JoinPartyRoutine(partyCode));
                }
                else
                {
                    if (this.error != null) this.error.ShowError("Entered code has invalid format.");
                }
            }
        }
    }

    public void Initialize(long tournamentId)
    {
        this.tournamentId = tournamentId;
        if (this.joinPartyContainer != null) this.joinPartyContainer.gameObject.SetActive(true);
        if (this.partyCodeInput != null) this.partyCodeInput.text = string.Empty;
        if (this.error != null) this.error.HideError();
    }
}
