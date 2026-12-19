using UnityEngine;

public sealed class PhoenixWingProjectile : MonoBehaviour
{
    [Header("충돌 판정")]
    [SerializeField] private float hitRadius = 0.15f;
    
    [Header("명중 이펙트")]
    [SerializeField] private GameObject hitEffectPrefab;
    [SerializeField] private float hitEffectOffset = 0.15f;

    private Vector2 moveDirection;
    private float moveSpeed;
    private float remainingDistance;
    private LayerMask monsterLayer;

    private IReadOnlyPlayerStats stats;

    //생성된 투사체 초기값 설정
    public void Initialize(Vector2 direction, float speed, float distance, LayerMask targetLayer, IReadOnlyPlayerStats playerStats)
    {
        moveDirection = direction.normalized;
        moveSpeed = speed;
        remainingDistance = distance;
        monsterLayer = targetLayer;
        stats = playerStats;

        //투사체의 이동 방향에 맞춰 회전
        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
    }

    private void FixedUpdate()
    {
        //이번 프레임에 이동할 거리 계산
        float moveDistance = Mathf.Min(moveSpeed * Time.fixedDeltaTime, remainingDistance);
        Vector2 currentPosition = transform.position;

        //이동할 경로에 몬스터가 존재하는지 검사
        RaycastHit2D hit = Physics2D.CircleCast(currentPosition, hitRadius, moveDirection, moveDistance, monsterLayer);

        if (hit.collider != null)
        {
            Monster monster = hit.collider.GetComponentInParent<Monster>();

            //공격 대상에게 화상 부여
            if (monster != null && PlayerBurn.TryApplyBurn(monster, stats, hit.point))
            {
                Debug.Log($"날개깃 명중 이펙트: {hitEffectPrefab}");
                
                //날개깃 명중 이펙트 생성
                if (hitEffectPrefab != null)
                    Instantiate(hitEffectPrefab, hit.point + Vector2.up * hitEffectOffset, Quaternion.identity);

                Destroy(gameObject);
                return;
            }
        }

        //투사체 이동
        transform.position += (Vector3)(moveDirection * moveDistance);

        //남은 이동 거리 갱신
        remainingDistance -= moveDistance;

        //최대 이동 거리 도달 시 제거
        if (remainingDistance <= 0f)
            Destroy(gameObject);
    }
}