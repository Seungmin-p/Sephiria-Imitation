using UnityEngine;

public struct AttackData
{
    public float damage; //피해량
    public float fixedDamage; //고정 피해량
    public float superArmorDamageMultiplier; //슈퍼 아머 피해량 비율
    public float burningTargetWeaponDamageMultiplier; //화상 대상 무기 공격 피해량 비율
    public Vector2 direction; //피격 방향
    public Vector2? hitPosition; //실제 타격 위치
    public bool isCritical; //치명타 여부
    public ElementType element; //공격 속성
    public DamageSource source; //공격 출처
    public DamageOrigin origin; //피해 발생 수단

    public AttackData(
        float damage, 
        Vector2 direction, 
        bool isCritical, 
        ElementType element, 
        DamageSource source, 
        float fixedDamage = 0f, 
        float superArmorDamageMultiplier = 1f, 
        DamageOrigin origin = DamageOrigin.Other,
        float burningTargetWeaponDamageMultiplier = 1f)
    {
        this.damage = damage;
        this.fixedDamage = fixedDamage;
        this.superArmorDamageMultiplier = superArmorDamageMultiplier;
        this.burningTargetWeaponDamageMultiplier = burningTargetWeaponDamageMultiplier;
        this.direction = direction;
        this.hitPosition = null;
        this.isCritical = isCritical;
        this.element = element;
        this.source = source;
        this.origin = origin;
    }
}