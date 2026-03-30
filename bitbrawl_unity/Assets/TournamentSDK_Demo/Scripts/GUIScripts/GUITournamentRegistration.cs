using System;
using System.Collections;
using System.Collections.Generic;
using Gimmebreak.Backbone.Core;
using Gimmebreak.Backbone.Notifications;
using Gimmebreak.Backbone.Tournaments;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Serializable]
public class JoinPartyEvent : UnityEvent<long>
{

}

[Serializable]
public class JoinPartyChatEvent : UnityEvent<long>
{

}

[Serializable]
public class LeavePartyChatEvent : UnityEvent<long>
{

}

[Serializable]
public class SharePartyCodeEvent : UnityEvent<Tournament, string>
{

}

public class GUITournamentRegistration : GUITournamentComponent
{
    private List<GUITournamentPartyListItem.PartyMemeber> partyMembers = new List<GUITournamentPartyListItem.PartyMemeber>();
    private HashSet<long> processingPartyMembers = new HashSet<long>();
    private List<TournamentPartyInviteNotification> partyInvites = new List<TournamentPartyInviteNotification>();
    private Tournament tournament;
    private ITournamentHubController tournamentHubController;
    private string partyCode;

    [SerializeField]
    private Text registrationStatus = default;
    [SerializeField]
    private Color successTextColor = default;
    [SerializeField]
    private Color failTextColor = default;
    [SerializeField]
    private Button signupButton = default;
    [SerializeField]
    private GameObject signupIndicator = default;
    [SerializeField]
    private GUITournamentPartyList partyList = default;
    [SerializeField]
    private GUITournamentPartyInviteList partyInviteList = default;
    [SerializeField]
    private GUIWarningController warning = default;
    [SerializeField]
    private GUIErrorController error = default;
    [SerializeField]
    private GUIProgressHandlerComponent progressHandler = default;
    [SerializeField]
    private GameObject joinOrCreateContainer = default;
    [SerializeField]
    private GameObject partyCodeContainer = default;
    [SerializeField]
    private Text partyCodeText = default;
    [SerializeField]
    private GUITimer registrationOpensTimer = default;
    [SerializeField]
    private bool enablePartyCodeInvite = default;
    [SerializeField]
    private bool enablePartySlotInvite = default;

    [SerializeField]
    private JoinPartyEvent onJoinParty = default;
    [SerializeField]
    private JoinPartyChatEvent onJoinPartyChat = default;
    [SerializeField]
    private LeavePartyChatEvent onLeavePartyChat = default;
    [SerializeField]
    private SharePartyCodeEvent onSharePartyCode = default;

    private void OnEnable()
    {
        if (!this.enablePartyCodeInvite && !this.enablePartySlotInvite)
        {
            this.enablePartyCodeInvite = true;
        }

        BackboneManager.Client.LoadNotifications()
            .FinishCallback(() => {
                BindData(this.tournament);
            })
            .Run(this);
    }

    private void OnDisable()
    {
        if (this.tournament != null &&
            this.tournament.Party != null)
        {
            this.onLeavePartyChat.Invoke(this.tournament.Party.PartyId);
        }
        this.tournament = null;
        this.tournamentHubController = null;
    }

    private string GetTournamentRegistrationStatus()
    {
        switch (this.tournament.Status)
        {
            case TournamentStatus.NotStarted:
                return "not yet open";
            case TournamentStatus.InvitationOpen:
                return "open";
            default:
                return "closed";
        }
    }

