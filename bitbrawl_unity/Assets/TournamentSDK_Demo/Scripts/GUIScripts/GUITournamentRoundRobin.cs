using Gimmebreak.Backbone.Core;
using Gimmebreak.Backbone.Tournaments;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GUITournamentRoundRobin : MonoBehaviour
{
    private List<GUITournamentRoundRobinRoundButtonListItem.TournamentRoundRobinRoundButtonItem> roundButtons = new List<GUITournamentRoundRobinRoundButtonListItem.TournamentRoundRobinRoundButtonItem>();
    private List<GUITournamentRoundRobinMatchListItem.TournamentMatchItem> roundRobinMatches = new List<GUITournamentRoundRobinMatchListItem.TournamentMatchItem>();

    private long tournamentId;
    private int phaseId;
    private int roundId;
    private int groupId;

    [SerializeField]
    private GUITournamentRoundRobinRoundButtonList tournamentRoundButtonList = default;
    [SerializeField]
    private GUITournamentRoundRobinMatchList tournamentRoundRobinMatchList = default;
    [SerializeField]
    private GameObject roundRobinContainer = default;
    [SerializeField]
    private GameObject loadingIndicator = default;
    [SerializeField]
    private Text loadingIndicatorStatus = default;
    [SerializeField]
    private GameObject content = default;

    private IEnumerator LoadRoundRobinMatchesRoutine()
    {
        if (this.content != null) this.content.SetActive(false);
        if (this.loadingIndicator != null) this.loadingIndicator.SetActive(true);

        Tournament tournament = BackboneManager.Client.Tournaments.GetTournamentById(tournamentId);
        if (tournament != null)
        {
            TournamentPhase phase = tournament.GetTournamentPhaseById(phaseId);
            if (phase != null)
            {
                this.roundRobinMatches.Clear();
                int page = 1;
                AsyncOperation<MatchesPaginatedResult> loadMatchesOperation = null;
                while (loadMatchesOperation == null ||
                       loadMatchesOperation.ReturnValue.Matches.Count == loadMatchesOperation.ReturnValue.MaxResultsPerPage)
                {
                    loadMatchesOperation = BackboneManager.Client.LoadTournamentMatches(this.tournamentId, this.phaseId, this.roundId, this.roundId, 100, page, false, this.groupId);
                    yield return loadMatchesOperation;
                    if (!loadMatchesOperation.ReturnValue.HasError)
                    {
                        if (this.loadingIndicatorStatus != null) this.loadingIndicatorStatus.text = string.Format("Loading matches {0}/{1}", this.roundRobinMatches.Count, loadMatchesOperation.ReturnValue.TotalResultCount);
                        this.roundRobinMatches.AddRange(
                            loadMatchesOperation.ReturnValue.Matches.Select(match => new GUITournamentRoundRobinMatchListItem.TournamentMatchItem() {
                                tournamentId = this.tournamentId,
                                tournamentMatchId = match.Id
                            }));
                        page++;
                    }
                    else
                    {
                        if (this.loadingIndicatorStatus != null) this.loadingIndicatorStatus.text = "Error has occured, retrying...";
                        yield return new WaitForSeconds(5);
                    }
                }
                if (this.tournamentRoundRobinMatchList != null) this.tournamentRoundRobinMatchList.InitializeList(this.roundRobinMatches);
                if (this.content != null)
                {
                    if (this.content != null) this.content.SetActive(true);
                    Canvas.ForceUpdateCanvases();
                    this.tournamentRoundRobinMatchList.RefreshList();
                }
            }
        }

        if (this.content != null) this.content.SetActive(true);
        if (this.loadingIndicator != null) this.loadingIndicator.SetActive(false);
    }

    private void SetRoundButtons()
    {
        Tournament tournament = BackboneManager.Client.Tournaments.GetTournamentById(this.tournamentId);
        if (tournament != null)
        {
            TournamentPhase phase = tournament.GetTournamentPhaseById(this.phaseId);
            if (phase != null)
            {
                if (this.tournamentRoundButtonList != null)
                {
                    this.roundButtons.Clear();
                    for (int i = 0; i < phase.Rounds.Count; i++)
                    {
                        var round = phase.Rounds[i];
                        this.roundButtons.Add(new GUITournamentRoundRobinRoundButtonListItem.TournamentRoundRobinRoundButtonItem()
                        {
                            roundId = round.Id,
                            isLastRound = phase.Rounds.Count == round.Id,
                            isSelected = this.roundId == round.Id
                        });
                    }
                    this.tournamentRoundButtonList.InitializeList(this.roundButtons);
                }
            }
        }
    }

    private void SetGroup()
    {
        Tournament tournament = BackboneManager.Client.Tournaments.GetTournamentById(this.tournamentId);
        if (tournament != null)
        {
            TournamentPhase phase = tournament.GetTournamentPhaseById(this.phaseId);
            if (phase != null)
            {
                if (phase.UserIsGroupAssigned)
                {
                    this.groupId = phase.UserGroupId;
                }
                else
                {
                    this.groupId = 0;
                }
            }
        }
    }

    public void CloseRoundRobin()
    {
        if (this.roundRobinContainer != null) this.roundRobinContainer.SetActive(false);
        StopAllCoroutines();
    }

    public void OpenRoundRobin(Tournament tournament, int phaseId)
    {
        this.tournamentId = tournament.Id;
        this.phaseId = phaseId;
        this.roundId = 1;
        if (this.roundRobinContainer != null) this.roundRobinContainer.SetActive(true);
        SetRoundButtons();
        SetGroup();
        StopAllCoroutines();
        StartCoroutine(LoadRoundRobinMatchesRoutine());
    }

    public void OpenRoundRobin(Tournament tournament, int phaseId, int groupId)
    {
        this.tournamentId = tournament.Id;
        this.phaseId = phaseId;
        this.roundId = 1;
        if (this.roundRobinContainer != null) this.roundRobinContainer.SetActive(true);
        SetRoundButtons();
        this.groupId = groupId;
        StopAllCoroutines();
        StartCoroutine(LoadRoundRobinMatchesRoutine());
    }

    public void SelectRound(int roundId)
    {
        this.roundId = roundId;
        SetRoundButtons();
        StopAllCoroutines();
        StartCoroutine(LoadRoundRobinMatchesRoutine());
    }

}
