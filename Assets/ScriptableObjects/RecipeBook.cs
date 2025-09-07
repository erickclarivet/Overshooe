using UnityEditor;
using UnityEngine;

namespace Assets.ScriptableObjects
{
    [CreateAssetMenu(menuName = "Game/RecipeBook")]
    public class RecipeBook : ScriptableObject
    {
        public Recipe[] recipes;
    }
}