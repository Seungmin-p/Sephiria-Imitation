using UnityEngine;
using UnityEngine.UIElements;

namespace MyInventory
{
    //아이템 정보 팝업
    public class InventoryTooltipView : BasePopupView
    {
        private readonly InventoryTooltipViewModel _popupViewModel; //뷰모델

        //아이템 종류별 툴팁
        private readonly VisualElement _artifactTooltip;
        private readonly VisualElement _artifactSetTooltip;
        private readonly VisualElement _potionTooltip;
        private readonly VisualElement _tabletTooltip;
        
        //툴팁 아이콘
        private readonly VisualElement _artifactIcon;
        private readonly VisualElement _tabletIcon;
        
        //툴팁 아이템 이름
        private readonly Label _artifactName;
        private readonly Label _tabletName;
        
        //아티팩트 별 표시
        private readonly VisualElement _artifactStarArea;
        private const string StarClass = "artifact-star";
        private const string ActiveStarClass = "artifact-star--active";
        
        //세트 고유 효과 설명
        private readonly Label _setTooltipDescription;
        
        //석판 툴팁에 사용될 영역, 템플릿
        private readonly VisualElement _tabletPreviewGrid;
        private readonly VisualTreeAsset _tabletCellTemplate;
        private readonly VisualTreeAsset _tabletExtendTipTemplate;

        //석판 툴팁에 사용될 크기
        private const float CellSize = 38f;
        private const float CellGap = 4f;
        private const float CellSpacing = CellSize + CellGap;
        
        //석판 확장 효과 미리보기 설정
        private const int ExtendPreviewDistance = 3; //끝까지 적용되는 효과의 미리보기 셀 최대 개수
        private const float ExtendTipWidth = CellSize;
        private const float ExtendTipHeight = 18f;
        
        //석판 효과 안내 영역
        private readonly VisualElement _tabletIncreaseRow;
        private readonly VisualElement _tabletDecreaseRow;
        private readonly VisualElement _tabletRotationDescription;
        private readonly VisualElement _tabletRotationButton;

        public InventoryTooltipView(
            VisualElement tooltipRootElement,
            VisualTreeAsset tabletCellTemplate,
            VisualTreeAsset tabletExtendTipTemplate,
            InventoryViewModel inventoryViewModel,
            ArtifactSetData[] artifactSets,
            EffectDisplayData[] effectDisplays,
            PotionEffectDisplayData[] potionEffectDisplays) : base(tooltipRootElement)
        {
            //아이템 종류별 툴팁
            _artifactTooltip = RootElement.Q<VisualElement>("ArtifactTooltip");
            _artifactSetTooltip = RootElement.Q<VisualElement>("ArtifactSetTooltip");
            _potionTooltip = RootElement.Q<VisualElement>("PotionTooltip");
            _tabletTooltip = RootElement.Q<VisualElement>("TabletTooltip");
            
            //툴팁 아이콘
            _artifactIcon = RootElement.Q<VisualElement>("ArtifactIcon");
            _tabletIcon = RootElement.Q<VisualElement>("TabletIcon");
            
            //툴팁 아이템 이름
            _artifactName = RootElement.Q<Label>("ArtifactName");
            _tabletName = RootElement.Q<Label>("TabletName");
            
            //세트 고유 효과 설명
            _setTooltipDescription = RootElement.Q<Label>("SetTooltipDescription");
            
            //석판 미리보기
            _tabletPreviewGrid = RootElement.Q<VisualElement>("TabletPreviewGrid");
            _tabletCellTemplate = tabletCellTemplate;
            _tabletExtendTipTemplate = tabletExtendTipTemplate;

            //dataSource 지정
            _popupViewModel = new InventoryTooltipViewModel(inventoryViewModel, artifactSets, effectDisplays, potionEffectDisplays);
            RootElement.dataSource = _popupViewModel;
            
            //아티팩트 별 영역
            _artifactStarArea = RootElement.Q<VisualElement>("ArtifactStarArea");
            
            //석판 효과 안내 영역
            _tabletIncreaseRow = RootElement.Q<VisualElement>("TabletIncreaseRow");
            _tabletDecreaseRow = RootElement.Q<VisualElement>("TabletDecreaseRow");
            _tabletRotationDescription = RootElement.Q<VisualElement>("TabletRotationDescription");
            _tabletRotationButton = RootElement.Q<VisualElement>("TabletRotationButton");
            
            //툴팁 크기 변경 시 중앙 위치 보정
            //Y축 Translate -50%의 오동작으로 인한 직접 조정
            RootElement.RegisterCallback<GeometryChangedEvent>(OnTooltipGeometryChanged);

            //유니티 버그로 피킹모드 설정이 풀리는 현상을 대비
            RootElement.pickingMode = PickingMode.Ignore;
            foreach (VisualElement child in RootElement.Children())
            {
                child.pickingMode = PickingMode.Ignore;
            }
        }

