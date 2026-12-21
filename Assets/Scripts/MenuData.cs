using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MenuData", menuName = "Scriptable Objects/MenuData")]
public class MenuData : ScriptableObject
{
    [SerializeField] private List<Ingredient> ingredients = new();

    public int IngredientCount => ingredients.Count;

    public bool MatchesIngredients(List<Ingredient> submittedIngredients)
    {
        if (submittedIngredients == null)
            return false;

        if (ingredients.Count != submittedIngredients.Count)
            return false;

        List<Ingredient> remaining = new(ingredients);

        foreach (Ingredient ingredient in submittedIngredients)
        {
            int index = remaining.IndexOf(ingredient);

            if (index < 0)
                return false;

            remaining.RemoveAt(index);
        }

        return remaining.Count == 0;
    }
}