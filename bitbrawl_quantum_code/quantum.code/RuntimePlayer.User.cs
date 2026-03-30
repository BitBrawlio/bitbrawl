using Photon.Deterministic;

namespace Quantum
{
    partial class RuntimePlayer
    {
        public int botFlexData;
        public int teamID;
        public bool isSpectator;
        partial void SerializeUserData(BitStream stream)
        {
            // implementation
            stream.Serialize(ref botFlexData);
            stream.Serialize(ref teamID);
            stream.Serialize(ref isSpectator);
        }
    }
}