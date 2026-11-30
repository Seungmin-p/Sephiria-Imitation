using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyInventory
{
    //세트 단계별 효과 데이터
    [Serializable]
    public class ArtifactSetStageData
    {
        //활성화를 위한 개수, 효과, 설명
        [SerializeField, Min(1)] private int _requiredCount = 2;
        [SerializeField] private ArtifactModifierValue[] _modifiers = Array.Empty<ArtifactModifierValue>();
        [SerializeField, TextArea(2, 4)] private string _effectDescription;

        public int RequiredCount => _requiredCount;
        public IReadOnlyList<ArtifactModifierValue> Modifiers => _modifiers ?? Array.Empty<ArtifactModifierValue>();
        public string EffectDescription => _effectDescription;

        //세트 효과 활성화 조건 확인
        public bool IsActive(int count) => count >= _requiredCount;
    }

    //아티팩트 세트별 정보
    [Serializable]
    public class ArtifactSetData
    {
        [SerializeField] private ArtifactSetType _setType;
        [SerializeField] private string _name;
        [SerializeField] private Sprite _icon;

        [Header("세트 고유 효과 설명")]
        [SerializeField, TextArea(3, 5)] private string _description;

        [Header("세트 단계별 효과")]
        [SerializeField] private ArtifactSetStageData[] _stages = Array.Empty<ArtifactSetStageData>();

        public ArtifactSetType SetType => _setType;
        public string Name => _name;
        public Sprite Icon => _icon;
        public string Description => _description;
        public IReadOnlyList<ArtifactSetStageData> Stages => _stages ?? Array.Empty<ArtifactSetStageData>();
    }
}