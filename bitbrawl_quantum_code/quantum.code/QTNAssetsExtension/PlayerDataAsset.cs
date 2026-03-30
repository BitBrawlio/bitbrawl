using Quantum.Inspector;

namespace Quantum
{
    public partial class PlayerData
    {
        public GeneralData General;
        public MoveData Move;
        public DashData Dash;
        public JumpData Jump;
        public HealthData Health;
        public AttackData Attack;
        public WallSlidingData WallSliding;
        [Tooltip("Unused for now?")]
        public TakeDamageData TakeDamage;        
        [Tooltip("Unused for now?")]
        public InvulnerabilityData Invulnerability;
        public RespawnData Respawn;
    }
}