
using UnityEngine;
using UnityEngine.InputSystem;
using System;

public enum SkillResult
{
    Great,
    Success,
    Fail
}

public class SkillCheckUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject skillCheckPanel;
    public RectTransform needle;

    [Header("성공 구간")]
    public ArcGraphic greatZone;
    public ArcGraphic successZone;

    [Header("QTE 설정")]
    public float rotationDuration = 1f;
    public float greatAngle = 10f;
    public float successAngle = 45f;

    [Header("Pee 페널티")]
    [SerializeField, Range(0f, 1f)]
    private float peePenaltyAngleMultiplier = 0.7f;

    public bool IsRunning { get; private set; }

    public event Action<SkillResult> OnSkillCheckResult;

    private float timer;
    private float startAngle;

    private float currentGreatAngle;
    private float currentSuccessAngle;

    private bool isPeePenalty;

    private void Start()
    {
        if (skillCheckPanel != null)
            skillCheckPanel.SetActive(false);
    }

    private void Update()
    {
        if (!IsRunning)
            return;

        timer += Time.deltaTime;

        // 바늘 시계 방향 회전
        float currentAngle =
            (timer / rotationDuration) * 360f;

        needle.localRotation =
            Quaternion.Euler(0f, 0f, -currentAngle);

        // Space 키 입력
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            CheckResult(currentAngle);
            return;
        }

        // 한 바퀴 동안 입력하지 않으면 실패
        if (timer >= rotationDuration)
        {
            EndSkillCheck(SkillResult.Fail);
        }
    }

    // Pee 페널티 상태 설정
    public void SetPeePenalty(bool value)
    {
        isPeePenalty = value;
    }

    public void StartSkillCheck()
    {
        if (IsRunning)
            return;

        IsRunning = true;
        timer = 0f;

        // 현재 상태에 따른 판정 범위 계산
        float multiplier = isPeePenalty
            ? peePenaltyAngleMultiplier
            : 1f;

        currentGreatAngle = greatAngle * multiplier;
        currentSuccessAngle = successAngle * multiplier;

        float totalAngle = currentGreatAngle + currentSuccessAngle;

        // 성공 구간 시작 위치 랜덤
        startAngle = UnityEngine.Random.Range(
            0f,
            Mathf.Max(0f, 360f - totalAngle)
        );

        // 대성공 구간
        if (greatZone != null)
        {
            greatZone.SetArc(
                startAngle,
                currentGreatAngle
            );
        }

        // 일반 성공 구간
        if (successZone != null)
        {
            successZone.SetArc(
                startAngle + currentGreatAngle,
                currentSuccessAngle
            );
        }

        // 바늘 초기화
        if (needle != null)
            needle.localRotation = Quaternion.identity;

        if (skillCheckPanel != null)
            skillCheckPanel.SetActive(true);
    }

    private void CheckResult(float currentAngle)
    {
        // 성공 구간 시작점부터 현재 바늘까지의 각도
        float relativeAngle =
            Mathf.Repeat(currentAngle - startAngle, 360f);

        if (relativeAngle <= currentGreatAngle)
        {
            EndSkillCheck(SkillResult.Great);
        }
        else if (relativeAngle <= currentGreatAngle + currentSuccessAngle)
        {
            EndSkillCheck(SkillResult.Success);
        }
        else
        {
            EndSkillCheck(SkillResult.Fail);
        }
    }

    private void EndSkillCheck(SkillResult result)
    {
        IsRunning = false;

        if (skillCheckPanel != null)
            skillCheckPanel.SetActive(false);

        OnSkillCheckResult?.Invoke(result);
    }
}
