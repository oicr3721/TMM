using System.Collections.Generic;
using UnityEngine;

public class OrderManager : MonoBehaviour
{
    [SerializeField] private List<MenuButton> menuButtons = new();
    [SerializeField] private float spawnInterval = 10f;

    private float timer = 0f;
    private int currentIndex = 0;

    private void Start()
    {
        foreach (MenuButton button in menuButtons)
            button.Hide();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer -= spawnInterval;
            ShowNextOrder();
        }
    }

    private void ShowNextOrder()
    {
        if (currentIndex >= menuButtons.Count)
            return;

        menuButtons[currentIndex].Show();
        currentIndex++;
    }
}