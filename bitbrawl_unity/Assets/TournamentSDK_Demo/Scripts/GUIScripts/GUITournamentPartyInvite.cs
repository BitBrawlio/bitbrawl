using System.Collections;
using System.Collections.Generic;
using Gimmebreak.Backbone.Tournaments;
using UnityEngine;
using UnityEngine.UI;

public class GUITournamentPartyInvite : MonoBehaviour
{
    private long tournamentId;

    [SerializeField]
    private Text infoText = default;
    [SerializeField]
    private InputField nicknameInput = default;
    [SerializeField]
    private Button inviteButton = default;
    [SerializeField]
    private GUIErrorController error = default;
    [SerializeField]
    private GameObject processingIndicator = default;
    [SerializeField]
    private GameObject inviteToPartyContainer = default;

    private IEnumerator InviteRoutine(string nick, int hash)
    {
        if (this.inviteButton != null) this.inviteButton.gameObject.SetActive(false);
        if (this.processingIndicator != null) this.processingIndicator.gameObject.SetActive(true);

        var inviteOperation = BackboneManager.Client.CreatePartyInviteForTournament(this.tournamentId, nick, hash);
        yield return inviteOperation;

        if (inviteOperation.ReturnValue.HasError)
        {
            if (this.error != null) this.error.ShowError(inviteOperation.ReturnValue.ErrorMessage);
        }
        else
        {
            switch (inviteOperation.ReturnValue.Status)
            {
                case TournamentCreatePartyInviteStatus.Ok:
                    if (this.inviteToPartyContainer != null) this.inviteToPartyContainer.gameObject.SetActive(false);
                    break;
                case TournamentCreatePartyInviteStatus.InvalidTournamentId:
                    if (this.error != null) this.error.ShowError("Could not invite player to party due to invalid tournament id.");
                    break;
                case TournamentCreatePartyInviteStatus.Unknown:
                case TournamentCreatePartyInviteStatus.NotAttempted:
                default:
                    if (this.error != null) this.error.ShowError("Could not invite player to party due to error.");
                    break;
            }
        }

        if (this.inviteButton != null) this.inviteButton.gameObject.SetActive(true);
        if (this.processingIndicator != null) this.processingIndicator.gameObject.SetActive(false);
    }

    public void Invite()
    {
        if (this.error != null) this.error.HideError();
        if (this.nicknameInput != null)
        {
            if (string.IsNullOrEmpty(this.nicknameInput.text))
            {
                if (this.error != null) this.error.ShowError("Nickname cannot be empty.");
            }
            else
            {
                var strings = this.nicknameInput.text.Split('#');
                if (strings.Length > 1)
                {
                    int hashNumber;
                    if (int.TryParse(strings[strings.Length - 1], out hashNumber))
                    {
                        string nickname = strings[0];
                        for (int i = 1; i < strings.Length - 2; i++)
                        {
                            nickname += "#" + strings[i];
                        }
                        StartCoroutine(InviteRoutine(nickname, hashNumber));
                    }
                    else
                    {
                        if (this.error != null) this.error.ShowError("Entered nickname has invalid format.");
                    }
                }
                else
                {
                    if (this.error != null) this.error.ShowError("Entered nickname has invalid format.");
                }
            }
        }
    }

    public void Initialize(long tournamentId)
    {
        this.tournamentId = tournamentId;
        if (this.inviteToPartyContainer != null) this.inviteToPartyContainer.gameObject.SetActive(true);
        if (this.nicknameInput != null) this.nicknameInput.text = string.Empty;
        if (this.error != null) this.error.HideError();
        if (this.infoText != null) this.infoText.text = string.Format("Your nick is <color=#57C2F2>{0}{1}</color>. Share it with person you want to play with.", BackboneManager.Client.User.UserNick, BackboneManager.Client.User.UserNickHash);
    }
}
