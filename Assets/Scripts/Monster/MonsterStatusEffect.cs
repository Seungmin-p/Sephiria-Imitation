using UnityEngine;

public class MonsterStatusEffect : MonoBehaviour
{
    
    [Header("화상 이펙트")]
    [SerializeField] private Transform burnEffects;
    
    private Monster monster;

    //화상 기본 설정
    private const float BurnDuration = 4f;

    //현재 화상 상태
    private int burnStacks;
    private float burnEndTime;
    private float nextBurnTickTime;

    //화상 피해 관련 정보
    private float burnDamagePerStack;
    private float burnCriticalChance;
    private float burnCriticalDamage;
    private float burnTickInterval;
    
    private ParticleSystem burnParticle;
    private int lastBurnEffectFrame = -1;

    public bool IsBurning => burnStacks > 0 && Time.time < burnEndTime && !monster.IsDying;
    public int BurnStacks => burnStacks;

    //화상 중첩 변경 이벤트
    public event System.Action OnBurnStacksChanged;
    
    //화상 부여 이펙트 출력 이벤트(타격 위치)
    public static event System.Action<Vector2> OnBurnApplied;
    
    private void Awake()
    {
        monster = GetComponent<Monster>();
        
        if (burnEffects != null)
            burnParticle = burnEffects.GetComponentInChildren<ParticleSystem>();
    }

    private void Update()
    {
        UpdateBurn();
    }

    //화상 부여
    public void ApplyBurn(float damagePerStack, float criticalChance, float criticalDamage, int maxStacks = 2, float tickInterval = 0.5f, int stackCount = 1, Vector2? hitPosition = null)
    {
        if (monster.IsDying) return;

        //기존 화상 지속시간 이번 프레임 만료 여부 확인
        if (burnStacks > 0 && Time.time >= burnEndTime)
            ClearBurn();

        //화상이 처음 부여되는 경우에만 피해 발생 시간 초기화
        if (burnStacks == 0)
        {
            nextBurnTickTime = Time.time + tickInterval;

            //화상 지속 파티클 재생
            if (burnParticle != null)
                burnParticle.Play();
        }

        //기존 화상 중첩 저장
        int previousBurnStacks = burnStacks;

        //화상 중첩 증가 및 지속시간 갱신
        burnStacks = Mathf.Min(burnStacks + stackCount, maxStacks);
        burnEndTime = Time.time + BurnDuration;

        //화상 피해 정보 갱신
        burnDamagePerStack = damagePerStack;
        burnCriticalChance = criticalChance;
        burnCriticalDamage = criticalDamage;
        burnTickInterval = tickInterval;
        
        //화상 중첩 변경 이벤트 호출
        if (previousBurnStacks != burnStacks)
            OnBurnStacksChanged?.Invoke();
        
        //같은 프레임에 화상이 여러 번 부여되어도 이펙트는 한 번만 출력
        if (lastBurnEffectFrame != Time.frameCount)
        {
            lastBurnEffectFrame = Time.frameCount;
            OnBurnApplied?.Invoke(hitPosition ?? (Vector2)transform.position);
        }
    }

    //화상 진행
    private void UpdateBurn()
    {
        if (burnStacks == 0) return;

        if (monster.IsDying)
        {
            if (burnStacks > 0 || (burnParticle != null && burnParticle.IsAlive()))
                ClearBurn(true);
            
            return;
        }
        
        if (burnStacks == 0) return;

        float currentTime = Time.time;

        //화상 적용 시간이 되었고, 아직 끝나지 않은 경우
        while (currentTime >= nextBurnTickTime && nextBurnTickTime <= burnEndTime)
        {
            //다음 화상 적용 시간 업데이트, 화상 데미지 적용
            nextBurnTickTime += burnTickInterval;
            ApplyBurnDamage();

            if (monster.IsDying)
            {
                ClearBurn();
                return;
            }
        }

        //화상 지속시간 종료
        if (currentTime >= burnEndTime)
            ClearBurn();
    }

    //화상 피해 적용
    private void ApplyBurnDamage()
    {
        //화상 기본 데미지, 화상 스택, 치명타 확률 및 비율을 통해 최종 화상 틱 데미지 확보
        float damage = burnDamagePerStack * burnStacks;
        bool isCritical = Random.value < burnCriticalChance;

        if (isCritical)
            damage += damage * burnCriticalDamage;

        //공격 정보 생성 및 적용
        AttackData attackData = new(damage, Vector2.zero, isCritical, ElementType.Fire, DamageSource.Player, origin: DamageOrigin.StatusEffect);

        DamageResult result = monster.TakeDamage(attackData);

        //화상 피해 결과 전달
        if (result.hitResultType != DamageResult.HitResultType.Ignored)
            AttackHitbox.NotifyDamageResolved(transform.position, Vector2.zero, result);
    }

    //화상 초기화
    private void ClearBurn(bool clearParticles = false)
    {
        if (burnStacks > 0)
        {
            burnStacks = 0;
            OnBurnStacksChanged?.Invoke();
        }

        if (burnParticle == null) return;

        burnParticle.Stop(true, clearParticles
            ? ParticleSystemStopBehavior.StopEmittingAndClear
            : ParticleSystemStopBehavior.StopEmitting);
    }
    
    //그림자 기준으로 화상 이펙트 X축 위치 보정
    public void UpdateBurnEffectsPosition(float x)
    {
        if (burnEffects == null) return;

        Vector3 position = burnEffects.localPosition;
        position.x = x;
        burnEffects.localPosition = position;
    }
    
    private void OnDisable()
    {
        ClearBurn(true);
        lastBurnEffectFrame = -1;
    }
}