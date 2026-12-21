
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

    public bool IsRunning { get; private set; }

    public event Action<SkillResult> OnSkillCheckResult;

    private float timer;
    private float startAngle;

    void Start()
    {
        skillCheckPanel.SetActive(false);
    }

    void Update()
    {
        if (!IsRunning) return;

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

    public void StartSkillCheck()
    {
        if (IsRunning) return;

        IsRunning = true;
        timer = 0f;

        // 성공 구간 시작 위치 랜덤
        startAngle = UnityEngine.Random.Range(
            0f,
            360f - (greatAngle + successAngle)
        );

        // 대성공 구간
        greatZone.SetArc(
            startAngle,
            greatAngle
        );

        // 일반 성공 구간
        successZone.SetArc(
            startAngle + greatAngle,
            successAngle
        );

        // 바늘 초기화
        needle.localRotation = Quaternion.identity;

        skillCheckPanel.SetActive(true);
    }

    void CheckResult(float currentAngle)
    {
        // 성공 구간 시작점부터 현재 바늘까지의 각도
        float relativeAngle =
            Mathf.Repeat(currentAngle - startAngle, 360f);

        if (relativeAngle <= greatAngle)
        {
            EndSkillCheck(SkillResult.Great);
        }
        else if (relativeAngle <= greatAngle + successAngle)
        {
            EndSkillCheck(SkillResult.Success);
        }
        else
        {
            EndSkillCheck(SkillResult.Fail);
        }
    }

    void EndSkillCheck(SkillResult result)
    {
        IsRunning = false;

        skillCheckPanel.SetActive(false);

        OnSkillCheckResult?.Invoke(result);
    }
}
