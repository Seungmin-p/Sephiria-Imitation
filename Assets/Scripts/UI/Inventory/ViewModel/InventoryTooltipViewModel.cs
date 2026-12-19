using UnityEngine;
using Unity.Properties;
using UnityEngine.UIElements;
using System.Text;

namespace MyInventory
{
    public class InventoryTooltipViewModel
    {
        private Item _itemModel; //주입받은 아이템 모델
        private readonly ArtifactSetData[] _artifactSets; //아티팩트 세트 정보
        private readonly EffectDescriptionFormatter _effectFormatter; //아이템 개별 효과 표기 정보
        private readonly InventoryViewModel _inventoryViewModel; //인벤토리 뷰모델
        private string _effectDescriptionText = string.Empty; //아이템 개별 효과 설명용 텍스트
        private string _artifactSetEffectDescriptionText = string.Empty; //세트 단계별 효과 설명용 텍스트
        
        //아티팩트 세트 표시, 효과 정보 설정
        public InventoryTooltipViewModel(
            InventoryViewModel inventoryViewModel, 
            ArtifactSetData[] artifactSets, 
            EffectDisplayData[] effectDisplays, 
            PotionEffectDisplayData[] potionEffectDisplays)
        {
            _inventoryViewModel = inventoryViewModel;
            _artifactSets = artifactSets;
            _effectFormatter = new EffectDescriptionFormatter(effectDisplays, potionEffectDisplays);
        }

        //팝업 상단 아이템 이름, 아이콘 바인딩
        [CreateProperty] public string NameText => _itemModel?.Data.Name ?? string.Empty;
        [CreateProperty] public StyleBackground IconSprite => _itemModel?.Data.IconSprite != null
            ? new StyleBackground(_itemModel.Data.IconSprite)
            : new StyleBackground(StyleKeyword.None);
        
        //석판 회전 상태에 따른 툴팁 아이콘 회전
        [CreateProperty]
        public StyleRotate IconRotation => new(new Rotate(Angle.Degrees(
            _itemModel is TabletItem tablet ? tablet.Rotation * 90f : 0f
        )));
        
        //아티팩트 세트 이름
        [CreateProperty] public string ArtifactSetNameText => GetArtifactSetData()?.Name ?? string.Empty;
        
        //아티팩트 세트 아이콘
        [CreateProperty]
        public StyleBackground ArtifactSetIconSprite
        {
            get
            {
                Sprite icon = GetArtifactSetData()?.Icon;

                return icon != null
                    ? new StyleBackground(icon)
                    : new StyleBackground(StyleKeyword.None);
            }
        }
        
        //아티팩트 세트 존재 여부
        public bool HasArtifactSet => GetArtifactSetData() != null;

        //아티팩트 세트 고유 효과 설명
        [CreateProperty] public string ArtifactSetDescriptionText => GetArtifactSetData()?.Description ?? string.Empty;

        //아티팩트 세트 단계별 효과 설명
        [CreateProperty] public string ArtifactSetEffectDescriptionText => _artifactSetEffectDescriptionText;
        
        //아이템 효과 설명
        [CreateProperty] public string EffectDescriptionText => _effectDescriptionText;
        
        //아이템 부가 설명
        [CreateProperty] public string SubDescriptionText => _itemModel?.Data.SubDescription ?? string.Empty;
        
        //아티팩트 등급
        [CreateProperty]
        public string ArtifactRarityText
        {
            get
            {
                if (_itemModel is not ArtifactItem artifact) return string.Empty;

                return artifact.Data.Rarity switch
                {
                    ItemRarity.Normal => "일반 아티팩트",
                    ItemRarity.Uncommon => "고급 아티팩트",
                    ItemRarity.Rare => "희귀 아티팩트",
                    ItemRarity.Legendary => "전설 아티팩트",
                    _ => string.Empty
                };
            }
        }
        
        //음수 레벨 아티팩트의 제약 표시 여부
        [CreateProperty]
        public StyleEnum<DisplayStyle> RestrictionVisible => new(
            _itemModel is ArtifactItem { IsActive: false }
                ? DisplayStyle.Flex
                : DisplayStyle.None
        );
        
        //음수 레벨 아티팩트의 효과 설명 투명도
        [CreateProperty]
        public StyleFloat ArtifactEffectOpacity => new(
            _itemModel is ArtifactItem { IsActive: false } ? 0.15f : 1f
        );
        
        //현재 아티팩트에 해당하는 세트 정보
        private ArtifactSetData GetArtifactSetData()
        {
            if (_itemModel is not ArtifactItem artifact || _artifactSets == null)
                return null;

            ArtifactSetType setType = artifact.ArtifactData.SetType;

            if (setType == ArtifactSetType.None) return null;

            foreach (ArtifactSetData setData in _artifactSets)
            {
                if (setData != null && setData.SetType == setType)
                    return setData;
            }

            return null;
        }
        
        //세트 보유 개수에 따른 단계별 효과 설명 생성
        private string BuildArtifactSetEffectDescription()
        {
            //현재 아티팩트의 세트 정보 가져오기
            ArtifactSetData setData = GetArtifactSetData();
            if (setData == null) return string.Empty;

            //현재 세트의 보유 개수
            int count = _inventoryViewModel.GetSetCount(setData.SetType);

            StringBuilder builder = new StringBuilder();

            //세트의 모든 단계 확인
            foreach (ArtifactSetStageData stage in setData.Stages)
            {
                if (stage == null) continue;

                //단계별 효과 설명의 토큰 변환
                string description = _effectFormatter.FormatSetStage(setData, stage);
                if (string.IsNullOrEmpty(description)) continue;

                //두 번째 효과부터 줄바꿈 적용
                if (builder.Length > 0)
                    builder.Append('\n');

                //세트 효과 활성화 여부에 따른 색상 설정
                string color = stage.IsActive(count) ? "FFFFFF" : "777777";

                //필요 개수 및 효과 설명 추가
                builder.Append($"<color=#{color}>({stage.RequiredCount}) {description}</color>");
            }

            return builder.ToString();
        }

        //팝업이 열릴 때 데이터를 세팅하는 메소드
        public void Setup(Item item)
        {
            _itemModel = item;
            
            //아이템 표기 정보 데이터에 아이템을 전달하면서, 깔끔하게 변환된 아이템의 표기 정보를 가져옴
            _effectDescriptionText = _effectFormatter.Format(item);
            
            //석판 개수 전용 변환처리
            //추후 커스텀 텍스트 변환이 더 발생하면 구조적으로 변경할 예정
            _effectDescriptionText = _effectDescriptionText.Replace("[TabletCount]", _inventoryViewModel.TabletCount.ToString());
            
            //아티팩트 세트 효과 설명 생성
            _artifactSetEffectDescriptionText = BuildArtifactSetEffectDescription();
        }

        public void Clear()
        {
            _itemModel = null;
            _effectDescriptionText = string.Empty;
            _artifactSetEffectDescriptionText = string.Empty;
        }
    }
}