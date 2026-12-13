using UnityEngine;

namespace EyesOfTheState.Stealth
{
    /// <summary>
    /// A dark area (under stairs, a collapsed roof, an unlit doorway). While Karl stands inside, guards see him less
    /// well: his <see cref="PlayerVisibility.VisibilityFactor"/> is multiplied by the config's shadow visibility, which
    /// stacks with crouching. Shadow never makes Karl fully invisible; only a hiding spot does.
    /// Needs a trigger Collider2D on the Trigger layer.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class ShadowZone : MonoBehaviour
    {
        [Header("Debug")]
        [SerializeField] private Color _gizmoColor = new Color(0.1f, 0.1f, 0.3f, 0.35f);

        private PlayerVisibility _visibility;
        private int _collidersInside;

        private void Awake()
        {
            var zoneCollider = GetComponent<Collider2D>();
            if (!zoneCollider.isTrigger)
                Debug.LogWarning($"{nameof(ShadowZone)} on '{name}': the Collider2D should be a trigger.", this);
        }

        private void OnDisable()
        {
            // Leaving the scene or switching the zone off must not leave Karl stuck "in shadow".
            if (_visibility != null && _collidersInside > 0) _visibility.ExitShadow();
            _visibility = null;
            _collidersInside = 0;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerVisibility visibility = other.GetComponentInParent<PlayerVisibility>();
            if (visibility == null) return;

            // Karl may have more than one collider; count them so he only "enters" once.
            if (_collidersInside == 0)
            {
                _visibility = visibility;
                _visibility.EnterShadow();
            }

            if (visibility == _visibility) _collidersInside++;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (_visibility == null) return;
            if (other.GetComponentInParent<PlayerVisibility>() != _visibility) return;

            _collidersInside--;
            if (_collidersInside > 0) return;

            _visibility.ExitShadow();
            _visibility = null;
            _collidersInside = 0;
        }

        private void OnDrawGizmos()
        {
            var zoneCollider = GetComponent<Collider2D>();
            if (zoneCollider == null) return;

            Bounds bounds = zoneCollider.bounds;
            Gizmos.color = _gizmoColor;
            Gizmos.DrawCube(bounds.center, bounds.size);
            Gizmos.color = new Color(_gizmoColor.r, _gizmoColor.g, _gizmoColor.b, 1f);
            Gizmos.DrawWireCube(bounds.center, bounds.size);
        }
    }
}
