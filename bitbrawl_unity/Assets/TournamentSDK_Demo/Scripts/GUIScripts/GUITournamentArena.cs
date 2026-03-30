using Gimmebreak.Backbone.Core;
using Gimmebreak.Backbone.Tournaments;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GUITournamentArena : MonoBehaviour
{
    private List<GUITournamentArenaRoundButtonListItem.TournamentArenaRoundButtonItem> roundButtons = new List<GUITournamentArenaRoundButtonListItem.TournamentArenaRoundButtonItem>();
    private List<GUITournamentArenaMatchListItem.TournamentMatchItem> arenaMatches = new List<GUITournamentArenaMatchListItem.TournamentMatchItem>();

    private long tournamentId;
    private int phaseId;
    private int roundId;

    [SerializeField]
    private GUITournamentArenaRoundButtonList tournamentRoundButtonList = default;
    [SerializeField]
    private GUITournamentArenaMatchList tournamentArenaMatchList = default;
    [SerializeField]
    private GameObject arenaContainer = default;
    [SerializeField]
    private GameObject loadingIndicator = default;
    [SerializeField]
    private Text loadingIndicatorStatus = default;
    [SerializeField]
    private GameObject content = default;

    private IEnumerator LoadArenaMatchesRoutine()
    {
        if (this.content != null) this.content.SetActive(false);
        if (this.loadingIndicator != null) this.loadingIndicator.SetActive(true);

        Tournament tournament = BackboneManager.Client.Tournaments.GetTournamentById(tournamentId);
        if (tournament != null)
        {
            TournamentPhase phase = tournament.GetTournamentPhaseById(phaseId);
            if (phase != null)
            {
                this.arenaMatches.Clear();
                int page = 1;
                AsyncOperation<MatchesPaginatedResult> loadMatchesOperation = null;
                while (loadMatchesOperation == null ||
                       loadMatchesOperation.ReturnValue.Matches.Count == loadMatchesOperation.ReturnValue.MaxResultsPerPage)
                {
                    loadMatchesOperation = BackboneManager.Client.LoadTournamentMatches(this.tournamentId, this.phaseId, this.roundId, this.roundId, 100, page, false);
                    yield return loadMatchesOperation;
                    if (!loadMatchesOperation.ReturnValue.HasError)
                    {
                        if (this.loadingIndicatorStatus != null) this.loadingIndicatorStatus.text = string.Format("Loading matches {0}/{1}", this.arenaMatches.Count, loadMatchesOperation.ReturnValue.TotalResultCount);
                        this.arenaMatches.AddRange(
                            loadMatchesOperation.ReturnValue.Matches.Select(match => new GUITournamentArenaMatchListItem.TournamentMatchItem() {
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
                if (this.tournamentArenaMatchList != null) this.tournamentArenaMatchList.InitializeList(this.arenaMatches);
                if (this.content != null)
                {
                    if (this.content != null) this.content.SetActive(true);
                    Canvas.ForceUpdateCanvases();
                    this.tournamentArenaMatchList.RefreshList();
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
                        this.roundButtons.Add(new GUITournamentArenaRoundButtonListItem.TournamentArenaRoundButtonItem()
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

    public void CloseArena()
    {
        if (this.arenaContainer != null) this.arenaContainer.SetActive(false);
        StopAllCoroutines();
    }

    public void OpenArena(Tournament tournament, int phaseId)
    {
        this.tournamentId = tournament.Id;
        this.phaseId = phaseId;
        this.roundId = 1;
        if (this.arenaContainer != null) this.arenaContainer.SetActive(true);
        SetRoundButtons();
        StopAllCoroutines();
        StartCoroutine(LoadArenaMatchesRoutine());
    }

    public void SelectRound(int roundId)
    {
        this.roundId = roundId;
        SetRoundButtons();
        StopAllCoroutines();
        StartCoroutine(LoadArenaMatchesRoutine());
    }

}
