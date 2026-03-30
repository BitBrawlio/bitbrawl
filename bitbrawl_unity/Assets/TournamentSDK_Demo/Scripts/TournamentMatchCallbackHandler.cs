using Gimmebreak.Backbone.GameSessions;
using Gimmebreak.Backbone.Tournaments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public abstract class TournamentMatchCallbackHandler : MonoBehaviour, ITournamentMatchCallbackHandler
{
    public static TournamentMatchHandler instance;
    public abstract bool IsConnectedToGameServerNetwork();
    public abstract bool IsGameSessionInProgress();
    public abstract bool IsUserConnectedToMatch(long userId);
    public abstract bool IsUserReadyForMatch(long userId);
    public abstract void OnJoinTournamentMatch(Tournament tournament, TournamentMatch match, ITournamentMatchController controller);
    public abstract void OnLeaveTournamentMatch();
    public abstract void StartGameSession(IEnumerable<TournamentMatch.User> checkedInUsers);
    public virtual void ReplayGameSession(GameSession session)
    {
    }
}