        //팝업 내용 구성 후 출력
        public void Show(Item item)
        {
            if (item == null) return;

            //아이템 종류별 툴팁 표시
            _artifactTooltip.style.display = item is ArtifactItem ? DisplayStyle.Flex : DisplayStyle.None;
            _potionTooltip.style.display = item is PotionItem ? DisplayStyle.Flex : DisplayStyle.None;
            _tabletTooltip.style.display = item is TabletItem ? DisplayStyle.Flex : DisplayStyle.None;
            
            //데이터를 뷰모델에 전달
            _popupViewModel.Setup(item);
            
            //아티팩트 세트 툴팁 표시 여부
            _artifactSetTooltip.style.display = _popupViewModel.HasArtifactSet ? DisplayStyle.Flex : DisplayStyle.None;

            //세트 고유 효과 설명 표시 여부
            _setTooltipDescription.style.display = string.IsNullOrEmpty(_popupViewModel.ArtifactSetDescriptionText) ? DisplayStyle.None : DisplayStyle.Flex;
            
            //아이템 종류에 따른 아이콘 크기 및 이름 색상 설정
            float iconScale = item.Data.IconScale;
            Color rarityColor = GetRarityColor(item.Data.Rarity);

            if (item is ArtifactItem)
            {
                _artifactIcon.style.scale = new Scale(new Vector2(iconScale, iconScale) * 1.1f);
                _artifactName.style.color = rarityColor;
            }
            else if (item is TabletItem)
            {
                _tabletIcon.style.scale = new Scale(new Vector2(iconScale, iconScale) * 1.1f);
                _tabletName.style.color = rarityColor;
            }
            
            //아티팩트 별 생성
            if (item is ArtifactItem artifact)
                RenderArtifactStars(artifact);

            //석판 미리보기 생성
            if (item is TabletItem tablet)
            {
                RenderTabletPreview(tablet);
                UpdateTabletDescriptionRows(tablet.TabletData);
            }
            else
            {
                _tabletPreviewGrid?.Clear();
            }

            //출력
            base.Show();
        }

        public override void Hide()
        {
            _popupViewModel?.Clear();
            base.Hide();
        }
        
        //아이템 등급에 따른 이름 색상
        private static Color GetRarityColor(ItemRarity rarity)
        {
            return rarity switch
            {
                ItemRarity.Normal => new Color32(255, 255, 255, 255),
                ItemRarity.Uncommon => new Color32(73, 153, 255, 255),
                ItemRarity.Rare => new Color32(255, 210, 0, 255),
                ItemRarity.Legendary => new Color32(255, 0, 142, 255),
                _ => Color.white
            };
        }

