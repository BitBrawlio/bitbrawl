using Photon.Deterministic;
using Quantum.Core.Patterns;

namespace Quantum.Commands.Game;

public unsafe class BlockInputPlayerCommand : DeterministicCommand , ICommand
{
    public PlayerRef Player;
    public bool IsBlock;
    
    public override void Serialize(BitStream stream)
    {
        stream.Serialize(ref Player);
        stream.Serialize(ref IsBlock);
    }

    public void Execute(Frame f)
    {
        var filter = f.Filter<PlayerLink>();

        while (filter.NextUnsafe(out var entity, out var link))
        {
            if (link->Player == Player)
                f.Signals.OnPlayerStateSetRequest(entity, StateActionFlag.All, IsBlock);
        }
    }
}