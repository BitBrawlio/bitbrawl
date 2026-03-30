using System;
using Photon.Deterministic;

namespace Quantum
{
    [Serializable]
    public class GameModeData
    {
        public string name;
        public bool isAvailable;
        public int teamCount;
        public int teamMemberCount;
    }
}