        //석판 좌표에 따른 미리보기 생성
        private void RenderTabletPreview(TabletItem tablet)
        {
            if (_tabletPreviewGrid == null) return;
            
            TabletItemData data = tablet.TabletData;

            //기존 미리보기 제거
            _tabletPreviewGrid.Clear();

            //메인 석판 (0, 0)을 포함한 전체 좌표 범위
            int minX = 0;
            int maxX = 0;
            int minY = 0;
            int maxY = 0;
            
            //확장 효과 방향 확인용
            bool hasHorizontalExtend = false;
            bool hasVerticalExtend = false;

            //석판 효과의 최소 ~ 최대 좌표를 구함
            foreach (TabletLevelModifier modifier in data.Modifiers)
            {
                Vector2Int offset = tablet.GetRotatedOffset(modifier.Offset);

                //끝까지 적용되는 효과라면 미리보기의 마지막 좌표 계산
                if (modifier.ExtendToEdge)
                {
                    Vector2Int step = GetExtendStep(offset);

                    if (step != Vector2Int.zero)
                    {
                        offset += step * GetExtendCellCount(offset);

                        if (step.x != 0) hasHorizontalExtend = true;
                        if (step.y != 0) hasVerticalExtend = true;
                    }
                }
                
                minX = Mathf.Min(minX, offset.x);
                maxX = Mathf.Max(maxX, offset.x);
                minY = Mathf.Min(minY, offset.y);
                maxY = Mathf.Max(maxY, offset.y);
            }

            //전체 미리보기 영역 크기 계산
            int columnCount = maxX - minX + 1;
            int rowCount = maxY - minY + 1;

            _tabletPreviewGrid.style.width = columnCount * CellSize + (columnCount - 1) * CellGap;
            _tabletPreviewGrid.style.height = rowCount * CellSize + (rowCount - 1) * CellGap;
            
            //최대 확장 방향 표시 이미지가 들어갈 여백 확보
            float horizontalMargin = hasHorizontalExtend ? CellSpacing * 0.5f : 0f;
            float verticalMargin = hasVerticalExtend ? CellSpacing * 0.5f : 0f;

            _tabletPreviewGrid.style.marginLeft = horizontalMargin;
            _tabletPreviewGrid.style.marginRight = horizontalMargin;
            _tabletPreviewGrid.style.marginTop = verticalMargin;
            _tabletPreviewGrid.style.marginBottom = verticalMargin;

            //메인 석판 셀 생성
            VisualElement mainCell = CreateTabletCell(Vector2Int.zero, minX, maxY);

            //미리보기 아이콘을 석판 본체의 아이콘으로 변경
            if (data.IconSprite != null)
            {
                VisualElement icon = mainCell.Q<VisualElement>("CellIcon");
                icon.style.backgroundImage = new StyleBackground(data.IconSprite);
                icon.style.rotate = new Rotate(Angle.Degrees(tablet.Rotation * 90f));
                icon.style.scale = new Scale(new Vector2(data.IconScale, data.IconScale) * 1.25f);
            }

            //효과 셀 생성
            foreach (TabletLevelModifier modifier in data.Modifiers)
            {
                Vector2Int offset = tablet.GetRotatedOffset(modifier.Offset);

                CreateTabletEffectCell(offset, modifier.LevelChange, minX, maxY);

                //끝까지 적용되는 효과가 아니라면 종료
                if (!modifier.ExtendToEdge) continue;

                Vector2Int step = GetExtendStep(offset);
                if (step == Vector2Int.zero) continue;

                //확장 효과 셀 추가 생성
                int extendCellCount = GetExtendCellCount(offset);

                for (int i = 0; i < extendCellCount; i++)
                {
                    offset += step;
                    CreateTabletEffectCell(offset, modifier.LevelChange, minX, maxY);
                }

                //마지막 효과 셀 바깥쪽에 확장 방향 표시
                CreateTabletExtendTip(offset, step, minX, maxY);
            }
        }
        
        //석판 효과의 확장 방향 반환
        private Vector2Int GetExtendStep(Vector2Int offset)
        {
            //상하좌우 방향으로만 확장
            if (offset.x == 0 && offset.y != 0)
                return new Vector2Int(0, System.Math.Sign(offset.y));

            if (offset.x != 0 && offset.y == 0)
                return new Vector2Int(System.Math.Sign(offset.x), 0);

            return Vector2Int.zero;
        }
        
        //지정한 좌표에 석판 셀 생성
        private VisualElement CreateTabletCell(Vector2Int offset, int minX, int maxY)
        {
            //셀 템플릿을 복제하여 실제 셀 가져오기
            TemplateContainer container = _tabletCellTemplate.Instantiate();
            VisualElement cell = container.Q<VisualElement>("TabletCell");

            //셀 위치 및 크기 설정
            cell.style.position = Position.Absolute;
            cell.style.left = (offset.x - minX) * CellSpacing;
            cell.style.top = (maxY - offset.y) * CellSpacing;
            cell.style.width = CellSize;
            cell.style.height = CellSize;

            _tabletPreviewGrid.Add(cell);

            return cell;
        }
        
