using UnityEngine;

public class OhiaLehuaEffect : ArtifactSpecialEffect
{
    //기본 재사용 대기시간
    private const float Cooldown = 5f;
    private float nextAvailableTime;

    private void OnEnable()
    {
        Monster.OnHitByPlayer += OnPlayerHit;
    }

    private void OnDisable()
    {
        Monster.OnHitByPlayer -= OnPlayerHit;
    }

    //플레이어 공격 적중 시 화상 부여
    private void OnPlayerHit(Monster monster, AttackData attackData, DamageResult result)
    {
        if (attackData.origin != DamageOrigin.Weapon) return;
        if (Time.time < nextAvailableTime) return;
        if (result.damage <= 0f) return;

        //화상 부여 성공 여부 확인
        if (!PlayerBurn.TryApplyBurn(monster, Stats, attackData.hitPosition)) return;

        //재사용 대기시간 갱신
        nextAvailableTime = Time.time + Cooldown;
    }
}