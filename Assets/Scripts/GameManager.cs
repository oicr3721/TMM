
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[NoAutoStaticsCleanup]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private List<MachinePart> machineParts = new();
    [SerializeField] private Player player;

    [Header("Customer Kick")]
    [SerializeField, Range(0f, 1f)]
    private float customerKickDamage = 0.2f;

    public Player Player => player;

    private bool isGameOver;
    private bool isGameClear;

    public bool IsGameOver => isGameOver;
    public bool IsGameClear => isGameClear;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        foreach (MachinePart part in machineParts)
        {
            if (part == null)
                continue;

            part.OnBroken += HandleBroken;
            part.OnRepaired += HandleRepaired;
            part.OnDestroyed += HandleDestroyed;
        }
    }

    private void Start()
    {
        CheckGameClear();
    }

    private void OnDisable()
    {
        foreach (MachinePart part in machineParts)
        {
            if (part == null)
                continue;

            part.OnBroken -= HandleBroken;
            part.OnRepaired -= HandleRepaired;
            part.OnDestroyed -= HandleDestroyed;
        }
    }

    // 손님이 발로 찼을 때 호출
    public void OnCustomerKicked()
    {
        if (isGameOver || isGameClear)
            return;

        BreakRandomMachine();
    }

    // 랜덤한 기계에 피해
    private void BreakRandomMachine()
    {
        List<MachinePart> candidates = new();

        foreach (MachinePart part in machineParts)
        {
            if (part == null || part.IsDestroyed)
                continue;

            candidates.Add(part);
        }

        if (candidates.Count == 0)
            return;

        MachinePart target = candidates[Random.Range(0, candidates.Count)];

        Debug.Log($"{target.name} 피격! 피해량: {customerKickDamage * 100f}%");

        target.Break(customerKickDamage);
    }

    private void HandleBroken(MachinePart part)
    {
        Debug.Log($"{part.name} 고장!");
    }

    private void HandleRepaired(MachinePart part)
    {
        Debug.Log($"{part.name} 수리 완료!");

        CheckGameClear();
    }

    private void HandleDestroyed(MachinePart part)
    {
        Debug.Log($"{part.name} 파괴됨!");

        GameOver();
    }

    // 모든 기계가 수리되었는지 확인
    private void CheckGameClear()
    {
        if (isGameOver || isGameClear)
            return;

        foreach (MachinePart part in machineParts)
        {
            if (part == null || !part.IsRepaired)
                return;
        }

        GameClear();
    }

    private void GameOver()
    {
        if (isGameOver || isGameClear)
            return;

        isGameOver = true;

        Debug.Log("Game Over!");

        FadeManager.Instance.LoadSceneWithFade("GameOver");
    }

    private void GameClear()
    {
        if (isGameOver || isGameClear)
            return;

        isGameClear = true;

        Debug.Log("Game Clear!");

        FadeManager.Instance.LoadSceneWithFade("GameClear");
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
