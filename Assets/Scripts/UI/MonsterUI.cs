using UnityEngine;
using UnityEngine.UI;

public class MonsterUI : MonoBehaviour
{
    [Header("체력 및 보호막 UI")]
    [SerializeField] private Image healthFill;
    [SerializeField] private Image shieldFill;
    [SerializeField] private GameObject shieldBar;
    
    [Header("화상 UI")]
    [SerializeField] private GameObject burn;
    [SerializeField] private Text burnStackText;

    private Monster monster;
    private MonsterStatusEffect statusEffect;
    private Canvas canvas;

    private void Awake()
    {
        //컴포넌트 확보
        monster = GetComponentInParent<Monster>();
        statusEffect = monster.GetComponent<MonsterStatusEffect>();
        canvas = GetComponent<Canvas>();
    }

    private void Start()
    {
        //최초 UI 갱신
        UpdateHealthAndShield();
        UpdateBurn();
    }

    private void OnEnable()
    {
        //이벤트 구독
        monster.OnHealthAndShieldChanged += UpdateHealthAndShield;
        statusEffect.OnBurnStacksChanged += UpdateBurn;

        //UI 갱신
        UpdateHealthAndShield();
        UpdateBurn();
    }

    private void OnDisable()
    {
        //이벤트 구독 해제
        monster.OnHealthAndShieldChanged -= UpdateHealthAndShield;
        statusEffect.OnBurnStacksChanged -= UpdateBurn;
    }

    //체력 및 보호막 UI 갱신
    private void UpdateHealthAndShield()
    {
        //사망 시 UI 숨김
        canvas.enabled = !monster.IsDying;

        if (monster.IsDying) return;

        //체력 및 보호막 비율 갱신
        healthFill.fillAmount = monster.HealthRatio;
        shieldFill.fillAmount = monster.ShieldRatio;

        //보호막 존재 여부에 따른 UI 활성화
        shieldBar.SetActive(monster.HasShield);
    }
    
    //화상 UI 갱신
    private void UpdateBurn()
    {
        int burnStacks = statusEffect.BurnStacks;

        //화상 중첩에 따른 UI 활성화
        burn.SetActive(burnStacks > 0);

        if (burnStacks == 0) return;

        //화상 중첩 수 갱신
        burnStackText.text = burnStacks.ToString();
    }
}