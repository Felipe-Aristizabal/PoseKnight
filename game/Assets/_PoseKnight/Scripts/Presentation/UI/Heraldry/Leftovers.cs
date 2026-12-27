using UnityEngine;

namespace PoseKnight.Presentation.UI.Heraldry
{
    /// <summary>Removes what a graphic made for itself, in the game and while a prefab is being edited.</summary>
    internal static class Leftovers
    {
        public static void Remove(Object thing)
        {
            if (UnityEngine.Application.isPlaying)
            {
                Object.Destroy(thing);
            }
            else
            {
                Object.DestroyImmediate(thing);
            }
        }
    }
}
