using System.Collections;
using System.Collections.Generic;
using Gimmebreak.Backbone.Tournaments;
using UnityEngine;

public class GUITournamentPhases : GUITournamentComponent
{
    private List<GUITournamentPhaseListItem.TournamentPhaseItem> phases = new List<GUITournamentPhaseListItem.TournamentPhaseItem>();

    [SerializeField]
    private GUITournamentPhaseList phaseList = default;

    List<GUITournamentPhaseListItem> phaseListItems = new List<GUITournamentPhaseListItem>();

    public override void BindData(Tournament tournament)
    {
        if (this.phaseList != null)
        {
            this.phases.Clear();
            phaseListItems.Clear();
            for (int i = 0; i < tournament.Phases.Count; i++)
            {
                var phase = tournament.Phases[i];
                this.phases.Add(new GUITournamentPhaseListItem.TournamentPhaseItem()
                {
                    tournamentId = tournament.Id,
                    phaseId = phase.Id,
                    tournamentPhases = this
                });
            }
            this.phaseList.InitializeList(this.phases);
        }
    }

    public override void Initialize(Tournament tournament)
    {
    }

    public void AddPhaseItem(GUITournamentPhaseListItem newItem)
    {
        phaseListItems.Add(newItem);
    }

    public void UpdateActivePhase(int phaseID)
    {
        foreach (var phase in phaseListItems)
        {
            phase.SetPhaseInactive(phaseID);
        }
    }
}
