using Photon.Deterministic;
using Quantum.Core.Patterns;

namespace Quantum.Commands.Room
{
    public unsafe class SelectCharacterUpdateCommand : DeterministicCommand, ICommand
    {
        public PlayerRef Player;
        public int IndexPlayer;
        public int IndexTeam;
        public bool IsReady;

        public override void Serialize(BitStream stream)
        {
            stream.Serialize(ref Player);
            stream.Serialize(ref IndexPlayer);
            stream.Serialize(ref IndexTeam);
            stream.Serialize(ref IsReady);
        }

        public void Execute(Frame f)
        {
            var filter = f.Filter<RoomCharacterSelect, PlayerLink>();

            while (filter.NextUnsafe(out var entity, out var characterSelect, out var link))
            {
                if (link->Player != Player)
                    continue;

                if (IndexPlayer >= 0) characterSelect->SelectedIndex = IndexPlayer;
                if (IndexTeam >= 0)
                {
                    GameplayUtilities.RemoveFromTeam(f, entity);
                    characterSelect->TeamIndex = GameplayUtilities.AddToExistOrCreateTeam(f, entity, IndexTeam, characterSelect->TeamIndex);
                }
                   
                characterSelect->IsReady = IsReady;
                f.AddOrRemove<ReadyPlayer>(entity, IsReady);
            }

            if (f.ComponentCount<ReadyPlayer>() == f.RuntimeConfig.MaxPlayerCharacters)
            {
                f.Signals.OnAllPlayersReady();
            }
        }

        

    }
}