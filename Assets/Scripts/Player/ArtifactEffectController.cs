using UnityEngine;
using MyInventory;
using UnityEngine.Serialization;

public class ArtifactEffectController : MonoBehaviour
    {
        [FormerlySerializedAs("_inventoryBootstrapper")]
        [SerializeField] ItemSystem _itemSystem;
        [SerializeField] PlayerStats _playerStats;

        private Inventory _inventory;
        
        private void Start()
        {
            //인벤토리 모델 가져오기
            _inventory = _itemSystem.InventoryModel;

            if (_inventory == null)
            {
                Debug.LogError("[ArtifactEffectController] 인벤토리가 초기화되지 않았습니다.");
                return;
            }

            //인벤토리 변경 완료 이벤트 구독
            _inventory.OnInventoryChanged += RecalculateArtifactEffects;
        }

        //인벤토리 내 모든 아티팩트 효과 재계산
        private void RecalculateArtifactEffects()
        {
            //전체 보정값 초기화
            PlayerStatModifiers modifiers = default;

            //인벤토리 내 활성화 된 모든 아티팩트 확인
            for (int i = 0; i < _inventory.Capacity; i++)
            {
                if (_inventory.GetItem(i) is not ArtifactItem artifact) continue;
                if (!artifact.IsActive) continue;

                //현재 레벨에 해당하는 모든 효과 합산
                var artifactModifiers = artifact.Modifiers;
                for (int j = 0; j < artifactModifiers.Count; j++)
                {
                    AddModifier(ref modifiers, artifactModifiers[j]);
                }
            }
            
            //세트 효과 합산
            AddSetModifiers(ref modifiers);

            //계산된 전체 보정값을 플레이어 스탯에 적용
            _playerStats.ApplyArtifactModifiers(modifiers);
        }
        
        //보유 아티팩트 개수에 따른 세트 효과 합산
        private void AddSetModifiers(ref PlayerStatModifiers modifiers)
        {
            //현재 보유 중인 세트 확인
            foreach (var set in _inventory.SetCounts)
            {
                //해당 세트의 정보 가져오기
                ArtifactSetData setData = _itemSystem.GetArtifactSetData(set.Key);
                if (setData == null) continue;

                //해당 세트의 보유 아티팩트 개수
                int count = set.Value;

                //세트의 모든 단계 확인
                var stages = setData.Stages;
                for (int j = 0; j < stages.Count; j++)
                {
                    ArtifactSetStageData stage = stages[j];
                    if (stage == null || !stage.IsActive(count)) continue;

                    //활성화된 세트 단계의 효과 합산
                    var stageModifiers = stage.Modifiers;
                    for (int k = 0; k < stageModifiers.Count; k++)
                    {
                        AddModifier(ref modifiers, stageModifiers[k]);
                    }
                }
            }
        }

        //효과 종류에 따라 보정값 합산
        private void AddModifier(ref PlayerStatModifiers modifiers, ArtifactModifierValue modifier)
        {
            switch (modifier.Type)
            {
                //기본 능력치
                case ArtifactModifierType.MaxHealth: modifiers.MaxHealth += modifier.Value; break;
                case ArtifactModifierType.MaxMana: modifiers.MaxMana += modifier.Value; break;
                case ArtifactModifierType.ManaRegen: modifiers.ManaRegen += modifier.Value; break;

                //공격 능력치
                case ArtifactModifierType.PhysicalDamage: modifiers.PhysicalDamage += modifier.Value; break;
                case ArtifactModifierType.FlameDamage: modifiers.FlameDamage += modifier.Value; break;
                case ArtifactModifierType.IceDamage: modifiers.IceDamage += modifier.Value; break;
                case ArtifactModifierType.LightningDamage: modifiers.LightningDamage += modifier.Value; break;
                case ArtifactModifierType.FixedDamage: modifiers.FixedDamage += modifier.Value; break;

                //방어 능력치
                case ArtifactModifierType.Defense: modifiers.Defense += modifier.Value; break;
                case ArtifactModifierType.Evasion: modifiers.Evasion += modifier.Value; break;
                case ArtifactModifierType.HitInvincibilityDuration: modifiers.HitInvincibilityDuration += modifier.Value; break;

                //치명타 능력치
                case ArtifactModifierType.CriticalChance: modifiers.CriticalChance += modifier.Value; break;
                case ArtifactModifierType.CriticalDamage: modifiers.CriticalDamage += modifier.Value; break;
                case ArtifactModifierType.CriticalChancePerTablet: modifiers.CriticalChance += modifier.Value * _inventory.TabletCount; break;
                
                //행동 능력치
                case ArtifactModifierType.AttackSpeedMultiplier: modifiers.AttackSpeedMultiplier += modifier.Value; break;
                case ArtifactModifierType.MoveSpeedMultiplier: modifiers.MoveSpeedMultiplier += modifier.Value; break;
                case ArtifactModifierType.MaxDashCount: modifiers.MaxDashCount += modifier.Value; break;

                //피해 증폭 비율
                case ArtifactModifierType.FinalDamage: modifiers.FinalDamage += modifier.Value; break;
                case ArtifactModifierType.FinalWeaponDamageMultiplier: modifiers.FinalWeaponDamageMultiplier += modifier.Value; break;
                case ArtifactModifierType.NormalAttackDamageMultiplier: modifiers.NormalAttackDamageMultiplier += modifier.Value; break;
                case ArtifactModifierType.DashAttackDamageMultiplier: modifiers.DashAttackDamageMultiplier += modifier.Value; break;
                case ArtifactModifierType.StrikeAttackDamageMultiplier: modifiers.StrikeAttackDamageMultiplier += modifier.Value; break;
                case ArtifactModifierType.SuperArmorDamageMultiplier: modifiers.SuperArmorDamageMultiplier += modifier.Value; break;
                
                //화상 관련 능력치
                case ArtifactModifierType.FlameTouch: modifiers.FlameTouch += modifier.Value; break;
                case ArtifactModifierType.FlameTouchCooldownSpeedMultiplier: modifiers.FlameTouchCooldownSpeedMultiplier += modifier.Value; break;
                case ArtifactModifierType.BurnDamageCoefficient: modifiers.BurnDamageCoefficient += modifier.Value; break;
                case ArtifactModifierType.BurnDamageMultiplier: modifiers.BurnDamageMultiplier += modifier.Value; break;
                case ArtifactModifierType.BurnAttackSpeedMultiplier: modifiers.BurnAttackSpeedMultiplier += modifier.Value; break;
                case ArtifactModifierType.MaxBurnStacksBonus: modifiers.MaxBurnStacksBonus += modifier.Value; break;
                case ArtifactModifierType.AdditionalBurnStacks: modifiers.AdditionalBurnStacks += modifier.Value; break;
                case ArtifactModifierType.BurningTargetWeaponDamageMultiplier: modifiers.BurningTargetWeaponDamageMultiplier += modifier.Value; break;
                
                //기타 능력치
                case ArtifactModifierType.Luck: modifiers.Luck += modifier.Value; break;
                
                //특수 효과 전용 능력치
                case ArtifactModifierType.PhoenixWingTargetCount: break;

                default: Debug.LogWarning($"[ArtifactEffectController] 미구현 효과: {modifier.Type}"); break;
            }
        }

        //인벤토리 변경 이벤트 구독 해제
        private void OnDestroy()
        {
            if (_inventory != null)
                _inventory.OnInventoryChanged -= RecalculateArtifactEffects;
        }
    }