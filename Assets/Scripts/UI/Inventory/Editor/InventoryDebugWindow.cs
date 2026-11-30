using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MyInventory
{
    public class InventoryDebugWindow : EditorWindow
    {
        private enum ItemFilter
        {
            All,
            Artifact,
            Tablet,
            Potion
        }

        private readonly List<ItemData> _items = new();

        private ItemSystem _itemSystem;

        private ItemFilter _filter;
        private string _searchText = string.Empty;
        private Vector2 _scrollPosition;

        //Unity 상단 메뉴에 에디터 창 추가
        [MenuItem("Tools/Inventory Debugger")]
        private static void Open()
        {
            GetWindow<InventoryDebugWindow>("Inventory Debugger");
        }

        private void OnEnable()
        {
            RefreshItems();
        }

        //프로젝트 내 모든 아이템 데이터 검색
        private void RefreshItems()
        {
            _items.Clear();

            string[] guids = AssetDatabase.FindAssets("t:ItemData", new[] { "Assets" });

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                ItemData item = AssetDatabase.LoadAssetAtPath<ItemData>(path);

                if (item != null)
                    _items.Add(item);
            }

            //아이템 ID 순서대로 정렬
            _items.Sort((a, b) => a.ID.CompareTo(b.ID));
        }

        private void OnGUI()
        {
            //게임 실행 중인 인벤토리 탐색
            if (EditorApplication.isPlaying && _itemSystem == null)
                _itemSystem = FindFirstObjectByType<ItemSystem>();

            Inventory inventory = EditorApplication.isPlaying && _itemSystem != null
                ? _itemSystem.InventoryModel
                : null;

            //현재 실행 상태 표시
            if (inventory == null)
            {
                EditorGUILayout.HelpBox("게임 실행 후 아이템을 획득할 수 있습니다.", MessageType.Info);
            }
            else
            {
                int itemCount = 0;

                for (int i = 0; i < inventory.Capacity; i++)
                {
                    if (inventory.HasItem(i))
                        itemCount++;
                }

                EditorGUILayout.LabelField($"보유 슬롯: {itemCount} / {inventory.Capacity}");
            }

            EditorGUILayout.Space();

            //아이템 검색 및 필터
            _searchText = EditorGUILayout.TextField("검색", _searchText);

            _filter = (ItemFilter)GUILayout.Toolbar((int)_filter, new[] { "전체", "아티팩트", "석판", "포션" });

            if (GUILayout.Button("아이템 목록 새로고침"))
                RefreshItems();

            EditorGUILayout.Space();

            //아이템 목록 출력
            _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);

            foreach (ItemData item in _items)
            {
                if (!MatchesFilter(item) || !MatchesSearch(item))
                    continue;

                EditorGUILayout.BeginHorizontal();

                GUILayout.Label(item.ID.ToString(), GUILayout.Width(45));
                GUILayout.Label(item.Name);
                GUILayout.Label(item.name);
                GUILayout.Label(item.Rarity.ToString(), GUILayout.Width(75));

                //게임 실행 중에만 아이템 획득 가능
                using (new EditorGUI.DisabledScope(inventory == null))
                {
                    if (GUILayout.Button("획득", GUILayout.Width(55)))
                        inventory.Add(item);
                }

                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space();

            //인벤토리 전체 초기화
            using (new EditorGUI.DisabledScope(inventory == null))
            {
                if (GUILayout.Button("인벤토리 전체 비우기"))
                    inventory.Clear();
            }
        }

        //아이템 종류 필터
        private bool MatchesFilter(ItemData item)
        {
            return _filter switch
            {
                ItemFilter.Artifact => item is ArtifactItemData,
                ItemFilter.Tablet => item is TabletItemData,
                ItemFilter.Potion => item is PotionItemData,
                _ => true
            };
        }

        //아이템 이름 및 ID 검색
        private bool MatchesSearch(ItemData item)
        {
            if (string.IsNullOrWhiteSpace(_searchText))
                return true;

            return item.Name.IndexOf(_searchText, StringComparison.OrdinalIgnoreCase) >= 0
                   || item.ID.ToString().Contains(_searchText)
                   || item.name.IndexOf(_searchText, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}