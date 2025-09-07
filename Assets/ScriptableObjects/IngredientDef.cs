using UnityEditor;
using UnityEngine;

namespace Assets.ScriptableObjects
{
    [System.Serializable]
    public class StateVisual
    {
        public IngredientState state;
        public Mesh mesh;
        public Material[] materials;
    }

    [CreateAssetMenu(menuName = "Game/Ingredient")]
    public class IngredientDef : ScriptableObject
    {
        public string displayName;
        public GameObject prefab;
        public IngredientState[] allowedStates = new IngredientState[] { IngredientState.Raw };
        public StateVisual[] stateVisuals;
    }
}