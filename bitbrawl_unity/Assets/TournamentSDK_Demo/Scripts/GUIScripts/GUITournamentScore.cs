using Gimmebreak.Backbone.Core;
using Gimmebreak.Backbone.Tournaments;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using GameUI.Views.Popups;
using TMPro;

public class GUITournamentScore : MonoBehaviour
{
    private List<GUITournamentScoreGroupButtonListItem.TournamentScoreGroupButtonItem> groupButtons = new List<GUITournamentScoreGroupButtonListItem.TournamentScoreGroupButtonItem>();
    private List<GUITournamentScoreListItem.TournamentScoreListItem> groupScores = new List<GUITournamentScoreListItem.TournamentScoreListItem>();

    private long tournamentId;
    private int phaseId;
    private int groupId;

    [SerializeField]
    private GUITournamentScoreGroupButtonList tournamentGroupButtonList = default;
    [SerializeField]
    private GUITournamentScoreList tournamentScoreList = default;
    [SerializeField]
    private GameObject knockoutLineContainer = default;
    [SerializeField]
    private TextMeshProUGUI knockoutLineText = default;
    [SerializeField]
    private GUITournamentScoreList tournamentKnockedOutScoreList = default;
    [SerializeField]
    private GameObject scoreContainer = default;
    /*[SerializeField]
    private GameObject loadingIndicator = default;
    [SerializeField]
    private TextMeshProUGUI loadingIndicatorStatus = default;*/
    [SerializeField]
    private GameObject content = default;
    [SerializeField]
    private GameObject groupButtonListContainer = default;

    [SerializeField]
    private TournamentPhaseActionEvent onOpenArena = default;
    [SerializeField]
    private TournamentPhaseGroupActionEvent onOpenRoundRobin = default;
    [SerializeField]
    private TournamentPhaseActionEvent onOpenBracket = default;

    private IEnumerator LoadScoresRoutine()
    {
        Debug.Log("loadscore called");

       // if (this.content != null) this.content.SetActive(false);
        //if (this.loadingIndicator != null) this.loadingIndicator.SetActive(true);

        Tournament tournament = BackboneManager.Client.Tournaments.GetTournamentById(tournamentId);



        if (tournament != null)
            Debug.Log("tournament not null");
        else
            Debug.Log("tournament is null");


        if (tournament != null)
        {
            TournamentPhase phase = tournament.GetTournamentPhaseById(this.phaseId);
            if (phase != null)
            {
                this.groupScores.Clear();
                int page = 1;
                AsyncOperation<ScoresPaginatedResult> loadScoresOperation = null;
                while (loadScoresOperation == null ||
                       loadScoresOperation.ReturnValue.Scores.Count == loadScoresOperation.ReturnValue.MaxResultsPerPage)
                {
                    loadScoresOperation = BackboneManager.Client.LoadTournamentScores(this.tournamentId, this.phaseId, 100, page, this.groupId);
                    yield return loadScoresOperation;
                    if (!loadScoresOperation.ReturnValue.HasError)
                    {
                        //if (this.loadingIndicatorStatus != null) this.loadingIndicatorStatus.text = string.Format("Loading scores {0}/{1}", this.groupScores.Count, loadScoresOperation.ReturnValue.TotalResultCount);
                        TournamentSingleton.instance.popupsFactory.OpenPopup<ConnectionPopupView, string>(string.Format("Loading scores {0}/{1}", this.groupScores.Count, loadScoresOperation.ReturnValue.TotalResultCount));
                        this.groupScores.AddRange(
                            loadScoresOperation.ReturnValue.Scores.Select(score => new GUITournamentScoreListItem.TournamentScoreListItem()
                            {
                                isFinished = score.IsCheckedIn && score.TotalRounds == phase.Rounds.Count,
                                score = score
                            }));
                        page++;
                    }
                    else
                    {
                        //if (this.loadingIndicatorStatus != null) this.loadingIndicatorStatus.text = "Error has occured, retrying...";
                        TournamentSingleton.instance.popupsFactory.OpenPopup<ConnectionPopupView, string>("Error has occured, retrying...");
                        yield return new WaitForSeconds(5);
                    }
                }
                int knockoutOffset = this.groupScores.Count;
                if (phase.Id < tournament.PhaseCount)
                {
                    TournamentPhase nextPhase = tournament.GetTournamentPhaseById(phase.Id + 1);
                    if (phase.HasGroups)
                    {
                        knockoutOffset = nextPhase.MaxTeams / phase.GroupCount;
                    }
                    else
                    {
                        knockoutOffset = nextPhase.MaxTeams;
                    }
                    if (tournament.PartySize == 1)
                    {
                        if (this.knockoutLineText != null) this.knockoutLineText.text = string.Format("Top {0} players move to next phase", knockoutOffset);
                    }
                    else
                    {
                        if (this.knockoutLineText != null) this.knockoutLineText.text = string.Format("Top {0} teams move to next phase", knockoutOffset);
                    }
                    if (this.knockoutLineContainer != null) this.knockoutLineContainer.SetActive(true);
                }
                else
                {
                    if (this.knockoutLineContainer != null) this.knockoutLineContainer.SetActive(false);
                }
                if (this.tournamentScoreList != null) this.tournamentScoreList.InitializeList(this.groupScores.Take(knockoutOffset).ToArray());
                if (this.tournamentKnockedOutScoreList != null) this.tournamentKnockedOutScoreList.InitializeList(this.groupScores.Skip(knockoutOffset).ToArray());
                if (this.content != null)
                {
                    if (this.content != null) this.content.SetActive(true);
                }
            }
        }

        if (this.content != null) this.content.SetActive(true);
        TournamentSingleton.instance.popupsFactory.ClosePopup<ConnectionPopupView>();
        //if (this.loadingIndicator != null) this.loadingIndicator.SetActive(false);
    }

