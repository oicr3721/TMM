using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class OrderManager : MonoBehaviour, IPointerClickHandler
{
    [Header("Orders")]
    [SerializeField] private List<MenuButton> menuButtons = new();
    [SerializeField] private float orderInterval = 10f;

    [Header("Difficulty")]
    [SerializeField] private int difficultyStartOrder = 5;
    [SerializeField] private int difficultyIncreaseInterval = 3;
    [SerializeField] private float easyBias = 0.5f;

    [Header("References")]
    [SerializeField] private PlayerCamera playerCamera;
    [SerializeField] private Player player;

    [Header("Warning Animation")]
    [SerializeField] private string handTriggerName = "Show";
    [SerializeField, Range(0f, 1f)] private float warningChance = 0.5f;
    [SerializeField] private Animator handAnimator;
    private bool warningChecked;

    private MenuButton currentButton;

    private float timer;
    private int orderCount;

    private void Start()
    {
        foreach (MenuButton button in menuButtons)
            button.Hide();

        ShowNextOrder();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        // 제한 시간의 50% 경과 시 한 번만 확률 검사
        if (!warningChecked && timer >= orderInterval * 0.5f)
        {
            warningChecked = true;

            if (Random.value < warningChance)
            {
                handAnimator.SetTrigger(handTriggerName);
                SFXManager.Instance.PlaySFX(SFXType.Um);
            }
        }

        if (timer >= orderInterval)
        {
            timer -= orderInterval;
            warningChecked = false;

            if (currentButton != null)
            {
                Debug.Log("주문 시간 초과!");

                currentButton.Hide();
                currentButton = null;

                playerCamera.Shake();
            }

            ShowNextOrder();
        }
    }

    private void ShowNextOrder()
    {
        MenuButton nextButton = GetRandomMenuButton();

        if (nextButton == null)
        {
            Debug.LogWarning("출현 가능한 메뉴가 없습니다.");
            return;
        }

        currentButton = nextButton;
        currentButton.Show();

        SFXManager.Instance.PlaySFX(SFXType.Button);

        orderCount++;

        Debug.Log($"주문 등장! 현재 주문 횟수: {orderCount}");
    }

    private MenuButton GetRandomMenuButton()
    {
        if (menuButtons.Count == 0)
            return null;

        // 현재 출현 가능한 최대 재료 개수
        int difficultyStep = 0;

        if (orderCount >= difficultyStartOrder)
        {
            difficultyStep =
                1 + (orderCount - difficultyStartOrder)
                / Mathf.Max(1, difficultyIncreaseInterval);
        }

        // 가장 쉬운 메뉴의 재료 개수
        int minCount = int.MaxValue;

        foreach (MenuButton button in menuButtons)
        {
            if (button.Menu == null)
                continue;

            minCount = Mathf.Min(
                minCount,
                button.Menu.IngredientCount
            );
        }

        if (minCount == int.MaxValue)
            return null;

        int maxCount = minCount + difficultyStep;

        // 난이도 조건에 맞는 메뉴 수집
        List<MenuButton> candidates = new();

        foreach (MenuButton button in menuButtons)
        {
            if (button.Menu == null)
                continue;

            if (button.Menu.IngredientCount <= maxCount)
                candidates.Add(button);
        }

        if (candidates.Count == 0)
            return null;

        // 쉬운 메뉴에 가중치를 부여한 랜덤 선택
        float totalWeight = 0f;
        List<float> weights = new();

        foreach (MenuButton button in candidates)
        {
            int difficulty =
                button.Menu.IngredientCount - minCount;

            float weight = 1f / (1f + difficulty * easyBias);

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

    public void OnPointerClick(PointerEventData eventData)
    {
        SubmitOrder();
    }

    private void SubmitOrder()
    {
        if (!player.HasCup || currentButton == null)
            return;

        PaperCup submittedCup = player.PutDownCup();

        bool isCorrect = currentButton.Check(
            new List<Ingredient>(submittedCup.Ingredients)
        );

        Destroy(submittedCup.gameObject);

        currentButton.Hide();
        currentButton = null;

        if (isCorrect)
        {
            Debug.Log("주문 성공!");
            SFXManager.Instance.PlaySFX(SFXType.Right);
        }
        else
        {
            Debug.Log("잘못된 음료!");
            playerCamera.Shake();
        }
    }
}