using Assets.ScriptableObjects;
using UnityEditor;
using UnityEngine;

namespace Assets.Scripts
{
    public static class RecipeHelper
    {
        // Helpers
        static bool Match(RecipeInput input, IngredientDef def, IngredientState state)
        {
            return input.ingredientDef == def && input.state == state && input.quantity == 1;
        }

        public static Recipe FindTwoInputRecipe(
            RecipeBook book,
            StationType station,                      // ex: Assemble, Cut, etc.
            IngredientDef defA, IngredientState stA,  // ingrédient sur la box
            IngredientDef defB, IngredientState stB)  // ingrédient en main
            {
            if (book == null || book.recipes == null) return null;

            foreach (var r in book.recipes)
            {
                if (r == null) continue;
                if (r.stationRequired != station) continue;
                if (r.inputs == null || r.inputs.Length != 2) continue;

                var i0 = r.inputs[0];
                var i1 = r.inputs[1];

                // ordre 1 : box→i0 & main→i1
                bool order1 = Match(i0, defA, stA) && Match(i1, defB, stB);
                // ordre 2 : box→i1 & main→i0
                bool order2 = Match(i1, defA, stA) && Match(i0, defB, stB);

                if (order1 || order2)
                    return r;
            }
            return null;
        }
    }
}