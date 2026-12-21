
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class OrderManager : MonoBehaviour, IPointerClickHandler, ITooltip
{
    [Header("Order Timing")]
    [SerializeField] private float orderDuration = 10f;

    // X: 최소 대기 시간, Y: 최대 대기 시간
    [SerializeField] private Vector2 customerWaitDuration = new Vector2(1f, 10f);

    private float currentCustomerWaitDuration;
    private float targetWaitTime;

    [Header("Difficulty")]
    [SerializeField] private int difficultyStartOrder = 5;
    [SerializeField] private int difficultyIncreaseInterval = 3;
    [SerializeField] private float easyBias = 0.5f;

    [Header("Warning")]
    [SerializeField, Range(0f, 1f)]
    private float warningAtElapsedRatio = 0.5f;

    [SerializeField, Range(0f, 1f)]
    private float warningChance = 0.5f;

    [SerializeField] private Animator handAnimator;
    [SerializeField] private string handTriggerName = "Show";

    [Header("References")]
    [SerializeField] private List<MenuButton> menuButtons = new();
    [SerializeField] private PlayerCamera playerCamera;
    [SerializeField] private Player player;

    public string Desc() => "제출";

    private MenuButton currentButton;

    private float orderTimer;
    private float waitTimer;
    private int orderCount;

    private bool warningChecked;

    private void Start()
    {
        foreach (MenuButton button in menuButtons)
        {
            if (button != null)
                button.Hide();
        }

        ShowNextOrder();
    }

    private void Update()
    {
        if (currentButton != null)
            UpdateOrderTimer();
        else
            UpdateWaitTimer();
    }

    // 주문 진행 시간 관리
    private void UpdateOrderTimer()
    {
        orderTimer += Time.deltaTime;

        CheckWarning();

        if (orderTimer >= orderDuration)
        {
            Debug.Log("주문 시간 초과!");

            EndOrder();
            HandleCustomerKick();
        }
    }

    // 손님 등장 대기 시간 관리
    private void UpdateWaitTimer()
    {
        waitTimer += Time.deltaTime;

        if (waitTimer >= targetWaitTime)
            ShowNextOrder();
    }

    // 제한 시간 임박 경고
    private void CheckWarning()
    {
        if (warningChecked)
            return;

        float warningTime = orderDuration * warningAtElapsedRatio;

        if (orderTimer < warningTime)
            return;

        warningChecked = true;

        if (Random.value < warningChance)
        {
            if (handAnimator != null)
                handAnimator.SetTrigger(handTriggerName);

            if (SFXManager.Instance != null)
                SFXManager.Instance.PlaySFX(SFXType.Um);
        }
    }

    // 다음 주문 등장
    private void ShowNextOrder()
    {
        MenuButton nextButton = GetRandomMenuButton();

        if (nextButton == null)
        {
            Debug.LogWarning("출현 가능한 메뉴가 없습니다.");
            waitTimer = 0f;
            return;
        }

        currentButton = nextButton;
        currentButton.Show();

        orderTimer = 0f;
        waitTimer = 0f;
        warningChecked = false;

        // 다음 손님이 등장하기까지의 기본 대기 시간 설정
        float minWait = Mathf.Max(0f, customerWaitDuration.x);
        float maxWait = Mathf.Max(minWait, customerWaitDuration.y);

        currentCustomerWaitDuration = Random.Range(minWait, maxWait);
        targetWaitTime = currentCustomerWaitDuration;

        orderCount++;

        if (SFXManager.Instance != null)
            SFXManager.Instance.PlaySFX(SFXType.Button);

        Debug.Log($"{orderCount}번째 주문: {currentButton.Menu.name}");
    }

    // 주문 종료 공통 처리
    private void EndOrder()
    {
        if (currentButton != null)
        {
            currentButton.Hide();
            currentButton = null;
        }

        orderTimer = 0f;
        waitTimer = 0f;
        warningChecked = false;
    }

    // 난이도에 따른 메뉴 랜덤 선택
    private MenuButton GetRandomMenuButton()
    {
        if (menuButtons.Count == 0)
            return null;

        int minCount = int.MaxValue;

        foreach (MenuButton button in menuButtons)
        {
            if (button == null || button.Menu == null)
                continue;

            minCount = Mathf.Min(minCount, button.Menu.IngredientCount);
        }

        if (minCount == int.MaxValue)
            return null;

        int difficultyStep = 0;

        if (orderCount >= difficultyStartOrder)
        {
            difficultyStep =
                1 + (orderCount - difficultyStartOrder)
                / Mathf.Max(1, difficultyIncreaseInterval);
        }

        int maxCount = minCount + difficultyStep;

        List<MenuButton> candidates = new();

        foreach (MenuButton button in menuButtons)
        {
            if (button == null || button.Menu == null)
                continue;

            if (button.Menu.IngredientCount <= maxCount)
                candidates.Add(button);
        }

        if (candidates.Count == 0)
            return null;

        // 쉬운 메뉴에 가중치 부여
        float totalWeight = 0f;
        List<float> weights = new();

        foreach (MenuButton button in candidates)
        {
            int difficulty = button.Menu.IngredientCount - minCount;

            float weight = 1f / (1f + difficulty * Mathf.Max(0f, easyBias));

            weights.Add(weight);
            totalWeight += weight;
        }

        float randomValue = Random.Range(0f, totalWeight);

        for (int i = 0; i < candidates.Count; i++)
        {
            randomValue -= weights[i];

            if (randomValue <= 0f)
                return candidates[i];
        }

        return candidates[^1];
    }

    // 주문 제출
    public void OnPointerClick(PointerEventData eventData)
    {
        SubmitOrder();
    }

    private void SubmitOrder()
    {
        if (player == null || !player.HasCup || currentButton == null)
            return;

        // 주문 제한 시간 중 남은 시간 계산
        float remainingTime = Mathf.Max(0f, orderDuration - orderTimer);

        PaperCup submittedCup = player.PutDownCup();

        bool isCorrect = currentButton.Check(
            new List<Ingredient>(submittedCup.Ingredients)
        );

        Destroy(submittedCup.gameObject);

        EndOrder();

        if (isCorrect)
        {
            // 기본 대기 시간에 남은 주문 시간을 추가
            targetWaitTime += remainingTime;

            Debug.Log($"주문 성공! 다음 손님까지 {targetWaitTime:F1}초 대기");

            if (SFXManager.Instance != null)
                SFXManager.Instance.PlaySFX(SFXType.Right);
        }
        else
        {
            Debug.Log("잘못된 음료!");
            HandleCustomerKick();
        }
    }

    private void HandleCustomerKick()
    {
        if (playerCamera != null)
            playerCamera.Shake();

        if (GameManager.Instance != null)
            GameManager.Instance.OnCustomerKicked();
    }
}
