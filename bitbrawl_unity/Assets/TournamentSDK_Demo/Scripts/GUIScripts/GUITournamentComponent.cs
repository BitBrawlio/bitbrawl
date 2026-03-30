using Gimmebreak.Backbone.Tournaments;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public abstract class GUITournamentComponent : MonoBehaviour
{
    public ReactiveCommand<GUITournamentComponent> SetActiveCommand { get; private set; }
    public ReactiveCommand<GUITournamentComponent> SetInactiveCommand { get; private set; }
    public ReactiveCommand OnOtherActiveCommand { get; private set; }

    public abstract void Initialize(Tournament tournament);
    public abstract void BindData(Tournament tournament);
    public virtual void OnHubInitialized(Gimmebreak.Backbone.Tournaments.ITournamentHubController controller)
    {
        SetCommand();
        OnOtherActiveCommand.Subscribe(_ =>
        {
            OnOtherComponentActive();
        }).AddTo(this);
    }
    public virtual void OnHubStatusChanged(Gimmebreak.Backbone.Tournaments.TournamentHubStatus newStatus)
    {
    }
    public virtual void OnHubMatchStatusChanged(Gimmebreak.Backbone.Tournaments.TournamentHubMatchStatus newStatus)
    {
    }
    public virtual void OnHubMatchUpdate()
    {
    }
    protected virtual void SetComponentActive(bool setActive)
    {
        if (SetActiveCommand == null) SetCommand();
        if (setActive) SetActiveCommand.Execute(this);
        else SetInactiveCommand.Execute(this);
    }
    protected virtual void OnOtherComponentActive()
    {

    }

    void SetCommand()
    {
        SetActiveCommand = new ReactiveCommand<GUITournamentComponent>();
        SetInactiveCommand = new ReactiveCommand<GUITournamentComponent>();
        OnOtherActiveCommand = new ReactiveCommand();
    }

}
