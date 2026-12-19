using System;
using UnityEngine;
using Unity.Properties;
using UnityEngine.UIElements;

public class PlayerStats : MonoBehaviour, INotifyBindablePropertyChanged, IReadOnlyPlayerStats
{
    [Header("기본 능력치")]
    [SerializeField] private float maxHealth = 100; //HP
    [SerializeField] private float maxMana = 50; //MP
    [SerializeField] private float manaRegen = 3; //마나 재생

    [Header("공격 능력치")]
    [SerializeField] private float physicalDamage = 20; //공격력
    [SerializeField] private float flameDamage = 20; //불 속성 공격력
    [SerializeField] private float iceDamage = 20; //얼음 속성 공격력
    [SerializeField] private float lightningDamage = 20; //전기 속성 공격력
    [SerializeField] private float fixedDamage; //고정 피해

    [Header("방어 능력치")]
    [SerializeField] private int defense; //방어력
    [SerializeField] private int evasion; //회피
    [SerializeField] private float hitInvincibilityDuration = 0.2f; //피격 후 무적 시간

    [Header("치명타 능력치")]
    [SerializeField] private float criticalChance; //치명타 확률
    [SerializeField] private float criticalDamage = 0.5f; //치명타 피해

    [Header("행동 능력치")]
    [SerializeField] private float baseAttackSpeed = 1f; //기본 공격 속도
    [SerializeField] private float attackSpeedMultiplier = 1f; //공격 속도 비율
    [SerializeField] private float baseMoveSpeed = 5f; //기본 이동 속도
    [SerializeField] private float moveSpeedMultiplier = 1f; //이동 속도 비율
    [SerializeField] private int maxDashCount = 2; //최대 대시 회수

    [Header("피해 증폭 비율")]
    [SerializeField] private float finalDamage = 1f; //모든 피해 증폭 비율
    [SerializeField] private float finalWeaponDamageMultiplier = 1f; //무기 피해량 비율
    [SerializeField] private float normalAttackDamageMultiplier = 1f; //일반 공격 피해량 비율
    [SerializeField] private float dashAttackDamageMultiplier = 1f; //대시 공격 피해량 비율
    [SerializeField] private float strikeAttackDamageMultiplier = 1f; //특수 공격 피해량 비율
    [SerializeField] private float superArmorDamageMultiplier = 1f; //슈퍼 아머 피해량 비율
    
    [Header("화상 관련 능력치")]
    //화염 손길 쿨타임, 속성 대비 화상 피해 계수, 화상 공격 속도, 최대 화상 스택 
    [SerializeField] private float flameTouchCooldownSpeedMultiplier = 1f;
    [SerializeField] private float burnDamageCoefficient = 0.18f;
    [SerializeField] private float burnAttackSpeedMultiplier = 1f;
    [SerializeField] private int maxBurnStacks = 2;
    
    [Header("기타 능력치")]
    [SerializeField] private int luck; //행운

    //아이템 보정값
    private PlayerStatModifiers artifactModifiers;

    //이벤트
    public event Action OnHealthChanged;
    public event Action OnManaChanged;
    public event Action OnMaxDashCountChanged;
    
    //인터페이스 구현
    public event EventHandler<BindablePropertyChangedEventArgs> propertyChanged;
    
    private float currentHealth; //현재 HP
    private float currentMana; //현재 MP

    //최대 및 현재 체력 마나
    public float MaxHealth => maxHealth + artifactModifiers.MaxHealth;
    public float CurrentHealth => currentHealth;
    public float MaxMana => maxMana + artifactModifiers.MaxMana;
    public float CurrentMana => currentMana;
    [CreateProperty] public float ManaRegen => manaRegen + artifactModifiers.ManaRegen;

    //물리, 속성별 데미지
    [CreateProperty] public float PhysicalDamage => physicalDamage + artifactModifiers.PhysicalDamage;
    [CreateProperty] public float FlameDamage => flameDamage + artifactModifiers.FlameDamage;
    [CreateProperty] public float IceDamage => iceDamage + artifactModifiers.IceDamage;
    [CreateProperty] public float LightningDamage => lightningDamage + artifactModifiers.LightningDamage;
    [CreateProperty] public float FixedDamage => fixedDamage + artifactModifiers.FixedDamage;

