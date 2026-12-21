
using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class MachinePart : MonoBehaviour, IPointerClickHandler, ITooltip
{
    [SerializeField] private string machineName;
    [SerializeField] private Sprite brokenSprite;
    [SerializeField] private Sprite repairSprite;
    [SerializeField] private ParticleSystem smoke;

    [SerializeField] private float repairProgress;

    private SpriteRenderer sr;
    private bool isDestroyed;

    public float RepairProgress => repairProgress;

    public bool IsBroken => !IsRepaired && !isDestroyed;
    public bool IsRepaired => repairProgress >= 1f;
    public bool IsDestroyed => isDestroyed;

    public event Action<MachinePart> OnBroken;
    public event Action<MachinePart> OnRepaired;
    public event Action<MachinePart> OnDestroyed;

    public string Desc() =>
        $"{machineName}\n{Mathf.Max(0f, repairProgress) * 100f:F0}%";

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        UpdateVisual();
    }

    // 수리 진행도 증가
    public void Repair(float amount)
    {
        if (!IsBroken || amount <= 0f)
            return;

        float previousProgress = repairProgress;

        repairProgress = Mathf.Clamp01(repairProgress + amount);

        // 수리 완료
        if (previousProgress < 1f && repairProgress >= 1f)
        {
            repairProgress = 1f;

            UpdateVisual();
            OnRepaired?.Invoke(this);
        }
    }

    // 손님에게 공격받아 수리 진행도 감소
    public void Break(float amount)
    {
        if (isDestroyed || amount <= 0f)
            return;

        bool wasRepaired = IsRepaired;

        repairProgress -= amount;

        // 완전히 파괴
        if (repairProgress < 0f)
        {
            isDestroyed = true;

            if (smoke != null)
                smoke.Play();

            OnDestroyed?.Invoke(this);
            return;
        }

        // 수리 완료 상태에서 다시 고장
        if (wasRepaired && IsBroken)
        {
            UpdateVisual();
            OnBroken?.Invoke(this);
        }
    }

    private void UpdateVisual()
    {
        if (sr != null)
            sr.sprite = IsRepaired ? repairSprite : brokenSprite;

        if (smoke != null)
        {
            if (IsBroken)
                smoke.Play();
            else
                smoke.Stop();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!IsBroken)
            return;

        RepairSystem.Instance?.Open(this);
    }
}
