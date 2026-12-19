using UnityEngine;
using MyInventory;

public class PlayerPotion : MonoBehaviour
{
    [Header("플레이어 컴포넌트")]
    [SerializeField] private Player player;
    [SerializeField] private SpriteRenderer playerRenderer;

    [Header("포션 비주얼")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer bottleRenderer;

    [Header("회복 이펙트")]
    [SerializeField] private GameObject healthRecoverEffectPrefab;
    [SerializeField] private float healthRecoverEffectOffsetY = -0.2f;
    // [SerializeField] private GameObject manaRecoverEffectPrefab;

    private Inventory currentInventory;
    private PotionItemData currentPotionData;

    private void Awake()
    {
        bottleRenderer.enabled = false;
    }
    
    private void LateUpdate()
    {
        if (currentPotionData == null) return;

        if (player.IsDead)
        {
            ClearDrink();
            return;
        }

        //플레이어가 바라보는 방향에 맞춰 포션 반전
        UpdateDirection();
    }

    //포션 사용 시작
    public void TryStartDrink(Inventory inventory)
    {
        //사망 상태 또는 이미 포션을 마시고 있는 경우 제외
        if (player.IsDead || currentPotionData != null || inventory == null)
            return;

        //가방 내 사용 가능한 포션 검색
        int index = inventory.FindPotionIndex();

        if (index < 0) return;

        if (inventory.GetItem(index) is not PotionItem potion)
            return;

        //현재 사용 중인 포션 정보 저장
        currentInventory = inventory;
        currentPotionData = potion.PotionData;

        //포션 이미지 및 방향 설정
        bottleRenderer.sprite = currentPotionData.IconSprite;
        bottleRenderer.enabled = true;
        UpdateDirection();

        //포션 사용 애니메이션 재생
        animator.Play("PotionDrink", 0, 0f);
    }

    //포션 사용 완료(애니메이션 이벤트)
    public void FinishDrink()
    {
        if (currentPotionData == null) return;

        Inventory inventory = currentInventory;
        PotionItemData potionData = currentPotionData;

        //포션 사용 상태 초기화
        ClearDrink();

        if (player.IsDead) return;

        //사용하려는 포션의 현재 슬롯 검색 및 수량 감소
        int index = inventory.FindPotionIndex(potionData);

        if (index < 0 || !inventory.Use(index)) return;

        //포션 효과 적용
        ApplyPotionEffect(potionData);
    }

    //포션 효과 적용
    private void ApplyPotionEffect(PotionItemData potionData)
    {
        switch (potionData.EffectType)
        {
            case PotionEffectType.RestoreHealthPercent:
                player.Stats.RecoverHealth(player.Stats.MaxHealth * potionData.Value);

                if (healthRecoverEffectPrefab != null)
                {
                    Vector3 effectPosition = player.transform.position + Vector3.up * healthRecoverEffectOffsetY;
                    Instantiate(healthRecoverEffectPrefab, effectPosition, Quaternion.identity, player.transform);
                }
                
                break;
        }
    }

    //플레이어 방향에 맞춰 포션 위치 및 회전 방향 반전
    private void UpdateDirection()
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (playerRenderer.flipX ? -1f : 1f);
        transform.localScale = scale;
    }

    //포션 사용 상태 초기화
    private void ClearDrink()
    {
        currentInventory = null;
        currentPotionData = null;
        bottleRenderer.enabled = false;
    }

    private void OnDisable()
    {
        ClearDrink();
    }
}