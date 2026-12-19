using UnityEngine;
using System;
using System.Collections.Generic;
using MyInventory;

public sealed class PhoenixWingEffect : ArtifactSpecialEffect
{
    [Header("비주얼")]
    [SerializeField] private GameObject visual;
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject shootEffectPrefab;
    
    [Header("이동 값")]
    [SerializeField] private Vector3 baseLocalPosition = new(-0.6f, 0f, 0f);
    [SerializeField] private float followSmoothTime = 0.3f;
    [SerializeField] private float maxFollowDistance = 4f;
    
    [Header("공격 관련")]
    [SerializeField] private LayerMask monsterLayer;
    [SerializeField] private PhoenixWingProjectile projectilePrefab;
    [SerializeField] private float attackRange = 5f;
    [SerializeField] private float additionalAttackRange = 1f;
    [SerializeField] private float attackCooldown = 3.5f;
    [SerializeField] private float projectileSpeed = 20f;
    [SerializeField] private float projectileExtraDistance = 0.5f;
    [SerializeField] private float searchInterval = 0.1f;

    private Transform ownerTransform;
    private Vector3 currentWorldPosition;
    private Vector3 followVelocity;
    
    private float nextAttackTime;
    private float nextSearchTime;

    //동일한 몬스터가 중복으로 선정되는 것을 방지
    private readonly HashSet<Monster> selectedTargets = new();

    private void OnEnable()
    {
        ownerTransform = transform.parent;

        //날개깃의 초기 위치 설정
        currentWorldPosition = ownerTransform.position + baseLocalPosition;
        followVelocity = Vector3.zero;
        transform.position = currentWorldPosition;
        
        nextSearchTime = 0f;

        //쿨타임이 종료된 상태라면 등장
        if (Time.time >= nextAttackTime)
            ShowVisual();
        else
            visual.SetActive(false);
    }
    
    private void LateUpdate()
    {
        if (ownerTransform == null) return;

        //플레이어를 기준으로 날개깃이 이동할 목표 위치
        Vector3 targetPosition = ownerTransform.position + baseLocalPosition;

        //기존 월드 좌표를 기준으로 플레이어 추적
        //followVelocity는 계속해서 업데이트 됨
        currentWorldPosition = Vector3.SmoothDamp(currentWorldPosition, targetPosition, ref followVelocity, followSmoothTime);

        //플레이어와 날개깃 사이의 최대 거리 제한
        Vector3 offset = currentWorldPosition - ownerTransform.position;
        currentWorldPosition = ownerTransform.position + Vector3.ClampMagnitude(offset, maxFollowDistance);

        transform.position = currentWorldPosition;
        
        //쿨타임 동안 공격 대상 탐색 제외
        if (Time.time < nextAttackTime) return;

        //쿨타임이 끝나면 날개깃 재등장
        if (!visual.activeSelf)
        {
            ShowVisual();
            return;
        }

        //등장 애니메이션이 끝나기 전에는 공격하지 않음
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.PhoenixWing_Idle"))
            return;

        //일정 간격으로 공격 대상 탐색
        if (Time.time < nextSearchTime) return;

        nextSearchTime = Time.time + searchInterval;
        SearchAndAttack();
    }
    
    //공격 대상 탐색 및 투사체 발사
    private void SearchAndAttack()
    {
        int maxTargetCount = Mathf.RoundToInt(GetModifierValue(ArtifactModifierType.PhoenixWingTargetCount));

        if (maxTargetCount <= 0) return;

        selectedTargets.Clear();

        //플레이어 주변의 몬스터 탐색
        Vector2 searchPosition = ownerTransform.position;
        Collider2D[] hits = Physics2D.OverlapCircleAll(searchPosition, attackRange, monsterLayer);

        ShootTargets(hits, searchPosition, maxTargetCount);

        //공격한 대상이 없다면 쿨타임을 발생시키지 않음
        if (selectedTargets.Count == 0) return;

        //최대 공격 대상 수에 도달하지 않았다면 추가 범위 탐색
        if (selectedTargets.Count < maxTargetCount && additionalAttackRange > 0f)
        {
            hits = Physics2D.OverlapCircleAll(searchPosition, attackRange + additionalAttackRange, monsterLayer);
            ShootTargets(hits, searchPosition, maxTargetCount);
        }

        nextAttackTime = Time.time + attackCooldown;
        visual.SetActive(false);
    }
    
    //탐색된 몬스터 중 가까운 대상부터 투사체 발사
    private void ShootTargets(Collider2D[] hits, Vector2 searchPosition, int maxTargetCount)
    {
        if (hits.Length == 0) return;

        //플레이어와 가까운 대상부터 정렬
        Array.Sort(hits, (a, b) =>
            ((Vector2)a.bounds.center - searchPosition).sqrMagnitude.CompareTo(
                ((Vector2)b.bounds.center - searchPosition).sqrMagnitude));

        foreach (Collider2D hit in hits)
        {
            Monster monster = hit.GetComponentInParent<Monster>();

            //공격이 불가능하거나 이미 선정된 대상 제외
            if (monster == null || monster.IsDying || !selectedTargets.Add(monster))
                continue;

            //선정된 대상을 향해 투사체 발사
            ShootProjectile(hit.bounds.center);

            //최대 공격 대상 수에 도달했다면 종료
            if (selectedTargets.Count >= maxTargetCount)
                break;
        }
    }
    
    //대상을 향해 투사체 발사
    private void ShootProjectile(Vector2 targetPosition)
    {
        //날개깃의 현재 표시 위치를 발사 위치로 사용
        Vector3 shootPosition = visual.transform.position;
        Vector2 direction = targetPosition - (Vector2)shootPosition;
        float distance = direction.magnitude;

        direction = distance > 0f ? direction.normalized : Vector2.right;

        //투사체가 이동할 최대 거리
        float travelDistance = distance + projectileExtraDistance;

        //투사체 생성 및 초기화
        PhoenixWingProjectile projectile = Instantiate(projectilePrefab, shootPosition, Quaternion.identity);
        projectile.Initialize(direction, projectileSpeed, travelDistance, monsterLayer, Stats);

        //발사 이펙트 생성
        if (shootEffectPrefab != null)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Instantiate(shootEffectPrefab, shootPosition, Quaternion.Euler(0f, 0f, angle));
        }
    }
    
    //날개깃 등장
    private void ShowVisual()
    {
        visual.SetActive(true);
        animator.Play("PhoenixWing_Begin", 0, 0f);
    }
}