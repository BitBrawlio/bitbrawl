using System;
using System.Collections.Generic;
using System.Linq;
using Core.Network.Interface;
using ModestTree;
using Quantum;
using Quantum.Commands.Game;
using UniRx;
using UnityEngine;
using Zenject;

namespace Gameplay.EndGame.Mediator
{
    public class EndGameQuantumMediator : IInitializable, IDisposable, IEndGameQuantumMediator
    {
        public IReadOnlyReactiveCollection<PlayerEndGameData> PlayersData => _playersData;
        public ReactiveCommand<RematchRequestData> RematchRequestCommand { get; } = new();
        public ReactiveCommand<GameEndReasonType> GameEndCommand { get; } = new();
        public AsyncReactiveCommand RematchReadyCommand { get; } = new();

        private GameEndReasonType _endReasonType;

        private readonly IMatchmaker _matchmaker;
        private readonly ReactiveCollection<PlayerEndGameData> _playersData = new();

        public EndGameQuantumMediator(IMatchmaker matchmaker)
        {
            _matchmaker = matchmaker;
        }

        public void Dispose()
        {
            QuantumEvent.UnsubscribeListener(this);
        }

        public void Initialize()
        {
            QuantumEvent.Subscribe<EventMatchResult>(this, OnMatchResult);
            QuantumEvent.Subscribe<EventGameEnd>(this, OnGameEnd);
            QuantumEvent.Subscribe<EventPlayerRequestedRematch>(this, RematchRequestCallback);
            QuantumEvent.Subscribe<EventRematchReady>(this, RematchReady);
        }

        public void Rematch(PlayerRef player)
        {
            var command = new RematchRequestCommand {Player = player};

            QuantumRunner.Default.Game.SendCommand(command);
        }

        public void RematchCanceled(PlayerRef player)
        {
            var command = new RematchCancelRequestCommand {Player = player};

            QuantumRunner.Default.Game.SendCommand(command);
        }

        private void RematchRequestCallback(EventPlayerRequestedRematch callback)
        {
            RematchRequestCommand.Execute(new RematchRequestData
            {
                Request = callback.Type,
                Requester = callback.Player
            });
        }

        private void RematchReady(EventRematchReady callback)
        {
            RematchReadyCommand.Execute();
        }

        private void OnGameEnd(EventGameEnd callback)
        {
            _endReasonType = callback.Reason;
        }

        private void OnMatchResult(EventMatchResult callback)
        {
            UnityEngine.Debug.Log("OnMatchResult");
            var frame = callback.Game.Frames.Verified;
            var matchResultData = callback;

            GameEndCommand.Execute(_endReasonType);

            _playersData.Clear();

            var maxDamagePlayer = 0;
            var maxLivesPlayer = 0;
            var indexOfWinner = 0;

            var listResult = new List<PlayerEndGameData>();

            for (var i = 0; i < matchResultData.Result.MatchResult.Length; i++)
            {
                var data = matchResultData.Result.MatchResult[i];

                bool foundExistingData = false;
                foreach(var result in listResult)
                {
                    if (result.PlayerRef == data.PlayerRef)
                    {
                        foundExistingData = true;
                        break;
                    }
                }
                if (foundExistingData) continue;

                listResult.Add(new PlayerEndGameData
                {
                    DealtDamage = data.DealthDamage,
                    ReceivedDamage = data.ReceiveDamage,
                    SelectedCharacter = data.Type,
                    PlayerID = frame.PlayerToActorId(data.PlayerRef),
                    PlayerRef = data.PlayerRef,
                    IsBot = data.IsBot,
                    IsWinner = data.IsWinner,
                    TeamID = data.TeamID,
                    TeamMemberID = data.TeamMemberID,
                    GameMode = frame.RuntimeConfig.GameMode
                });

                if (data.Lives <= maxLivesPlayer &&
                    (data.Lives != maxLivesPlayer || data.DealthDamage <= maxDamagePlayer))
                {
                    continue;
                }

                maxLivesPlayer = data.Lives;
                maxDamagePlayer = data.DealthDamage;
                indexOfWinner = i;
            }

            if (_endReasonType == GameEndReasonType.Disconnect)
            {
                indexOfWinner = listResult.FindIndex(player => _matchmaker.GetHashedPlayer(player.PlayerRef).IsLocal);
            }

            /*var winner = listResult[indexOfWinner];
            winner.IsWinner = true;
            listResult[indexOfWinner] = winner;*/

            var sortedList = listResult.OrderByDescending(playerResult => playerResult.IsWinner).ToList();

            _playersData.AllocFreeAddRange(sortedList);

            //Hide The Map
            var mapSelector = UnityEngine.Object.FindObjectOfType<Core.Manager.MapSelector>();
            if(mapSelector != null)
            {

                for (int i = 0; i < mapSelector.transform.childCount; i++)
                {
                    mapSelector.transform.GetChild(i).gameObject.SetActive(false);
                }
            }

            //UnityEngine.Debug.Log("OnMatchResult " + TournamentMatchHandler.instance.IsGameSessionInProgress().ToString() + " " + (!_matchmaker.IsBotMatch.Value).ToString());
            if (frame.RuntimeConfig.IsTournamentMatch && !frame.RuntimeConfig.IsBotMatch)
            {
                List<PlayerMatchScoreResult> ScoreResult = new List<PlayerMatchScoreResult>();

                foreach (var result in listResult)
                {
                    ScoreResult.Add(new PlayerMatchScoreResult() { UserID = (long)_matchmaker.GetHashedPlayer(result.PlayerRef).CustomProperties["BBUID"], IsWin = result.IsWinner });
                }

                //UnityEngine.Debug.Log("Score Result" + ScoreResult);
                TournamentMatchHandler.instance.EndGameSession(ScoreResult);
            }
        }
    }
}