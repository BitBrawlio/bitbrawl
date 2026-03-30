using Quantum;
using System;
using UnityEngine;
using Zenject;

namespace Core.Quantum
{
    public class QuantumGameCallbackHandler :  IInitializable , IDisposable
    {
        public void Initialize()
        {
            QuantumCallback.Subscribe<CallbackGameStarted>(this, OnGameStart);
        }

        public void Dispose()
        {
            QuantumCallback.UnsubscribeListener(this);
        }
        
        private void OnGameStart(CallbackGameStarted callback)
        {
            var game = callback.Game;
            
            foreach (var lp in game.GetLocalPlayers())
            {
                Debug.Log("CustomCallbacks - sending player: " + lp);
                var rtp = new RuntimePlayer();
                
                if (game.Frames.Verified.RuntimeConfig.IsBotMatch && lp == 0)
                {
                    int characterCount = UnityDB.FindAsset<CharactersContainerAsset>(game.Frames.Verified.RuntimeConfig.Characters.Id).Settings.Characters.Length;
                    switch (game.Frames.Verified.RuntimeConfig.GameMode)
                    {
                        case 0:
                            {
                                rtp.botFlexData = 100 + UnityEngine.Random.Range(0, characterCount);
                                break;
                            }
                        case 1:
                        case 2:
                            {
                                rtp.botFlexData = 3;
                                for (var i = 0; i < 3; i++)
                                {
                                    rtp.botFlexData = rtp.botFlexData * 100;
                                    rtp.botFlexData += UnityEngine.Random.Range(0, characterCount);
                                }
                                break;
                            }
                    }
                }
                else
                {
                    rtp.botFlexData = 0;
                }
                
                rtp.isSpectator = TournamentMatchHandler.instance.IsSpectator();
                game.SendPlayerData(lp, rtp);
            }
        }
    }
}