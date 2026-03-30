namespace Quantum.QTAnimatorSystem
{
    public enum PlayerAnimParams
    {
        IsGround = 0,
        MoveVelocity = 1,
        WallSliding = 2,
        Stun = 3,
        AttackRecovery = 4,
        FlinchKnockback = 5,
        FlyingKnockback = 6,
        AnimTime = 7,
        SpecialAttackRecovery = 8,
        IsLose = 9,
    }

    public enum PlayerAnimStates
    {
        Dash = 995914302,
        JumpGround = 125937960,
        JumpAir = -180602182,
        JumpWall = 305217982,
        WallSlide = -1437120513,
        TakeDamage = -339413771,
        TakeDamageAir = -604279333,
        FlinchKnockback = 313089965,
        FlyingKnockback = -391575950,
        Stun = 1397128752,
        StunAir = -1908036859,
        JumpLanding = -208182833,
        FrefallLanding = -1857915565,
        LightAttack1 = -100788448,
        LightAttack2 = 1626818202,
        LightAttack3 = 401634828,
        HeavySide = -1111008310,
        HeavyDasher = -1052699931,
        HeavyUppercut = 1272916856,
        AerialDown = 1992227186,
        AerialSide = 1237349116,
        AerialUp = -556941919,
        SpecialAttack = -720101083,
        SpecialAttackAir = 753843035,
        Win = -2004386410,
        Defeat = 252075827
    }
}