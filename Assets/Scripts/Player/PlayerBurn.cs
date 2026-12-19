using UnityEngine;

public static class PlayerBurn
{
    //플레이어의 스탯을 기준으로 대상에게 화상 부여
    public static bool TryApplyBurn(Monster monster, IReadOnlyPlayerStats stats, Vector2? hitPosition = null)
    {
        if (monster.IsDying) return false;

        if (!monster.TryGetComponent(out MonsterStatusEffect statusEffect)) return false;

        //화상 피해량 계산
        float damagePerStack = stats.FlameDamage * stats.BurnDamageCoefficient * stats.BurnDamageMultiplier * stats.FinalDamage;

        //화상 피해 발생 간격 계산
        float tickInterval = 0.5f / Mathf.Max(0.01f, stats.BurnAttackSpeedMultiplier);

        //화상 부여
        statusEffect.ApplyBurn(damagePerStack, stats.CriticalChance, stats.CriticalDamage, stats.MaxBurnStacks, tickInterval, 1 + stats.AdditionalBurnStacks, hitPosition);

        return true;
    }
}