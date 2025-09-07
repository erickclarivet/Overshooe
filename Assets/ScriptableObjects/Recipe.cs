using System;
using UnityEditor;
using UnityEngine;

namespace Assets.ScriptableObjects
{
    [Serializable]
    public class RecipeInput
    {
        public IngredientDef ingredientDef;
        public IngredientState state = IngredientState.Raw;
        public int quantity = 1;
    }

    [CreateAssetMenu(menuName = "Game/Recipe")]
    public class Recipe : ScriptableObject
    {
        public string displayName;
        public StationType stationRequired = StationType.Assemble;
        public RecipeInput[] inputs;
        public IngredientDef outputIngredient;
        public IngredientState outputState = IngredientState.Raw;
    }
}