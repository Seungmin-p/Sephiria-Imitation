//외부 객체에서 플레이어 스탯을 조회하기 위한 인터페이스
public interface IReadOnlyPlayerStats
{
    float FlameDamage { get; }
    float IceDamage { get; }
    float LightningDamage { get; }
    
    float CriticalChance { get; }
    float CriticalDamage { get; }
    float FinalDamage { get; }

    float BurnDamageCoefficient { get; }
    float BurnDamageMultiplier { get; }
    float BurnAttackSpeedMultiplier { get; }
    int MaxBurnStacks { get; }
    int AdditionalBurnStacks { get; }
}