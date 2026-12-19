//아이템 효과로 계산된 스탯 보정값
public struct PlayerStatModifiers
{
    //기본 능력치
    public float MaxHealth;
    public float MaxMana;
    public float ManaRegen;

    //공격 능력치
    public float PhysicalDamage;
    public float FlameDamage;
    public float IceDamage;
    public float LightningDamage;
    public float FixedDamage;

    //방어 능력치
    public float Defense;
    public float Evasion;
    public float HitInvincibilityDuration;

    //치명타 능력치
    public float CriticalChance;
    public float CriticalDamage;

    //행동 능력치
    public float AttackSpeedMultiplier;
    public float MoveSpeedMultiplier;
    public float MaxDashCount;

    //피해 증폭 비율
    public float FinalDamage;
    public float FinalWeaponDamageMultiplier;
    public float NormalAttackDamageMultiplier;
    public float DashAttackDamageMultiplier;
    public float StrikeAttackDamageMultiplier;
    public float SuperArmorDamageMultiplier;
    
    //기타 능력치
    public float Luck;
    
    //화상 관련 능력치
    public float FlameTouch;
    public float FlameTouchCooldownSpeedMultiplier;
    public float BurnDamageCoefficient;
    public float BurnDamageMultiplier;
    public float BurnAttackSpeedMultiplier;
    public float MaxBurnStacksBonus;
    public float AdditionalBurnStacks;
    public float BurningTargetWeaponDamageMultiplier;
}