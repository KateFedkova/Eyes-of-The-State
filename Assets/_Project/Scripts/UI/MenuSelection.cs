using UnityEngine;
using UnityEngine.EventSystems;

namespace EyesOfTheState.UI
{
    /// <summary>
    /// Gives a button keyboard focus when a menu panel opens, so arrow keys / Enter work without the mouse.
    /// </summary>
    public static class MenuSelection
    {
        public static void Select(GameObject target)
        {
            // EventSystem.current is Unity's own handle to the scene's EventSystem, not a scene search.
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null || target == null) return;

            // Clearing first makes the button redraw its highlight even if it was already selected.
            eventSystem.SetSelectedGameObject(null);
            eventSystem.SetSelectedGameObject(target);
        }

        /// <summary>
        /// Call every frame while a menu is open. A mouse click on empty space clears the selection, which would
        /// leave the arrow keys with nothing to move; this puts focus back on <paramref name="fallback"/>.
        /// </summary>
        public static void KeepSelected(GameObject fallback)
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null || fallback == null) return;

            GameObject selected = eventSystem.currentSelectedGameObject;
            if (selected == null || !selected.activeInHierarchy) eventSystem.SetSelectedGameObject(fallback);
        }
    }
}
