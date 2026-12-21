using System.Collections.Generic;
using UnityEngine;

public class PaperCup : MonoBehaviour
{
    [SerializeField] private List<Ingredient> ingredients = new();
    public IReadOnlyList<Ingredient> Ingredients => ingredients;

    public bool IsEmpty => ingredients.Count <= 0;

    public void Put(Ingredient ingredient)
    {
        ingredients.Add(ingredient);
    }

    public void Clear()
    {
        ingredients.Clear();
    }
}
