using UnityEngine;
using MyInventory;

public abstract class ArtifactSpecialEffect : MonoBehaviour
{
    //특수 효과에서 조회할 플레이어 스탯
    protected IReadOnlyPlayerStats Stats { get; private set; }

    //현재 특수 효과에 적용되는 아티팩트 레벨
    protected int Level { get; private set; }

    //특수 효과의 아티팩트 데이터
    protected ArtifactItemData ArtifactData { get; private set; }
    
    //특수 효과 초기화
    public void Initialize(IReadOnlyPlayerStats stats, int level, ArtifactItemData artifactData)
    {
        Stats = stats;
        Level = level;
        ArtifactData = artifactData;
    }

    //아티팩트 레벨 갱신
    public void UpdateLevel(int level)
    {
        Level = level;
    }
    
    //현재 레벨에 해당하는 아티팩트 효과 수치 조회
    protected float GetModifierValue(ArtifactModifierType type)
    {
        var modifiers = ArtifactData.GetModifiers(Level);

        for (int i = 0; i < modifiers.Count; i++)
        {
            if (modifiers[i].Type == type)
                return modifiers[i].Value;
        }

        return 0f;
    }
}