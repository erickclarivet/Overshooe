using Assets.ScriptableObjects;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RecipeCard : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _titleCard;
    Recipe _recipe;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetRecipe(Recipe recipe)
    {
        _recipe = recipe;
        _titleCard.text = recipe.displayName;
    }

    public string GetTitle()
    {
        return _titleCard.text;
    }

    public void Destroy()
    {
        Destroy(this.gameObject);
    }
}
