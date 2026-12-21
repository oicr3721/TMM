
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;

public class Player : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PaperCup cup;
    [SerializeField] private float speed = 1f;
    [SerializeField] private Camera camera;
    [SerializeField] private PlayerCamera playerCamera;

    [Header("Pee")]
    [SerializeField] private float maxPee = 10f;
    [SerializeField] private float peePerIngredient = 1f;
    [SerializeField] private float peeDrainPerSecond = 1f;
    [SerializeField] private Slider peeSlider;

    [Header("Pee Penalty UI")]
    [SerializeField] private CanvasGroup peeOverlay;
    [SerializeField] private float peeBlinkSpeed = 1f;

    [Header("Drink Effects")]
    [SerializeField] private float awakeningDuration = 3f;

    private float pee;

    private Coroutine awakeningCoroutine;

    public bool HasCup => cup != null;
    public PaperCup Cup => cup;

    public float Pee => pee;
    public float MaxPee => maxPee;

    public bool IsAwakened { get; private set; }
    public bool IsPeePenalty { get; private set; }

    private void Awake()
    {
        maxPee = Mathf.Max(0.01f, maxPee);

        if (peeSlider != null)
        {
            peeSlider.minValue = 0f;
            peeSlider.maxValue = maxPee;
            peeSlider.value = pee;
        }

        SetPeeOverlay(0f);
        UpdatePeeUI();
    }

    private void Update()
    {
        UpdateCup();
        UpdateCameraInput();

        if (IsPeePenalty)
            UpdatePeePenalty();
    }

    // 컵 이동 및 음료 마시기 입력
    private void UpdateCup()
    {
        if (!HasCup || Mouse.current == null)
            return;

        Vector3 mousePosition = Mouse.current.position.ReadValue();

        mousePosition.z = Mathf.Abs(
            camera.transform.position.z - cup.transform.position.z
        );

        Vector3 worldPosition = camera.ScreenToWorldPoint(mousePosition);

        Vector3 pos = Vector3.Lerp(
            cup.transform.position,
            worldPosition,
            20f * Time.deltaTime
        );

        pos.z = playerCamera.HandOffset;

        cup.transform.position = pos;

        // Pee 페널티 중에는 음료를 마실 수 없음
        if (!IsPeePenalty &&
            Mouse.current.rightButton.wasPressedThisFrame)
        {
            Drink();
        }
    }

    // 카메라 입력
    private void UpdateCameraInput()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            playerCamera.RotateCamera(1);
        }
        else if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            playerCamera.RotateCamera(-1);
        }
    }

    // 음료 마시기
    private void Drink()
    {
        if (cup == null || IsPeePenalty)
            return;

        int ingredientCount = cup.Ingredients.Count;

        if (ingredientCount <= 0)
            return;

        // 컵 버리기
        Destroy(cup.gameObject);
        cup = null;
        SFXManager.Instance.PlaySFX(SFXType.Drink, loop: false);

        // 고개 들기 연출
        //if (playerCamera != null)
        //    playerCamera.PlayDrinkAnimation();

        // 각성 효과
        ApplyAwakening();

        // Pee 증가
        AddPee(ingredientCount * peePerIngredient);
    }

    // 각성 효과
    private void ApplyAwakening()
    {
        IsAwakened = true;

        if (playerCamera != null)
            playerCamera.SetAwakened(true);

        if (awakeningCoroutine != null)
            StopCoroutine(awakeningCoroutine);

        awakeningCoroutine = StartCoroutine(AwakeningRoutine());
    }

    private IEnumerator AwakeningRoutine()
    {
        yield return new WaitForSeconds(awakeningDuration);

        IsAwakened = false;

        if (playerCamera != null)
            playerCamera.SetAwakened(false);

        awakeningCoroutine = null;
    }

    // Pee 증가
    private void AddPee(float amount)
    {
        if (IsPeePenalty)
            return;

        pee = Mathf.Min(pee + amount, maxPee);

        UpdatePeeUI();

        if (pee >= maxPee)
            StartPeePenalty();
    }

    // Pee 페널티 시작
    private void StartPeePenalty()
    {
        if (IsPeePenalty)
            return;

        IsPeePenalty = true;

        // 진행 중인 각성 효과 종료
        if (awakeningCoroutine != null)
        {
            StopCoroutine(awakeningCoroutine);
            awakeningCoroutine = null;
        }

        IsAwakened = false;

        if (playerCamera != null)
        {
            playerCamera.SetAwakened(false);
            playerCamera.SetPeePenalty(true);
        }

        // QTE 판정 범위 축소 상태 전달
        if (RepairSystem.Instance != null)
            RepairSystem.Instance.SetPeePenalty(true);
    }

    // Pee 페널티 진행
    private void UpdatePeePenalty()
    {
        // Pee 감소
        pee = Mathf.Max(
            0f,
            pee - peeDrainPerSecond * Time.deltaTime
        );

        UpdatePeeUI();

        // 노란색 오버레이 깜빡임
        float blink = (Mathf.Sin(Time.time * peeBlinkSpeed * Mathf.PI * 2f) + 1f) * 0.5f;

        SetPeeOverlay(blink);

        // Pee가 모두 감소하면 페널티 종료
        if (pee <= 0f)
            EndPeePenalty();
    }

    // Pee 페널티 종료
    private void EndPeePenalty()
    {
        IsPeePenalty = false;
        pee = 0f;

        SetPeeOverlay(0f);
        UpdatePeeUI();

        if (playerCamera != null)
            playerCamera.SetPeePenalty(false);

        if (RepairSystem.Instance != null)
            RepairSystem.Instance.SetPeePenalty(false);
    }

    private void SetPeeOverlay(float alpha)
    {
        if (peeOverlay == null)
            return;

        peeOverlay.alpha = alpha;
        peeOverlay.interactable = false;
        peeOverlay.blocksRaycasts = false;
    }

    private void UpdatePeeUI()
    {
        if (peeSlider != null)
            peeSlider.value = pee;
    }

    public PaperCup PutDownCup()
    {
        PaperCup putDownCup = cup;
        cup = null;

        return putDownCup;
    }

    public void GetCup(PaperCup cup)
    {
        if (cup == null || HasCup)
            return;

        this.cup = cup;
    }
}
