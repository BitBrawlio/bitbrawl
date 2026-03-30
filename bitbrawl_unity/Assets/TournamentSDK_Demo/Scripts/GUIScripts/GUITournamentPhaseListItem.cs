using Gimmebreak.Backbone.Tournaments;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GUITournamentPhaseListItem : GUIGroupListItemController<GUITournamentPhaseListItem.TournamentPhaseItem>
{
    public struct TournamentPhaseItem
    {
        public long tournamentId;
        public int phaseId;
        public GUITournamentPhases tournamentPhases;
    }

    private List<GUITournamentRoundListItem.TournamentRoundItem> rounds = new List<GUITournamentRoundListItem.TournamentRoundItem>();

    [SerializeField]
    private Text title = default;
    [SerializeField]
    private Text status = default;
    [SerializeField]
    private Button showArenaButton = default;
    [SerializeField]
    private Button showBracketButton = default;
    [SerializeField]
    private Button showRoundRobinButton = default;
    [SerializeField]
    private Image activePhaseImage = default;
    [SerializeField]
    private GameObject statsContainer = default;
    [SerializeField]
    private Text currentPosition = default;
    [SerializeField]
    private Text totalPoints = default;
    [SerializeField]
    private GUITournamentRoundList roundList = default;
    [SerializeField]
    private GUIWarningController phaseWarning = default;
    [SerializeField]
    private GUITimelineProgressHandler phaseProgressHandler = default;
    [SerializeField]
    private GameObject finishContainer = default;
    [SerializeField]
    private Text finishTitle = default;
    [SerializeField]
    private Text finishStatus = default;
    [SerializeField]
    private GUIWarningController finishWarning = default;
    [SerializeField]
    private GUITimelineProgressHandler finishProgressHandler = default;
    [SerializeField]
    private CanvasGroup contentCanvasGroup = default;
    [SerializeField]
    private GameObject phaseTimeContainer = default;
    [SerializeField]
    private GUITimer phaseFinishTimer = default;
    [SerializeField]
    private Text phaseFinishTimerText = default;

    [SerializeField]
    private TournamentPhaseActionEvent onOpenBracket = default;
    [SerializeField]
    private TournamentPhaseActionEvent onOpenArena = default;
    [SerializeField]
    private TournamentPhaseActionEvent onOpenRoundRobin = default;

    private GUITournamentPhases guiTournamentPhases;

    public void BindData(TournamentPhaseItem item)
    {
        guiTournamentPhases = item.tournamentPhases;
        guiTournamentPhases.AddPhaseItem(this);
        SetActiveImage(false);
        Tournament tournament = BackboneManager.Client.Tournaments.GetTournamentById(item.tournamentId);
        if (tournament != null)
        {
            TournamentPhase phase = tournament.GetTournamentPhaseById(item.phaseId);
            if (phase != null)
            {
                bool isUserKnockedOut = IsUserKnockedOut(tournament, phase);
                bool isUserFinished = isUserKnockedOut || phase.UserPlayedRoundCount >= phase.Rounds.Count;

                if (this.title != null) this.title.text = string.Format("Phase {0}", phase.Id);
                if (this.status != null) this.status.text = string.Format("| {0}", GetPhaseType(phase));

                if (this.roundList != null)
                {
                    this.rounds.Clear();
                    for (int i = 0; i < phase.Rounds.Count; i++)
                    {
                        var round = phase.Rounds[i];
                        if (!isUserKnockedOut || phase.UserPlayedRoundCount >= round.Id)
                        {
                            this.rounds.Add(new GUITournamentRoundListItem.TournamentRoundItem()
                            {
                                tournamentId = item.tournamentId,
                                phaseId = item.phaseId,
                                roundId = round.Id
                            });
                        }
                    }
                    this.roundList.InitializeList(this.rounds);
                }

                if (this.phaseTimeContainer != null)
                {
                    if (tournament.CurrentPhaseId == phase.Id &&
                        tournament.PhaseCount > phase.Id)
                    {
                        this.phaseTimeContainer.SetActive(true);
                        if (this.phaseFinishTimer != null) this.phaseFinishTimer.StartCountdown("{0}", tournament.NextPhase, this.phaseFinishTimerText);
                    }
                    else
                    {
                        this.phaseTimeContainer.SetActive(false);
                        if (this.phaseFinishTimer != null) this.phaseFinishTimer.StopCountdown();
                    }
                }

                if (this.statsContainer != null) this.statsContainer.gameObject.SetActive(phase.UserIsParticipating);
                if (phase.UserIsParticipating)
                {
                    if (this.currentPosition != null) this.currentPosition.text = GetUserPosition(phase);
                    if (this.totalPoints != null) this.totalPoints.text = string.Format("<b>Total points</b> | {0}pts", phase.UserPoints);
                }

                if (phase.UserIsParticipating &&
                    !isUserKnockedOut &&
                    isUserFinished &&
                    phase.Id == tournament.CurrentPhaseId &&
                    tournament.Invite.FinalPlace == 0)
                {
                    if (phase.Id < tournament.PhaseCount)
                    {
                        TournamentPhase nextPhase = tournament.GetTournamentPhaseById(item.phaseId + 1);
                        string position = phase.UserPositionTop == phase.UserPositionBottom ? phase.UserPositionTop.ToString() : string.Format("{0}-{1}", phase.UserPositionTop, phase.UserPositionBottom);
                        if (phase.HasGroups)
                        {
                            if (tournament.PartySize == 1)
                            {
                                if (this.phaseWarning != null) this.phaseWarning.ShowWarning(string.Format("Top {0} players from the group move to next phase, your current position is #{1}.", nextPhase.MaxPlayers / phase.GroupCount, position));
                            }
                            else
                            {
                                if (this.phaseWarning != null) this.phaseWarning.ShowWarning(string.Format("Top {0} teams from the group move to next phase, your current position is #{1}.", nextPhase.MaxTeams / phase.GroupCount, position));
                            }
                        }
                        else
                        {
                            if (tournament.PartySize == 1)
                            {
                                if (this.phaseWarning != null) this.phaseWarning.ShowWarning(string.Format("Top {0} players move to next phase, your current position is #{1}.", nextPhase.MaxPlayers, position));
                            }
                            else
                            {
                                if (this.phaseWarning != null) this.phaseWarning.ShowWarning(string.Format("Top {0} teams move to next phase, your current position is #{1}.", nextPhase.MaxTeams, position));
                            }
                        }
                    }
                    else
                    {
                        if (this.phaseWarning != null) this.phaseWarning.ShowWarning("Your final placement will be calculated after all matches are finished.");
                    }
                }
                else
                {
                    if (this.phaseWarning != null) this.phaseWarning.HideWarning();
                }

                if (tournament.Status == TournamentStatus.Finished ||
                    tournament.Status == TournamentStatus.Canceled)
                {
                    if (this.contentCanvasGroup != null) this.contentCanvasGroup.enabled = false;
                    if (this.phaseProgressHandler != null) this.phaseProgressHandler.OnPostProgress();
                    if (this.finishProgressHandler != null) this.finishProgressHandler.OnPostProgress();
                }
                else
                {
                    if (this.contentCanvasGroup != null) this.contentCanvasGroup.enabled = true;
                    if (phase.Id > tournament.CurrentPhaseId)
                    {
                        if (this.phaseProgressHandler != null) this.phaseProgressHandler.OnPreProgress();
                    }
                    else if (phase.Id == tournament.CurrentPhaseId)
                    {
                        if (isUserKnockedOut)
                        {
                            if (this.phaseProgressHandler != null) this.phaseProgressHandler.OnPostProgress();
                            if (this.finishProgressHandler != null) this.finishProgressHandler.OnInProgress();
                        }
                        else
                        {
                            if (this.phaseProgressHandler != null) this.phaseProgressHandler.OnInProgress();
                        }
                    }
                    else
                    {
                        if (this.phaseProgressHandler != null) this.phaseProgressHandler.OnPostProgress();
                        if (this.finishProgressHandler != null) this.finishProgressHandler.OnPostProgress();
                    }
                }



                if (phase.UserIsParticipating &&
                    !isUserKnockedOut &&
                    tournament.Status == TournamentStatus.Finished &&
                    phase.Id == tournament.PhaseCount &&
                    tournament.Invite.FinalPlace > 1)
                {
                    if (this.finishContainer != null) this.finishContainer.gameObject.SetActive(true);
                    if (this.finishTitle != null) this.finishTitle.text = "Your place";
                    if (this.finishStatus != null) this.finishStatus.text = GetUserFinalPlace(tournament);
                    if (this.finishWarning != null) this.finishWarning.HideWarning();
                }
                else
                {
                    if (this.finishContainer != null) this.finishContainer.gameObject.SetActive(isUserKnockedOut);
                    if (isUserKnockedOut)
                    {
                        if (this.finishTitle != null) this.finishTitle.text = "Knocked out";
                        if (this.finishStatus != null) this.finishStatus.text = GetUserFinalPlace(tournament);
                        if (tournament.Invite.PrizeDelivered)
                        {
                            if (this.finishWarning != null) this.finishWarning.HideWarning();
                        }
                        else
                        {
                            if (this.finishWarning != null) this.finishWarning.ShowWarning("You are out ;(. Any prizes will be delivered after tournament is finished.");
                        }
                    }
                }
            }
        }
    }

    private bool IsUserKnockedOut(Tournament tournament, TournamentPhase phase)
    {
        if (phase.UserIsParticipating)
        {
            // check if user met elimination criteria
            switch (phase.Type)
            {
                case TournamentPhaseType.Arena:
                case TournamentPhaseType.RoundRobin:
                    if (phase.MaxLoses > 0 && phase.UserLoses >= phase.MaxLoses)
                    {
                        return true;
                    }
                    break;
                case TournamentPhaseType.SingleEliminationBracket:
                case TournamentPhaseType.DynamicBrackets:
                    if (phase.UserLoses > 0)
                    {
                        return true;
                    }
                    break;
                case TournamentPhaseType.DoubleEliminationBracket:
                    if (phase.UserLoses > 1)
                    {
                        return true;
                    }
                    break;
            }
            // check if user is not in next pahse (got eliminated by poor final score)
            if (phase.Id < tournament.PhaseCount &&
                phase.Id < tournament.CurrentPhaseId)
            {
                TournamentPhase nextPhase = tournament.GetTournamentPhaseById(phase.Id + 1);
                return !nextPhase.UserIsParticipating;
            }
        }
        return false;
    }

    private string GetUserFinalPlace(Tournament tournament)
    {
        if (tournament.Invite.FinalPlace > 0)
        {
            return string.Format("| You finished <b>#{0}</b>", tournament.Invite.FinalPlace);
        }
        else
        {
            return "| Waiting for final placement...";
        }
    }

    private string GetUserPosition(TournamentPhase phase)
    {
        string position = phase.UserPositionTop == phase.UserPositionBottom ? phase.UserPositionTop.ToString() : string.Format("{0}-{1}", phase.UserPositionTop, phase.UserPositionBottom);
        return string.Format("<b>Position</b> {0}/{1}", position, phase.HasGroups ? phase.GroupSize : phase.MaxTeams);
    }

    private string GetPhaseType(TournamentPhase phase)
    {
        switch (phase.Type)
        {
            case TournamentPhaseType.Arena:
                if (phase.MaxLoses > 1)
                {
                    return string.Format("Arena | Max {0} loses", phase.MaxLoses);
                }
                else if (phase.MaxLoses == 1)
                {
                    return "Arena | Deathmatch";
                }
                else
                {
                    return "Arena";
                }
            case TournamentPhaseType.SingleEliminationBracket:
            case TournamentPhaseType.DynamicBrackets:
                return "SE bracket";
            case TournamentPhaseType.DoubleEliminationBracket:
                return "DE bracket";
            case TournamentPhaseType.RoundRobin:
                if (phase.MaxLoses > 1)
                {
                    return string.Format("RR Group | Max {0} loses", phase.MaxLoses);
                }
                else if (phase.MaxLoses == 1)
                {
                    return "RR Group | Deathmatch";
                }
                else
                {
                    return "RR Group";
                }
            default:
                return "-";
        }
    }

    protected override void OnInitializeItem(TournamentPhaseItem item)
    {
        BindData(item);
        if (TournamentSingleton.instance.hubScreen.activePhaseID.Value < 0)
        {
            SetPhaseActive();
        }
    }

    protected override void OnRefreshItem(TournamentPhaseItem item)
    {
        BindData(item);
    }

    public void OpenBracket()
    {
        Tournament tournament = BackboneManager.Client.Tournaments.GetTournamentById(ListItem.tournamentId);
        if (tournament != null)
        {
            this.onOpenBracket.Invoke(tournament, ListItem.phaseId);
        }
    }

    public void OpenArena()
    {
        Tournament tournament = BackboneManager.Client.Tournaments.GetTournamentById(ListItem.tournamentId);
        if (tournament != null)
        {
            this.onOpenArena.Invoke(tournament, ListItem.phaseId);
        }
    }

    public void OpenRoundRobin()
    {
        Tournament tournament = BackboneManager.Client.Tournaments.GetTournamentById(ListItem.tournamentId);
        if (tournament != null)
        {
            this.onOpenRoundRobin.Invoke(tournament, ListItem.phaseId);
        }
    }

    public void SetPhaseActive()
    {
        int activeTournamentID = TournamentSingleton.instance.hubScreen.activePhaseID.Value;
        if (ListItem.phaseId != activeTournamentID)
        {
            TournamentSingleton.instance.hubScreen.SetActivePhase(ListItem, this);
            SetActiveImage(true);
            guiTournamentPhases.UpdateActivePhase(ListItem.phaseId);
        }
    }

    public void SetPhaseInactive(int newPhaseID)
    {
        if (ListItem.phaseId != newPhaseID)
            SetActiveImage(false);
    }

    public void SetActiveImage(bool isActive)
    {
        Color newColor = new Color() {r = activePhaseImage.color.r, g = activePhaseImage.color.g, b = activePhaseImage.color.b, a = (isActive)? 0.2f : 0 };
        activePhaseImage.color = newColor;
    }
}
