using UnityEngine;

public struct AttackData
{
    public float damage; //피해량
    public float fixedDamage; //고정 피해량
    public float superArmorDamageMultiplier; //슈퍼 아머 피해량 비율
    public Vector2 direction; //피격 방향
    public bool isCritical; //치명타 여부
    public ElementType element; //공격 속성
    public DamageSource source; //공격 출처

    public AttackData(float damage, Vector2 direction, bool isCritical, ElementType element, DamageSource source, float fixedDamage = 0f, float superArmorDamageMultiplier = 1f)
    {
        this.damage = damage;
        this.fixedDamage = fixedDamage;
        this.superArmorDamageMultiplier = superArmorDamageMultiplier;
        this.direction = direction;
        this.isCritical = isCritical;
        this.element = element;
        this.source = source;
    }
}