    //방어력, 회피
    [CreateProperty] public int Defense => Mathf.RoundToInt(defense + artifactModifiers.Defense);
    [CreateProperty] public int Evasion => Mathf.RoundToInt(evasion + artifactModifiers.Evasion);
    public float HitInvincibilityDuration => hitInvincibilityDuration + artifactModifiers.HitInvincibilityDuration; //피격 무적

    //크리티컬
    public float CriticalChance => criticalChance + artifactModifiers.CriticalChance;
    [CreateProperty] public string UICriticalChance => $"{CriticalChance * 100f:0.##}%";

    public float CriticalDamage => criticalDamage + artifactModifiers.CriticalDamage;
    [CreateProperty] public string UICriticalDamage => $"{Mathf.RoundToInt(CriticalDamage * 100f)}%";

    //공격속도
    public float AttackSpeed => baseAttackSpeed * AttackSpeedMultiplier;
    public float AttackSpeedMultiplier => attackSpeedMultiplier + artifactModifiers.AttackSpeedMultiplier;
    [CreateProperty] public string UIAttackSpeedMultiplier => $"{Mathf.RoundToInt(AttackSpeedMultiplier * 100f)}%";

    //이동속도
    public float MoveSpeed => baseMoveSpeed * MoveSpeedMultiplier;
    public float MoveSpeedMultiplier => moveSpeedMultiplier + artifactModifiers.MoveSpeedMultiplier;
    [CreateProperty] public string UIMoveSpeedMultiplier => $"{Mathf.RoundToInt(MoveSpeedMultiplier * 100f)}%";
    
    //최대 대시 회수
    public int MaxDashCount => Mathf.Max(0, Mathf.RoundToInt(maxDashCount + artifactModifiers.MaxDashCount));

    //최종 및 무기, 공격 방식별 데미지
    public float FinalDamage => finalDamage + artifactModifiers.FinalDamage;
    [CreateProperty] public string UIFinalDamage => $"{Mathf.RoundToInt(FinalDamage * 100f)}%";

    public float FinalWeaponDamageMultiplier => finalWeaponDamageMultiplier + artifactModifiers.FinalWeaponDamageMultiplier;
    [CreateProperty] public string UIFinalWeaponDamageMultiplier => $"{Mathf.RoundToInt(FinalWeaponDamageMultiplier * 100f)}%";

    public float NormalAttackDamageMultiplier => normalAttackDamageMultiplier + artifactModifiers.NormalAttackDamageMultiplier;
    [CreateProperty] public string UINormalAttackDamageMultiplier => $"{Mathf.RoundToInt(NormalAttackDamageMultiplier * 100f)}%";

    public float DashAttackDamageMultiplier => dashAttackDamageMultiplier + artifactModifiers.DashAttackDamageMultiplier;
    [CreateProperty] public string UIDashAttackDamageMultiplier => $"{Mathf.RoundToInt(DashAttackDamageMultiplier * 100f)}%";

    public float StrikeAttackDamageMultiplier => strikeAttackDamageMultiplier + artifactModifiers.StrikeAttackDamageMultiplier;
    [CreateProperty] public string UIStrikeAttackDamageMultiplier => $"{Mathf.RoundToInt(StrikeAttackDamageMultiplier * 100f)}%";
    
    //슈퍼 아머 피해량
    public float SuperArmorDamageMultiplier => superArmorDamageMultiplier + artifactModifiers.SuperArmorDamageMultiplier;
    