    private string GetUserRegistrationStatus()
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
                    return string.Format("<color=#{0}>Signed up</color>", ColorUtility.ToHtmlStringRGB(this.successTextColor));
                case TournamentUserStatus.Declined:
                    return string.Format("<color=#{0}>Signed out</color>", ColorUtility.ToHtmlStringRGB(this.failTextColor));
                case TournamentUserStatus.PartyNotFull:
                    return string.Format("<color=#{0}>Party not full</color>", ColorUtility.ToHtmlStringRGB(this.failTextColor));
                case TournamentUserStatus.ProcessingSignup:
                case TournamentUserStatus.ProcessingSignout:
                    return "Processing...";
                case TournamentUserStatus.ProcessingSignupFail:
                case TournamentUserStatus.ProcessingSignoutFail:
                    return string.Format("<color=#{0}>Failed</color>", ColorUtility.ToHtmlStringRGB(this.failTextColor));
                case TournamentUserStatus.KickedOutByAdmin:
                    return string.Format("<color=#{0}>Removed by admin</color>", ColorUtility.ToHtmlStringRGB(this.failTextColor));
                default:
                    return "-";
            }
        }
        else if (this.tournament.IsInvitationOnly)
        {
            return "Not invited";
        }
        else
        {
            return "Not signed up";
        }
    }

    private IEnumerator SignUpRoutine()
    {
        if (this.signupButton != null) this.signupButton.gameObject.SetActive(false);
        if (this.signupIndicator != null) this.signupIndicator.SetActive(true);
        if (this.error != null) this.error.HideError();

        var signUpOperation = BackboneManager.Client.SignupForTournament(this.tournament.Id);
        yield return signUpOperation;
        Debug.Log("SignUp InviteStatus: " + signUpOperation.ReturnValue.InviteStatus);
        Debug.Log("SignUp ProcessStatus: " + signUpOperation.ReturnValue.ProcessStatus);
        switch (signUpOperation.ReturnValue.ProcessStatus)
        {
            case TournamentSignUpStatus.TournamentIsFull:
                {
                    TournamentSingleton.instance.screenView.RoomFullPopup();
                    TournamentMatchHandler.instance.isRoomFull = true;
                    this.tournamentHubController.RefreshActiveMatch();
                    break;
                }
            case TournamentSignUpStatus.NotOpenedForSignUp:
                {
                    TournamentSingleton.instance.screenView.RegistrationIsClosedPopup();
                    break;
                }
        }
        if (signUpOperation.ReturnValue.HasError)
        {
            Debug.LogError("SignUp error: " + signUpOperation.ReturnValue.ErrorMessage);
            if (this.error != null) this.error.ShowError(string.Format("Registration failed with error: {0}", signUpOperation.ReturnValue.ErrorMessage));
        }

        BindData(this.tournament);

        if (this.signupIndicator != null) this.signupIndicator.SetActive(false);

        if (signUpOperation.ReturnValue.InviteStatus == TournamentUserStatus.Confirmed &&
            this.tournament.PartySize > 1)
        {
            yield return new WaitForSeconds(0.5f);
            JoinParty();
        }
    }

    public void SignUp()
    {
        if (isActiveAndEnabled &&
            this.tournament != null)
        {
            StartCoroutine(SignUpRoutine());
        }
    }

    public override void BindData(Tournament tournament)
    {
        Debug.Log("BindData TournamentRegis");
        if (this.tournament != null && this.tournament.Id != tournament.Id)
        {
            TournamentMatchHandler.instance.isRoomFull = false;
        }
        this.tournament = tournament;
        bool isUserSignedUp = this.tournament.Invite != null && this.tournament.Invite.Status == TournamentUserStatus.Confirmed;
        bool isPartyCreated = isUserSignedUp && this.tournament.PartySize > 1 && this.tournament.Party != null && (this.tournament.Party.PartyUsers.Count > 1 || !string.IsNullOrEmpty(this.partyCode));

        if (this.warning != null)
        {
            if (this.tournament.Status == TournamentStatus.NotStarted)
            {
                string date = this.tournament.InvitationOpenTime.ToLocalTime().ToString("dd. MMM");
                string time = this.tournament.InvitationOpenTime.ToLocalTime().ToString("t");
                this.warning.ShowWarning(string.Format("Registration will open on <b>{0}</b> at <b>{1}</b>.", date, time));
            }
            else if (this.tournament.Invite != null)
            {
                if (this.tournament.Invite.Status == TournamentUserStatus.Confirmed &&
                            this.tournament.PartySize != this.tournament.Party.PartyUsers.Count)
                {
                    this.warning.ShowWarning(string.Format("({0}/{1}) Your party is not filled. Form a full party before tournament starts.", this.tournament.Party.PartyUsers.Count, this.tournament.PartySize));
                }
                else
                {
                    this.warning.HideWarning();
                }
            }
            else if (this.tournament.IsInvitationOnly)
            {
                this.warning.ShowWarning("This tournament is only for invited players.");
            }
            else
            {
                this.warning.HideWarning();
            }
        }
        if (this.registrationStatus != null)
        {
            if (this.tournament.Status == TournamentStatus.NotStarted &&
                this.registrationOpensTimer != null)
            {
                this.registrationOpensTimer.StartCountdown(string.Format("{0} | {{0}}", GetTournamentRegistrationStatus()), this.tournament.InvitationOpenTime, this.registrationStatus);
            }
            else
            {
                if (this.registrationOpensTimer != null)
                {
                    this.registrationOpensTimer.StopCountdown();
                }
                this.registrationStatus.text = string.Format("{0} | {1}", GetTournamentRegistrationStatus(), GetUserRegistrationStatus());
            }
        }
        if (this.signupButton != null)
        {
            if (TournamentMatchHandler.instance.isRoomFull)
            {
                this.signupButton.interactable = false;
                this.signupButton.gameObject.SetActive(false);
            }
            else
            {
                switch (this.tournament.Status)
                {
                    case TournamentStatus.NotStarted:
                        this.signupButton.interactable = false;

                        if(this.tournamentHubController.Status==TournamentHubStatus.RegistrationOpened)
                            this.signupButton.gameObject.SetActive(true);
                        break;
                    case TournamentStatus.InvitationOpen:
                        if (this.tournament.Invite != null &&
                            this.tournament.Invite.Status == TournamentUserStatus.Confirmed)
                        {
                            this.signupButton.gameObject.SetActive(false);
                        }
                        else if (this.tournament.IsInvitationOnly)
                        {
                            this.signupButton.interactable = false;
                            this.signupButton.gameObject.SetActive(true);
                            if (this.tournament.Invite != null &&
                                (this.tournament.Invite.Status == TournamentUserStatus.Invited ||
                                this.tournament.Invite.Status == TournamentUserStatus.ProcessingSignupFail))
                            {
                                this.signupButton.interactable = true;
                            }
                        }
                        else if (!this.tournament.IsInvitationOnly &&
                                (this.tournament.Invite == null ||
                                this.tournament.Invite.Status == TournamentUserStatus.Invited ||
                                this.tournament.Invite.Status == TournamentUserStatus.ProcessingSignupFail))
                        {
                            this.signupButton.interactable = true;
                            this.signupButton.gameObject.SetActive(true);
                        }
                        else
                        {
                            this.signupButton.gameObject.SetActive(true);
                            this.signupButton.interactable = false;
                        }
                        break;
                    default:
                        this.signupButton.gameObject.SetActive(false);
                        break;
                }
            }
        }
        if (this.partyList != null)
        {
            if (isPartyCreated ||
                (this.enablePartySlotInvite &&
                this.tournament.PartySize > 1 &&
                this.tournament.Party != null))
            {
                this.partyList.gameObject.SetActive(true);
                this.partyMembers.Clear();
                for (int i = 0; i < this.tournament.PartySize; i++)
                {
                    long userId = 0;
                    TournamentParty.User user = null;
                    if (i < this.tournament.Party.PartyUsers.Count)
                    {
                        user = this.tournament.Party.PartyUsers[i];
                        userId = user.UserId;
                    }
                    this.partyMembers.Add(new GUITournamentPartyListItem.PartyMemeber()
                    {
                        tournamentId = this.tournament.Id,
                        userId = userId,
                        user = user,
                        isProcessing = this.processingPartyMembers.Contains(userId),
                        showInviteButton = this.enablePartySlotInvite
                    });
                }
                this.partyList.InitializeList(this.partyMembers);
            }
            else
            {
                this.partyList.gameObject.SetActive(false);
            }
        }
        if (this.partyInviteList != null)
        {
            if (this.tournament.PartySize > 1 &&
                this.enablePartySlotInvite)
            {
                this.partyInvites.Clear();
                if (this.tournamentHubController != null)
                {
                    this.partyInvites.AddRange(this.tournamentHubController.PartyInvites);
                }
                else
                {
                    this.partyInvites.AddRange(BackboneManager.Client.Notifications.GetNotificationByType(NotificationType.TournamentPartyInvite).ConvertAll(notification => (TournamentPartyInviteNotification)notification));
                }
                this.partyInvites.RemoveAll(invite => invite.IsDismissed || invite.TournamentId != this.tournament.Id);
                this.partyInviteList.gameObject.SetActive(isUserSignedUp && this.partyInvites.Count > 0);
                this.partyInviteList.InitializeList(this.partyInvites);
            }
            else
            {
                this.partyInviteList.gameObject.SetActive(false);
            }
        }
        if (this.progressHandler != null)
        {
            switch (this.tournament.Status)
            {
                case TournamentStatus.NotStarted:
                    this.progressHandler.OnPreProgress();
                    break;
                case TournamentStatus.InvitationOpen:
                    this.progressHandler.OnInProgress();
                    break;
                default:
                    this.progressHandler.OnPostProgress();
                    break;
            }
        }

        if (this.joinOrCreateContainer != null)
        {
            if (isPartyCreated || !isUserSignedUp || !this.enablePartyCodeInvite || this.tournament.PartySize == 1)
            {
                this.joinOrCreateContainer.SetActive(false);
            }
            else
            {
                this.joinOrCreateContainer.SetActive(true);
            }
        }

        if (this.partyCodeContainer != null)
        {
            if (isPartyCreated &&
                this.tournament.Status == TournamentStatus.InvitationOpen &&
                this.enablePartyCodeInvite)
            {
                this.partyCodeContainer.SetActive(true);
                this.partyCodeText.text = this.partyCode;
            }
            else
            {
                this.partyCodeContainer.SetActive(false);
            }
        }

        if (isPartyCreated &&
            string.IsNullOrEmpty(this.partyCode) &&
            this.tournament.Status == TournamentStatus.InvitationOpen &&
            this.enablePartyCodeInvite)
        {
            CreatePartyCode();
        }

        if (isPartyCreated)
        {
            this.onJoinPartyChat.Invoke(this.tournament.Party.PartyId);
        }
    }

    public void CreatePartyCode()
    {
        if (isActiveAndEnabled &&
            this.tournament != null)
        {
            StartCoroutine(CreatePartyCodeRoutine());
        }
    }

    private IEnumerator CreatePartyCodeRoutine()
    {
        this.partyCode = "Loading...";
        BindData(this.tournament);

        var createPartyCodeOperation = BackboneManager.Client.CreatePartyCodeForTournament(this.tournament.Id);
        yield return createPartyCodeOperation;
        switch (createPartyCodeOperation.ReturnValue.Status)
        {
            case TournamentCreatePartyCodeStatus.Ok:
                this.partyCode = createPartyCodeOperation.ReturnValue.PartyCode;
                if (this.error != null) this.error.HideError();
                break;
            case TournamentCreatePartyCodeStatus.Unknown:
            case TournamentCreatePartyCodeStatus.NotAttempted:
            case TournamentCreatePartyCodeStatus.InvalidTournamentId:
            default:
                this.partyCode = null;
                if (this.error != null) this.error.ShowError("Could not create tournament party due to error.");
                break;
        }

        BindData(this.tournament);
    }

    public void JoinParty()
    {
        this.onJoinParty.Invoke(this.tournament.Id);
    }


    public void RemovePartyUser(long userId)
    {
        if (isActiveAndEnabled &&
            this.tournament != null)
        {
            StartCoroutine(RemovePartyUserRoutine(userId));
        }
    }

    private IEnumerator RemovePartyUserRoutine(long userId)
    {
        this.processingPartyMembers.Add(userId);
        BindData(this.tournament);

        var partyId = this.tournament.Party.PartyId;
        var removeOperation = BackboneManager.Client.RemovePartyUser(this.tournament.Id, userId);
        yield return removeOperation;
        switch (removeOperation.ReturnValue)
        {
            case TournamentRemoveUserStatus.Ok:
                if (userId == BackboneManager.Client.User.UserId)
                {
                    this.partyCode = null;
                }
                this.onLeavePartyChat.Invoke(partyId);
                if (this.error != null) this.error.HideError();
                break;
            case TournamentRemoveUserStatus.UserIsNotPartyLeader:
                if (this.error != null) this.error.ShowError("Only party leader can remove players.");
                break;
            case TournamentRemoveUserStatus.TournamentRegistrationClosed:
                if (this.error != null) this.error.ShowError("Cannot modify party after registration closes.");
                break;
            case TournamentRemoveUserStatus.UserIsNotSignedUp:
                if (this.error != null) this.error.ShowError("Could not remove player that is not signed up.");
                break;
            case TournamentRemoveUserStatus.Unknown:
            case TournamentRemoveUserStatus.NotAttempted:
            default:
                if (this.error != null) this.error.ShowError("Could not remove player from party due to error.");
                break;
        }

        this.processingPartyMembers.Remove(userId);
        BindData(this.tournament);
    }

    public void ProcessPartyInvite(TournamentPartyInviteNotification partyInvite, bool isAccepted)
    {
        if (isActiveAndEnabled &&
            this.tournament != null)
        {
            if (isAccepted)
            {
                BackboneManager.Client.AcceptPartyInvite(partyInvite.TournamentId, partyInvite.PartyInviteId)
                    .FinishCallback(() =>
                    {
                        BindData(this.tournament);
                    })
                    .Run(this);
            }
            else
            {
                BackboneManager.Client.DeclinePartyInvite(partyInvite.PartyInviteId)
                    .FinishCallback(() =>
                    {
                        BindData(this.tournament);
                    })
                    .Run(this);
            }
            if (this.partyInviteList != null)
            {
                this.partyInviteList.RefreshList();
            } 
        }
    }

    public void SharePartyCode()
    {
        this.onSharePartyCode.Invoke(this.tournament, this.partyCode);
    }

    public override void Initialize(Tournament tournament)
    {
        this.tournament = tournament;
        if (tournament.Party != null)
        {
            this.partyCode = tournament.Party.PartyCode;
        }
        else
        {
            this.partyCode = null;
        }
        this.processingPartyMembers.Clear();
        if (this.error != null) this.error.HideError();
    }

    public override void OnHubInitialized(ITournamentHubController controller)
    {
        this.tournamentHubController = controller;
        base.OnHubInitialized(controller);
    }
}
