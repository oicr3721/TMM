
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class RepairSystem : MonoBehaviour
{
    [Header("수리 설정")]
    [SerializeField] private float repairSpeed = 1f;
    [SerializeField] private float regressionSpeed = 0.3125f;

    [Header("QTE 발생 확률")]
    [Range(0f, 1f)]
    [SerializeField] private float qteChancePerSecond = 1.0f;

    [Header("수리 UI")]
    [SerializeField] private Image repairFill;
    [SerializeField] private TMP_Text repairText;

    [Header("스킬 체크")]
    [SerializeField] private SkillCheckUI skillCheck;

    // 현재 수리율
    private float repairProgress = 0f;

    // 수리 상태
    private bool isRepairing = false;
    private bool isCompleted = false;

    // 외부에서 수리 완료 여부 확인
    public bool IsCompleted => isCompleted;

    // 현재 수리율 확인
    public float RepairProgress => repairProgress;


    void Start()
    {
        // QTE 결과 이벤트 연결
        if (skillCheck != null)
        {
            skillCheck.OnSkillCheckResult += HandleSkillResult;
        }

        UpdateUI();
    }


    void Update()
    {
        // 수리 완료 시 더 이상 작동하지 않음
        if (isCompleted)
            return;

        // E 키를 누르고 있는지 확인
        isRepairing =
            Keyboard.current != null &&
            Keyboard.current.eKey.isPressed;


        if (isRepairing)
        {
            // 수리 진행: 초당 1%
            repairProgress += repairSpeed * Time.deltaTime;

            // QTE가 진행 중이 아닐 때만 발생 확률 판정
            if (skillCheck != null && !skillCheck.IsRunning)
            {
                float chance =
                    1f - Mathf.Pow(
                        1f - qteChancePerSecond,
                        Time.deltaTime
                    );

                // 랜덤 확률로 QTE 발생
                if (Random.value < chance)
                {
                    skillCheck.StartSkillCheck();
                }
            }
        }
        else
        {
            // E 키를 놓으면 수리율 퇴보
            repairProgress -=
                regressionSpeed * Time.deltaTime;
        }

        // 수리율 범위 제한 및 완료 확인
        CheckRepairComplete();

        // UI 갱신
        UpdateUI();
    }


    // QTE 결과 처리
    private void HandleSkillResult(SkillResult result)
    {
        if (isCompleted)
            return;

        switch (result)
        {
            case SkillResult.Great:

                // 대성공: +2%
                repairProgress += 2f;
                break;


            case SkillResult.Success:

                // 성공: 변화 없음
                break;


            case SkillResult.Fail:

                // 실패: -10%
                repairProgress -= 5f;
                break;
        }

        CheckRepairComplete();
        UpdateUI();
    }


    // 수리 완료 및 수리율 제한
    private void CheckRepairComplete()
    {
        repairProgress =
            Mathf.Clamp(repairProgress, 0f, 100f);

        if (repairProgress >= 100f)
        {
            repairProgress = 100f;
            isCompleted = true;
        }
    }


    // 수리 UI 업데이트
    private void UpdateUI()
    {
        if (repairFill != null)
        {
            repairFill.fillAmount =
                repairProgress / 100f;
        }

        if (repairText != null)
        {
            repairText.text =
                Mathf.FloorToInt(repairProgress) + "%";
        }
    }


    // 이벤트 연결 해제
    private void OnDestroy()
    {
        if (skillCheck != null)
        {
            skillCheck.OnSkillCheckResult -= HandleSkillResult;
        }
    }
}