    //화상 관련 능력치
    public bool HasFlameTouch => artifactModifiers.FlameTouch > 0f;
    public float FlameTouchCooldownSpeedMultiplier => flameTouchCooldownSpeedMultiplier + artifactModifiers.FlameTouchCooldownSpeedMultiplier;
    public float BurnDamageCoefficient => burnDamageCoefficient + artifactModifiers.BurnDamageCoefficient;
    public float BurnDamageMultiplier => 1f + artifactModifiers.BurnDamageMultiplier;
    public float BurnAttackSpeedMultiplier => burnAttackSpeedMultiplier + artifactModifiers.BurnAttackSpeedMultiplier;
    public int MaxBurnStacks => Mathf.Max(1, Mathf.RoundToInt(maxBurnStacks + artifactModifiers.MaxBurnStacksBonus));
    public int AdditionalBurnStacks => Mathf.Max(0, Mathf.RoundToInt(artifactModifiers.AdditionalBurnStacks));
    public float BurningTargetWeaponDamageMultiplier => 1f + artifactModifiers.BurningTargetWeaponDamageMultiplier;
    
    //행운
    [CreateProperty] public int Luck => Mathf.RoundToInt(luck + artifactModifiers.Luck);

    private void Awake()
    {
        currentHealth = MaxHealth;
        currentMana = MaxMana;
    }
    
    //스탯 변경 알림
    private void NotifyStatChanged(string propertyName)
    {
        propertyChanged?.Invoke(this, new BindablePropertyChangedEventArgs(propertyName));
    }

    //전체 아이템 보정값 반영
    public void ApplyArtifactModifiers(PlayerStatModifiers modifiers)
    {
        //이전 보정값 저장
        PlayerStatModifiers previousModifiers = artifactModifiers;
        int previousMaxDashCount = MaxDashCount;

        //보정값 새로 변경
        artifactModifiers = modifiers;

        UpdateResourceRatio(previousModifiers);
        NotifyChangedStats(previousModifiers);
        
        //최대 대시 회수가 변경되었을 경우 알림
        if (previousMaxDashCount != MaxDashCount)
            OnMaxDashCountChanged?.Invoke();
    }
    
    //최대 체력이나 마나가 변경된 경우 그 비율에 맞춰서 현재체력 변경
    private void UpdateResourceRatio(PlayerStatModifiers previousModifiers)
    {
        float previousMaxHealth = maxHealth + previousModifiers.MaxHealth;
        float previousMaxMana = maxMana + previousModifiers.MaxMana;

        bool healthChanged = previousMaxHealth != MaxHealth;
        bool manaChanged = previousMaxMana != MaxMana;

        if (healthChanged)
            currentHealth = PreserveResourceRatio(currentHealth, previousMaxHealth, MaxHealth);

        if (manaChanged)
            currentMana = PreserveResourceRatio(currentMana, previousMaxMana, MaxMana);

        //최대치가 변경되면 현재 수치가 동일해도 HUD 갱신
        if (healthChanged)
            OnHealthChanged?.Invoke();

        if (manaChanged)
            OnManaChanged?.Invoke();
    }

    //변경된 최대 자원에 맞춰서 현재 자원 비율 변경
    private static float PreserveResourceRatio(float current, float previousMax, float newMax)
    {
        return previousMax > 0f ? Mathf.Clamp01(current / previousMax) * newMax : 0f;
    }

