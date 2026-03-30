using System.Collections.Generic;
using Photon.Deterministic;
using Quantum.Commands.Game;
using Quantum.Commands.Room;
using Quantum.Commands.State;

namespace Quantum
{
    public static partial class DeterministicCommandSetup
    {
        static partial void AddCommandFactoriesUser(ICollection<IDeterministicCommandFactory> factories,
            RuntimeConfig gameConfig, SimulationConfig simulationConfig)
        {
            factories.Add(new SelectCharacterUpdateCommand());
            factories.Add(new GameStateCommand());
            factories.Add(new RematchRequestCommand());
            factories.Add(new RematchCancelRequestCommand());
            factories.Add(new PlayerInputBlockCommand());
            factories.Add(new ManageBotCommand());
        }
    }
}