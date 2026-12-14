using UnityEngine;

namespace EyesOfTheState.Violin
{
    /// <summary>
    /// Visual only: on every violin pulse a thin ring grows from Karl out to the noise radius and fades away, so
    /// the player can read how far the music carries. Lives on a child of Karl with a LineRenderer.
    /// The ring stays where the pulse started (world space) even if Karl moves afterwards.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(LineRenderer))]
    public sealed class ViolinNoiseRing : MonoBehaviour
    {
        private const int Segments = 48;

        [Header("References")]
        [SerializeField] private ViolinPlayer _violin;
        [SerializeField] private ViolinConfig _config;

        private readonly Vector3[] _points = new Vector3[Segments];
        private LineRenderer _line;
        private Vector3 _centre;
        private float _radius;
        private float _progress = 1f;

        private void Awake()
        {
            _line = GetComponent<LineRenderer>();
            _line.useWorldSpace = true;
            _line.loop = true;
            _line.positionCount = Segments;
            _line.enabled = false;

            if (_violin == null || _config == null)
            {
                Debug.LogError($"{nameof(ViolinNoiseRing)} on '{name}': Violin or Config not assigned. Disabled.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_violin != null) _violin.Pulsed += OnPulsed;
        }

        private void Update()
        {
            if (_progress >= 1f) return;

            _progress = Mathf.Min(1f, _progress + Time.deltaTime / _config.RingDuration);
            if (_progress >= 1f)
            {
                _line.enabled = false;
                return;
            }

            // Ease out: fast at first, slowing down as it reaches the edge of the noise.
            float eased = 1f - (1f - _progress) * (1f - _progress);
            DrawRing(_radius * eased, 1f - _progress);
        }

        private void OnDisable()
        {
            if (_violin != null) _violin.Pulsed -= OnPulsed;
            _progress = 1f;
            if (_line != null) _line.enabled = false;
        }

        private void OnValidate()
        {
            if (_violin == null) _violin = GetComponentInParent<ViolinPlayer>();
        }

        private void OnPulsed(float radius)
        {
            _centre = transform.position;
            _radius = radius;
            _progress = 0f;
            _line.widthMultiplier = _config.RingWidth;
            _line.enabled = true;
            DrawRing(0f, 1f);
        }

        private void DrawRing(float radius, float opacity)
        {
            for (int i = 0; i < Segments; i++)
            {
                float angle = i * Mathf.PI * 2f / Segments;
                _points[i] = _centre + new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);
            }
            _line.SetPositions(_points);

            Color color = _config.RingColor;
            color.a *= opacity;
            _line.startColor = color;
            _line.endColor = color;
        }
    }
}
