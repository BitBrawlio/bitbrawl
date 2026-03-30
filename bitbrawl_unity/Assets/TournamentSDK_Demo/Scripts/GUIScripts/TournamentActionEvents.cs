using Gimmebreak.Backbone.Tournaments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.Events;

[Serializable]
public class TournamentActionEvent : UnityEvent<Tournament>
{
}

[Serializable]
public class TournamentPhaseActionEvent : UnityEvent<Tournament, int>
{
}

[Serializable]
public class TournamentPhaseGroupActionEvent : UnityEvent<Tournament, int, int>
{
}

[Serializable]
public class TournamentMatchActionEvent : UnityEvent<Tournament, TournamentMatch>
{
}