
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.Scripting;
using UnityEngine.UI;

[NoAutoStaticsCleanup]
public class RepairSystem : MonoBehaviour
{
    public static RepairSystem Instance { get; private set; }

    [Header("수리 설정")]
    [SerializeField] private float repairSpeed = 1f;
    [SerializeField] private float regressionSpeed = 0.3125f;

    [Header("QTE 발생 확률")]
    [Range(0f, 1f)]
    [SerializeField] private float qteChancePerSecond = 1f;

    [Header("수리 UI")]
    [SerializeField] private CanvasGroup repairUI;
    [SerializeField] private Image repairFill;
    [SerializeField] private TMP_Text repairText;

    [Header("스킬 체크")]
    [SerializeField] private SkillCheckUI skillCheck;

    private MachinePart targetMachinePart;
    private bool isOpen;

    public bool IsOpen => isOpen;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (skillCheck != null)
            skillCheck.OnSkillCheckResult += HandleSkillResult;

        Close();

        Player player = GameManager.Instance != null
            ? GameManager.Instance.Player
            : null;

        if (player != null)
            SetPeePenalty(player.IsPeePenalty);
    }

    private void Update()
    {
        if (!isOpen)
            return;

        // Space 이외의 키 입력을 확인
        if (HasNonSpaceKeyInput())
        {
            Close();
            return;
        }

        if (targetMachinePart == null || !targetMachinePart.IsBroken)
        {
            Close();
            return;
        }

        // 자동 수리 진행
        targetMachinePart.Repair(repairSpeed * Time.deltaTime / 100f);

        // QTE 발생 판정
        if (skillCheck != null && !skillCheck.IsRunning)
        {
            float chance =
                1f - Mathf.Pow(
                    1f - qteChancePerSecond,
                    Time.deltaTime
                );

            if (Random.value < chance)
                skillCheck.StartSkillCheck();
        }

        UpdateUI();
    }

    // Pee 페널티 상태 전달
    public void SetPeePenalty(bool value)
    {
        if (skillCheck != null)
            skillCheck.SetPeePenalty(value);
    }

    // Space 이외의 키가 눌렸는지 확인
    private bool HasNonSpaceKeyInput()
    {
        if (Keyboard.current == null)
            return false;

        foreach (KeyControl key in Keyboard.current.allKeys)
        {
            if (key.keyCode == Key.Space)
                continue;

            if (key.wasPressedThisFrame)
                return true;
        }

        return false;
    }

    // 수리 UI 열기
    public void Open(MachinePart machinePart)
    {
        if (machinePart == null || !machinePart.IsBroken)
            return;

        targetMachinePart = machinePart;
        isOpen = true;

        SetUIVisible(true);
        UpdateUI();

        Debug.Log($"수리 시작: {machinePart.name}");

        if (SFXManager.Instance != null)
            SFXManager.Instance.PlaySFX(SFXType.Driver, loop: true);
    }

    // 수리 UI 닫기
    public void Close()
    {
        isOpen = false;
        targetMachinePart = null;

        SetUIVisible(false);

        if (SFXManager.Instance != null)
            SFXManager.Instance.StopSFX(SFXType.Driver);
    }

    private void SetUIVisible(bool visible)
    {
        if (repairUI == null)
            return;

        repairUI.alpha = visible ? 1f : 0f;
        repairUI.interactable = visible;
        repairUI.blocksRaycasts = visible;
    }

    private void HandleSkillResult(SkillResult result)
    {
        if (!isOpen || targetMachinePart == null)
            return;

        switch (result)
        {
            case SkillResult.Great:
                float reward = 0.02f;

                Player player = GameManager.Instance != null
                    ? GameManager.Instance.Player
                    : null;

                // 각성 중이라면 QTE 보상 2배
                if (player != null && player.IsAwakened)
                    reward *= 2f;

                targetMachinePart.Repair(reward);
                break;

            case SkillResult.Success:
                break;

            case SkillResult.Fail:
                targetMachinePart.Repair(-0.05f);
                break;
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        float progress = targetMachinePart != null
            ? targetMachinePart.RepairProgress
            : 0f;

        if (repairFill != null)
            repairFill.fillAmount = progress;

        if (repairText != null)
            repairText.text = $"{Mathf.FloorToInt(progress * 100f)}%";
    }

    private void OnDestroy()
    {
        if (skillCheck != null)
            skillCheck.OnSkillCheckResult -= HandleSkillResult;

        if (Instance == this)
            Instance = null;
    }
}
