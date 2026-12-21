using System.Collections.Generic;
using UnityEngine;

public class MenuButton : MonoBehaviour
{
    [SerializeField] private MenuData menu;

    public MenuData Menu => menu;

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public bool Check(List<Ingredient> ingredients)
    {
        return menu.MatchesIngredients(ingredients);
    }
}