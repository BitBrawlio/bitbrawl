using System.Linq;

namespace Quantum.Systems.Player.Health
{
    public unsafe class LiveLostSystem : SystemSignalsOnly, ISignalOnPlayerLostLive
    {
        public void OnPlayerLostLive(Frame f, EntityRef entity)
        {
            if (f.Has<SpawnMark>(entity) || f.Has<DeathTag>(entity) || f.TryGetSingleton<EndGameTimer>(out var singleton))
            {
                return;
            }

            f.Add(entity, new DeathTag());
            
            foreach (var pair in f.Unsafe.GetComponentBlockIterator<Lives>())
            {
                // Lives component not of this entity
                if (pair.Entity != entity)
                    continue;

                // Subtract a live since we die
                var remainsLives = pair.Component->Current - 1;
                pair.Component->Current = remainsLives;

                if (remainsLives == 0)
                {
                    var playerDead = 0;
                    foreach (var info in f.Unsafe.GetComponentBlockIterator<TeamInfo>())
                    {
                        var TeamComponentList = f.ResolveList(info.Component->TeamMember);

                        if (TeamComponentList.Contains(entity))
                        {
                            info.Component->DieCount++;
                        }

                        if (info.Component->DieCount == 1)
                        {
                            playerDead += 1;
                        }
                        
                        if (f.RuntimeConfig.GameMode == 2 && playerDead == 3)
                        {
                            f.Signals.OnPlayerDead(entity);
                        }
                        else if (info.Component->DieCount + info.Component->DisconnectedCount >= TeamComponentList.Count && f.RuntimeConfig.GameMode != 2)
                        {
                            f.Signals.OnPlayerDead(entity);
                        }
                    }
                }
                else
                {
                    f.Signals.OnSpawnMarkTriggered(entity);
                }
            }
        }
    }
}