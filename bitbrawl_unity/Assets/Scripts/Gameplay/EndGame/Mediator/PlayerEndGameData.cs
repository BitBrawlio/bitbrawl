using Quantum;

namespace Gameplay.EndGame.Mediator
{
    public struct PlayerEndGameData
    {
        public int? PlayerID;
        public PlayerRef PlayerRef;
        public CharacterType SelectedCharacter;
        public int DealtDamage;
        public int ReceivedDamage;
        public bool IsWinner;
        public bool IsBot;
        public int TeamID;
        public int TeamMemberID;
        public int GameMode;
    }
}