using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace MyInventory
{
    public class ItemSystem : MonoBehaviour
    {
        //인벤토리의 모델과 뷰를 이용해서 뷰모델 생성 및 연결하기 위해 연결받음
        [SerializeField, Range(8, 64)] int _initialCapacity = 24;
        [SerializeField, Range(8, 64)] int _maxCapacity = 24;
        [SerializeField, Min(1)] int _columnCount = 6;
        [SerializeField] InventoryView _inventoryView;
        
        [Header("아이템 목록")]
        [SerializeField] ItemData[] _itemDatabase;
        
        [Header("아티팩트 세트 정보")]
        [FormerlySerializedAs("_artifactSetDisplays")]
        [SerializeField] ArtifactSetData[] _artifactSets;

        [Header("아이템 효과 표시 정보")]
        [SerializeField] EffectDisplayData[] _effectDisplays;

        [Header("포션 효과 표시 정보")]
        [SerializeField] PotionEffectDisplayData[] _potionEffectDisplays;
        
        [Header("포션 사용")]
        [SerializeField] private PlayerPotion _playerPotion;
        
        //인벤토리 모델
        private Inventory _inventoryModel;
        
        public Inventory InventoryModel => _inventoryModel;
        
        //아티팩트 세트 정보
        public IReadOnlyList<ArtifactSetData> ArtifactSets => _artifactSets ?? Array.Empty<ArtifactSetData>();
        
        //세트 종류를 기준으로 세트 데이터 조회
        private readonly Dictionary<ArtifactSetType, ArtifactSetData> _artifactSetLookup = new Dictionary<ArtifactSetType, ArtifactSetData>();
        
        private void Awake()
        {
            if (_inventoryView == null) return;
            
            //아티팩트 세트 데이터 초기화
            InitializeArtifactSets();

            //인벤토리 모델 생성
            _inventoryModel = new Inventory(_initialCapacity, _maxCapacity, _columnCount);
        }

        private void Start()
        {
            if (_inventoryModel == null) return;
            
            //인벤토리 모델 데이터를 기준으로 뷰모델 생성 이후 뷰에서 바인딩 진행
            InventoryViewModel viewModel = new InventoryViewModel(_inventoryModel);
            _inventoryView.Bind(viewModel, _artifactSets, _effectDisplays, _potionEffectDisplays);

            //바인딩 이후 초기화 진행
            _inventoryModel.Initialize();
        }
        
        //아티팩트 세트 데이터 조회용 Dictionary 구성
        private void InitializeArtifactSets()
        {
            _artifactSetLookup.Clear();

            if (_artifactSets == null) return;

            foreach (ArtifactSetData setData in _artifactSets)
            {
                if (setData == null || setData.SetType == ArtifactSetType.None) continue;

                //동일한 세트 데이터가 중복 등록되었는지 확인
                if (_artifactSetLookup.ContainsKey(setData.SetType))
                {
                    Debug.LogWarning($"[ItemSystem] 중복된 세트 데이터: {setData.SetType}");
                    continue;
                }

                _artifactSetLookup.Add(setData.SetType, setData);
            }
        }
        
        //인벤토리 열기 및 닫기
        public void OnInventory(InputAction.CallbackContext context)
        {
            if (!context.performed) return;

            _inventoryView.ToggleWindow();
        }
        
        //R키 입력 시 석판 회전 또는 포션 사용
        public void OnButtonR(InputAction.CallbackContext context)
        {
            if (!context.performed) return;
            if (_inventoryView == null) return;

            //인벤토리가 열려 있다면 석판 회전
            if (_inventoryView.IsOpen)
            {
                _inventoryView.RotateCurrentTablet();
                return;
            }

            //인벤토리가 닫혀 있다면 포션 사용
            _playerPotion?.TryStartDrink(_inventoryModel);
        }
        
        //특정 세트의 데이터 반환
        public ArtifactSetData GetArtifactSetData(ArtifactSetType setType)
        {
            return _artifactSetLookup.TryGetValue(setType, out ArtifactSetData setData) ? setData : null;
        }

        //K키 테스트 아이템 획득
        public void OnTestItem(InputAction.CallbackContext context)
        {
            if (!context.performed) return;

            if (_itemDatabase != null && _itemDatabase.Length > 0)
            {
                int randomIndex = Random.Range(0, _itemDatabase.Length);
                ItemData randomItem = _itemDatabase[randomIndex];

                _inventoryModel.Add(randomItem);

                Debug.Log($"[Test Drop] {randomItem.Name} 획득!");
            }
        }
    }
}