    private void SetGroupButtons()
    {
        Tournament tournament = BackboneManager.Client.Tournaments.GetTournamentById(this.tournamentId);
        if (tournament != null)
        {
            TournamentPhase phase = tournament.GetTournamentPhaseById(this.phaseId);
            if (phase != null)
            {
                if (this.groupButtonListContainer) this.groupButtonListContainer.SetActive(phase.HasGroups);
                if (this.tournamentGroupButtonList != null)
                {
                    this.groupButtons.Clear();
                    if (phase.HasGroups)
                    {
                        for (int i = 0; i < phase.GroupCount; i++)
                        {
                            var buttonGroupId = i + 1;
                            this.groupButtons.Add(new GUITournamentScoreGroupButtonListItem.TournamentScoreGroupButtonItem()
                            {
                                groupId = buttonGroupId,
                                isLastGroup = buttonGroupId == phase.GroupCount,
                                isSelected = this.groupId == buttonGroupId
                            });
                        }
                    }
                    this.tournamentGroupButtonList.InitializeList(this.groupButtons);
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
                    if (phase.HasGroups)
                    {
                        this.groupId = 1;
                    }
                    else
                    {
                        this.groupId = 0;
                    }
                }
            }
        }
    }

    public void CloseScores()
    {
        if (this.scoreContainer != null) this.scoreContainer.SetActive(false);
        StopAllCoroutines();
    }

    public void OpenScores(Tournament tournament, int phaseId)
    {
        this.tournamentId = tournament.Id;
        this.phaseId = phaseId;
        if (this.scoreContainer != null) this.scoreContainer.SetActive(true);
        SetGroup();
        SetGroupButtons();
        StopAllCoroutines();
        StartCoroutine(LoadScoresRoutine());
    }

    public void SelectGroup(int groupId)
    {
        this.groupId = groupId;
        SetGroupButtons();
        StopAllCoroutines();
        StartCoroutine(LoadScoresRoutine());
    }

    public void OpenMatches()
    {
        Debug.Log("open match1");

        Tournament tournament = BackboneManager.Client.Tournaments.GetTournamentById(this.tournamentId);
        if (tournament != null)
        {
            Debug.Log("open match#Tournament not null");
            TournamentPhase phase = tournament.GetTournamentPhaseById(this.phaseId);
            this.onOpenRoundRobin.Invoke(tournament, this.phaseId, this.groupId);
            
            if (phase != null)
            {
                switch (phase.Type)
                {
                    case TournamentPhaseType.Arena:
                        this.onOpenArena.Invoke(tournament, this.phaseId);
                        Debug.Log("TYPE#openarena");
                        break;
                    case TournamentPhaseType.RoundRobin:
                        this.onOpenRoundRobin.Invoke(tournament, this.phaseId, this.groupId);
                        Debug.Log("TYPE#roundrobin");
                        break;
                    case TournamentPhaseType.DoubleEliminationBracket:
                    case TournamentPhaseType.SingleEliminationBracket:
                    case TournamentPhaseType.DynamicBrackets:
                        this.onOpenBracket.Invoke(tournament, this.phaseId);
                        Debug.Log("TYPE#bracket");
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