    //변경된 스탯의 바인딩 알림
    private void NotifyChangedStats(PlayerStatModifiers previousModifiers)
    {
        //기본 능력치
        NotifyStatChangedIfNeeded(previousModifiers.ManaRegen, artifactModifiers.ManaRegen, nameof(ManaRegen));

        //공격 능력치
        NotifyStatChangedIfNeeded(previousModifiers.PhysicalDamage, artifactModifiers.PhysicalDamage, nameof(PhysicalDamage));
        NotifyStatChangedIfNeeded(previousModifiers.FlameDamage, artifactModifiers.FlameDamage, nameof(FlameDamage));
        NotifyStatChangedIfNeeded(previousModifiers.IceDamage, artifactModifiers.IceDamage, nameof(IceDamage));
        NotifyStatChangedIfNeeded(previousModifiers.LightningDamage, artifactModifiers.LightningDamage, nameof(LightningDamage));
        NotifyStatChangedIfNeeded(previousModifiers.FixedDamage, artifactModifiers.FixedDamage, nameof(FixedDamage));

        //방어 능력치
        NotifyStatChangedIfNeeded(Mathf.RoundToInt(defense + previousModifiers.Defense), Defense, nameof(Defense));
        NotifyStatChangedIfNeeded(Mathf.RoundToInt(evasion + previousModifiers.Evasion), Evasion, nameof(Evasion));

        //치명타 능력치
        NotifyStatChangedIfNeeded(previousModifiers.CriticalChance, artifactModifiers.CriticalChance, nameof(UICriticalChance));
        NotifyStatChangedIfNeeded(previousModifiers.CriticalDamage, artifactModifiers.CriticalDamage, nameof(UICriticalDamage));

        //행동 능력치
        NotifyStatChangedIfNeeded(previousModifiers.AttackSpeedMultiplier, artifactModifiers.AttackSpeedMultiplier, nameof(UIAttackSpeedMultiplier));
        NotifyStatChangedIfNeeded(previousModifiers.MoveSpeedMultiplier, artifactModifiers.MoveSpeedMultiplier, nameof(UIMoveSpeedMultiplier));

        //피해 증폭 비율
        NotifyStatChangedIfNeeded(previousModifiers.FinalDamage, artifactModifiers.FinalDamage, nameof(UIFinalDamage));
        NotifyStatChangedIfNeeded(previousModifiers.FinalWeaponDamageMultiplier, artifactModifiers.FinalWeaponDamageMultiplier, nameof(UIFinalWeaponDamageMultiplier));
        NotifyStatChangedIfNeeded(previousModifiers.NormalAttackDamageMultiplier, artifactModifiers.NormalAttackDamageMultiplier, nameof(UINormalAttackDamageMultiplier));
        NotifyStatChangedIfNeeded(previousModifiers.DashAttackDamageMultiplier, artifactModifiers.DashAttackDamageMultiplier, nameof(UIDashAttackDamageMultiplier));
        NotifyStatChangedIfNeeded(previousModifiers.StrikeAttackDamageMultiplier, artifactModifiers.StrikeAttackDamageMultiplier, nameof(UIStrikeAttackDamageMultiplier));
        
        //기타 능력치
        NotifyStatChangedIfNeeded(Mathf.RoundToInt(luck + previousModifiers.Luck), Luck, nameof(Luck));
    }

    //실제 스탯이 변경된 경우에만 알림
    private void NotifyStatChangedIfNeeded(float previous, float current, string propertyName)
    {
        if (previous != current)
            NotifyStatChanged(propertyName);
    }

    //HP 감소
    public void ReduceHealth(float amount)
    {
        float previousHealth = currentHealth;
        currentHealth = Mathf.Max(currentHealth - amount, 0);
        
        if (previousHealth != currentHealth)
            OnHealthChanged?.Invoke();
    }

    //HP 회복
    public void RecoverHealth(float amount)
    {
        float previousHealth = currentHealth;
        currentHealth = Mathf.Min(currentHealth + amount, MaxHealth);
        
        if (previousHealth != currentHealth)
            OnHealthChanged?.Invoke();
    }

    //MP 소모
    public void UseMana(float amount)
    {
        float previousMana = currentMana;
        currentMana = Mathf.Max(currentMana - amount, 0);
        
        if (previousMana != currentMana)
            OnManaChanged?.Invoke();
    }

    //MP 회복
    private void RecoverMana(float amount)
    {
        float previousMana = currentMana;
        currentMana = Mathf.Min(currentMana + amount, MaxMana);
        
        if (previousMana != currentMana)
            OnManaChanged?.Invoke();
    }
    
    //MP 사용 가능 여부
    public bool CanUseMana(float amount)
    {
        return currentMana >= amount;
    }

    //MP 자동 회복
    public void UpdateManaRegen()
    {
        RecoverMana(ManaRegen * Time.deltaTime);
    }
}