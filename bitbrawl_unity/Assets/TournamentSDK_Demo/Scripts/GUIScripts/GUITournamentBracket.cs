using Gimmebreak.Backbone.Tournaments;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GUITournamentBracket : MonoBehaviour
{
    private long tournamentId;
    private int phaseId;
    private int groupId;

    [SerializeField]
    private GUITournamentBracketRoundList tournamentRoundList = default;
    [SerializeField]
    private GameObject bracketContainer = default;
    [SerializeField]
    private GameObject loadingIndicator = default;
    [SerializeField]
    private GameObject content = default;


    public void CloseBracket()
    {
        if (this.bracketContainer != null) this.bracketContainer.SetActive(false);
        StopAllCoroutines();
    }

    public void OpenBracket(Tournament tournament, int phaseId)
    {
        this.tournamentId = tournament.Id;
        this.phaseId = phaseId;
        if (this.bracketContainer != null) this.bracketContainer.SetActive(true);
        SetGroup();
        StartCoroutine(LoadBracketMatchesRoutine());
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

    private IEnumerator LoadBracketMatchesRoutine()
    {
        if (this.content != null) this.content.SetActive(false);
        if (this.loadingIndicator != null) this.loadingIndicator.SetActive(true);

        Tournament tournament = BackboneManager.Client.Tournaments.GetTournamentById(tournamentId);
        if (tournament != null)
        {
            TournamentPhase phase = tournament.GetTournamentPhaseById(phaseId);
            if (phase != null)
            {
                if (phase.Type == TournamentPhaseType.DynamicBrackets)
                {
                    yield return BackboneManager.Client.LoadTournament(tournament);
                    SetGroup();
                }

                yield return BackboneManager.Client.LoadTournamentMatchesAll(this.tournamentId, this.phaseId, this.groupId);

                if (this.content != null)
                {
                    if (this.content != null) this.content.SetActive(true);
                    List<GUITournamentBracketRoundListItem.TournamentRoundItem> rounds = new List<GUITournamentBracketRoundListItem.TournamentRoundItem>();
                    for (int i = 0; i < phase.Rounds.Count; i++)
                    {
                        rounds.Add(new GUITournamentBracketRoundListItem.TournamentRoundItem() { tournamentId = tournament.Id, phaseId = phaseId, roundId = phase.Rounds[i].Id, groupId = this.groupId });
                    }
                    this.tournamentRoundList.InitializeList(rounds);
                    Canvas.ForceUpdateCanvases();
                    this.tournamentRoundList.RefreshList();
                }

            }
        }

        if (this.content != null) this.content.SetActive(true);
        if (this.loadingIndicator != null) this.loadingIndicator.SetActive(false);
    }

}
