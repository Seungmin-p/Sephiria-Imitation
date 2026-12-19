using System.Collections.Generic;
using UnityEngine;
using MyInventory;

public class ArtifactSpecialEffectController : MonoBehaviour
{
    [SerializeField] private ItemSystem _itemSystem;
    [SerializeField] private PlayerStats _playerStats;
    [SerializeField] private Transform _specialEffectRoot;

    private Inventory _inventory;

    //아티팩트별로 생성된 특수 효과 관리
    private readonly Dictionary<ArtifactItem, ArtifactSpecialEffect> _specialEffects = new();

    //현재 인벤토리에 존재하는 특수 효과 아티팩트
    private readonly HashSet<ArtifactItem> _ownedArtifacts = new();

    //제거할 특수 효과 아티팩트
    private readonly List<ArtifactItem> _removedArtifacts = new();

    private void Start()
    {
        //인벤토리 모델 가져오기
        _inventory = _itemSystem.InventoryModel;

        if (_inventory == null)
        {
            Debug.LogError("[ArtifactSpecialEffectController] 인벤토리가 초기화되지 않았습니다.");
            return;
        }

        //인벤토리 변경 완료 이벤트 구독
        _inventory.OnInventoryChanged += RefreshSpecialEffects;

        //현재 인벤토리 기준으로 특수 효과 갱신
        RefreshSpecialEffects();
    }

    //인벤토리 내 특수 효과 갱신
    private void RefreshSpecialEffects()
    {
        _ownedArtifacts.Clear();

        //인벤토리 내 모든 특수 효과 아티팩트 확인
        for (int i = 0; i < _inventory.Capacity; i++)
        {
            if (_inventory.GetItem(i) is not ArtifactItem artifact) continue;
            if (artifact.ArtifactData.SpecialEffectPrefab == null) continue;

            _ownedArtifacts.Add(artifact);

            //아직 생성되지 않은 특수 효과라면 생성
            if (!_specialEffects.TryGetValue(artifact, out ArtifactSpecialEffect effect))
            {
                effect = CreateSpecialEffect(artifact);

                if (effect == null) continue;

                _specialEffects.Add(artifact, effect);
            }

            //현재 적용 레벨 및 활성화 상태 갱신
            effect.UpdateLevel(artifact.EffectiveLevel);

            if (effect.gameObject.activeSelf != artifact.IsActive)
                effect.gameObject.SetActive(artifact.IsActive);
        }

        //더 이상 보유하지 않는 아티팩트의 특수 효과 제거
        RemoveUnusedSpecialEffects();
    }

    //특수 효과 생성 및 초기화
    private ArtifactSpecialEffect CreateSpecialEffect(ArtifactItem artifact)
    {
        ArtifactSpecialEffect prefab = artifact.ArtifactData.SpecialEffectPrefab;

        //초기화 이전에 특수 효과가 실행되는 것을 방지
        if (prefab.gameObject.activeSelf)
        {
            Debug.LogError($"[ArtifactSpecialEffectController] 특수 효과 Prefab은 비활성화 상태여야 합니다: {prefab.name}");
            return null;
        }

        ArtifactSpecialEffect effect = Instantiate(prefab, _specialEffectRoot);
        effect.transform.localPosition = Vector3.zero;

        //플레이어 스탯 및 현재 아티팩트 레벨 전달
        effect.Initialize(_playerStats, artifact.EffectiveLevel, artifact.ArtifactData);

        return effect;
    }

    //인벤토리에서 제거된 아티팩트의 특수 효과 제거
    private void RemoveUnusedSpecialEffects()
    {
        _removedArtifacts.Clear();

        //더 이상 보유하지 않는 아티팩트 확인
        foreach (var pair in _specialEffects)
        {
            if (!_ownedArtifacts.Contains(pair.Key))
                _removedArtifacts.Add(pair.Key);
        }

        //특수 효과 오브젝트 및 관리 데이터 제거
        foreach (ArtifactItem artifact in _removedArtifacts)
        {
            ArtifactSpecialEffect effect = _specialEffects[artifact];

            effect.gameObject.SetActive(false);
            Destroy(effect.gameObject);

            _specialEffects.Remove(artifact);
        }
    }

    //인벤토리 변경 이벤트 구독 해제
    private void OnDestroy()
    {
        if (_inventory != null)
            _inventory.OnInventoryChanged -= RefreshSpecialEffects;

        foreach (var effect in _specialEffects.Values)
        {
            if (effect == null) continue;

            effect.gameObject.SetActive(false);
            Destroy(effect.gameObject);
        }
    }
}