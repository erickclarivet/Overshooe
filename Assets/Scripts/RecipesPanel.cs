using Assets;
using Assets.ScriptableObjects;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RecipesPanel : MonoBehaviour
{
    [SerializeField] List<Recipe> _recipes;
    List<GameObject> _recipeCards = new List<GameObject>();
    [SerializeField] GameObject _recipeCardPrefab;
    float _cardSpace = 100f;
    Vector3 _initialCardPosition = new Vector3(50, -40, 0);

    // Start is called before the first frame update
    void Start()
    {
        for (var i = 0; i < _recipes.Count; i++)
        {
            var recipeCardGO = Instantiate<GameObject>(_recipeCardPrefab);
            var rectTransform = recipeCardGO.GetComponent<RectTransform>();
            rectTransform.SetParent(this.transform);
            rectTransform.anchoredPosition = new Vector3(_initialCardPosition.x + (_cardSpace * i), _initialCardPosition.y, _initialCardPosition.z);
            recipeCardGO.GetComponent<RecipeCard>().SetRecipe(_recipes[i]);
            _recipeCards.Add(recipeCardGO);
        }
    }

    public void RemoveRecipe(Recipe recipe)
    {
        var recipeCardGO = _recipeCards.SingleOrDefault<GameObject>(go => go.GetComponent<RecipeCard>().GetTitle() == recipe.displayName);
        if (recipeCardGO)
        {
            _recipeCards.Remove(recipeCardGO);
            recipeCardGO.GetComponent<RecipeCard>().Destroy();
            _recipes.Remove(recipe);
            RepositionateCards();
        }
    }

    void RepositionateCards()
    {
        for (var i = 0; i < _recipeCards.Count; i++)
        {
            var recipeCardGO = _recipeCards[i].GetComponent<RectTransform>();
            var rectTransform = recipeCardGO.GetComponent<RectTransform>();
            rectTransform.anchoredPosition = new Vector3(_initialCardPosition.x + (_cardSpace * i), _initialCardPosition.y, _initialCardPosition.z);
            recipeCardGO.GetComponent<RecipeCard>().SetRecipe(_recipes[i]);
        }
    }

    public Recipe IsDeliverable(IngredientDef def, IngredientState state)
    {
        return _recipes.SingleOrDefault(r => r.outputIngredient == def && r.outputState == state);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