        //석판 효과 셀 생성
        private void CreateTabletEffectCell(Vector2Int offset, int levelChange, int minX, int maxY)
        {
            VisualElement cell = CreateTabletCell(offset, minX, maxY);

            //혹시 모를 현재 칸의 메인 석판 아이콘 숨기기
            cell.Q<VisualElement>("CellIcon").style.display = DisplayStyle.None;

            //효과 수치 설정
            Label label = cell.Q<Label>("LevelLabel");

            //수치에 따른 표기, 색상 설정
            label.text = (levelChange > 0 ? "+" : "") + $"{levelChange}";
            label.style.color = levelChange > 0 ? Color.green : Color.red;

            label.style.display = DisplayStyle.Flex;
        }
        
        //미리보기에 추가로 생성할 효과 셀 개수
        private int GetExtendCellCount(Vector2Int offset)
        {
            int distance = Mathf.Abs(offset.x) + Mathf.Abs(offset.y);

            return Mathf.Max(0, ExtendPreviewDistance - distance);
        }

        //석판 효과에 따른 안내 영역 표시
        private void UpdateTabletDescriptionRows(TabletItemData data)
        {
            bool hasIncrease = false;
            bool hasDecrease = false;

            foreach (TabletLevelModifier modifier in data.Modifiers)
            {
                if (modifier.LevelChange > 0) hasIncrease = true;
                if (modifier.LevelChange < 0) hasDecrease = true;
            }

            _tabletIncreaseRow.style.display = hasIncrease ? DisplayStyle.Flex : DisplayStyle.None;
            _tabletDecreaseRow.style.display = hasDecrease ? DisplayStyle.Flex : DisplayStyle.None;
            _tabletRotationDescription.style.display = data.CannotRotate ? DisplayStyle.Flex : DisplayStyle.None;
            _tabletRotationButton.style.display = data.CannotRotate ? DisplayStyle.None : DisplayStyle.Flex;
        }
        
        //석판 확장 효과의 끝부분 표시 생성
        private void CreateTabletExtendTip(Vector2Int offset, Vector2Int step, int minX, int maxY)
        {
            //확장 끝부분 템플릿을 복제하여 실제 UI 가져오기
            TemplateContainer container = _tabletExtendTipTemplate.Instantiate();
            VisualElement tip = container.Q<VisualElement>("TabletExtendTipBase");

            //마지막 효과 셀의 중심 좌표
            float centerX = (offset.x - minX) * CellSpacing + CellSize * 0.5f;
            float centerY = (maxY - offset.y) * CellSpacing + CellSize * 0.5f;

            //셀 중심에서 끝부분 이미지 중심까지의 거리
            float distance = (CellSize + ExtendTipHeight) * 0.5f;

            //확장 방향에 따른 이미지 중심 좌표
            centerX += step.x * distance;
            centerY -= step.y * distance;

            //이미지 위치 및 크기 설정
            tip.style.position = Position.Absolute;
            tip.style.left = centerX - ExtendTipWidth * 0.5f;
            tip.style.top = centerY - ExtendTipHeight * 0.5f;
            tip.style.width = ExtendTipWidth;
            tip.style.height = ExtendTipHeight;

            //확장 방향에 따른 이미지 회전
            float angle = step.x > 0 ? 90f :
                step.x < 0 ? -90f :
                step.y < 0 ? 180f : 0f;

            tip.style.rotate = new Rotate(Angle.Degrees(angle));

            _tabletPreviewGrid.Add(tip);
        }
        
        //툴팁 크기 변경 시 중앙 위치 보정
        private void OnTooltipGeometryChanged(GeometryChangedEvent evt)
        {
            float height = evt.newRect.height;
            if (height <= 0f) return;

            RootElement.style.translate = new Translate(
                Length.Percent(-50f),
                new Length(-height * 0.5f, LengthUnit.Pixel)
            );
        }
        
        //아티팩트 레벨에 따른 별 생성
        private void RenderArtifactStars(ArtifactItem artifact)
        {
            if (_artifactStarArea == null) return;

            //기존 별 제거
            _artifactStarArea.Clear();

            //최대 레벨만큼 별 생성
            for (int i = 0; i < artifact.ArtifactData.MaxLevel; i++)
            {
                VisualElement star = new VisualElement { pickingMode = PickingMode.Ignore };

                //기본적으로 StarClass 부여, 레벨 조건에 맞춰서 ActiveStarClass 추가 부여
                star.AddToClassList(StarClass);
                star.EnableInClassList(ActiveStarClass, i < artifact.Level);

                _artifactStarArea.Add(star);
            }
        }
    }
}