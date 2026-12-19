using EyesOfTheState.Core.Events;
using EyesOfTheState.Enemies;
using UnityEngine;

namespace EyesOfTheState.Audio
{
    /// <summary>
    /// Level music in up to three layers (Calm, Suspicious, Alert) that play in sync and crossfade on
    /// AlertLevelChanged. The music follows the most alert guard in the list, so one guard calming down does not drop
    /// the music while another still chases Karl. An empty layer falls back to the next calmer one, so a level with
    /// only a Calm track simply stays calm.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MusicController : MonoBehaviour
    {
        // Small delay so all layers are scheduled to start on exactly the same audio sample.
        private const double ScheduleDelay = 0.1;

        [Header("References")]
        [SerializeField] private MusicConfig _config;

        [Tooltip("Asset: ScriptableObjects/Events/AlertLevelChanged. Raised by every guard.")]
        [SerializeField] private AlertLevelEventChannel _alertLevelChanged;

        [Tooltip("Every guard in the level. The music follows the most alert one. If empty, the music follows the " +
                 "last raised level instead.")]
        [SerializeField] private EnemyBrain[] _guards;

        [Header("Layers (AudioSources on child objects, all clips the same length)")]
        [Tooltip("Always needed. Plays while every guard is Unaware.")]
        [SerializeField] private AudioSource _calm;

        [Tooltip("Optional. Plays while a guard is Suspicious. Empty = stays on Calm.")]
        [SerializeField] private AudioSource _suspicious;

        [Tooltip("Optional. Plays while a guard is Alerted. Empty = uses Suspicious, then Calm.")]
        [SerializeField] private AudioSource _alert;

        [Header("Debug")]
        [SerializeField] private bool _debugLog;

        private AudioSource[] _layers;
        private float[] _weights;
        private int _targetLayer;
        private float _masterFade;

        private void Awake()
        {
            if (_config == null || _calm == null || _calm.clip == null)
            {
                Debug.LogError($"{nameof(MusicController)} on '{name}': Config or Calm layer (with a clip) is not " +
                               "assigned. Disabled.", this);
                enabled = false;
                return;
            }

            _layers = new[] { _calm, _suspicious, _alert };
            _weights = new float[_layers.Length];
            _weights[0] = 1f;

            foreach (AudioSource layer in _layers)
            {
                if (!HasClip(layer)) continue;

                layer.playOnAwake = false;
                layer.loop = true;
                layer.spatialBlend = 0f;
                layer.volume = 0f;
            }
        }

        private void OnEnable()
        {
            if (_alertLevelChanged != null) _alertLevelChanged.OnRaised += OnAlertLevelChanged;
        }

        private void Start()
        {
            if (!enabled) return;

            double startTime = AudioSettings.dspTime + ScheduleDelay;
            foreach (AudioSource layer in _layers)
            {
                if (HasClip(layer)) layer.PlayScheduled(startTime);
            }
        }

        private void Update()
        {
            float deltaTime = Time.unscaledDeltaTime;
            _masterFade = Mathf.MoveTowards(_masterFade, 1f, deltaTime / Mathf.Max(_config.FadeInTime, 0.01f));

            float step = deltaTime / Mathf.Max(_config.CrossfadeTime, 0.01f);
            for (int i = 0; i < _layers.Length; i++)
            {
                _weights[i] = Mathf.MoveTowards(_weights[i], i == _targetLayer ? 1f : 0f, step);
                if (HasClip(_layers[i])) _layers[i].volume = _weights[i] * _masterFade * _config.Volume;
            }
        }

        private void OnDisable()
        {
            if (_alertLevelChanged != null) _alertLevelChanged.OnRaised -= OnAlertLevelChanged;
        }

        private void OnAlertLevelChanged(AlertLevel raisedLevel)
        {
            AlertLevel level = HighestGuardLevel(raisedLevel);
            _targetLayer = LayerFor(level);

            if (_debugLog) Debug.Log($"[Music] Alert level {level} → layer {_layers[_targetLayer].name}.", this);
        }

        private AlertLevel HighestGuardLevel(AlertLevel fallback)
        {
            if (_guards == null || _guards.Length == 0) return fallback;

            AlertLevel highest = AlertLevel.Unaware;
            foreach (EnemyBrain guard in _guards)
            {
                if (guard != null && guard.AlertLevel > highest) highest = guard.AlertLevel;
            }

            return highest;
        }

        /// <summary>The layer for this level, or the next calmer layer that has a clip.</summary>
        private int LayerFor(AlertLevel level)
        {
            for (int i = (int)level; i > 0; i--)
            {
                if (HasClip(_layers[i])) return i;
            }

            return 0;
        }

        private static bool HasClip(AudioSource source) => source != null && source.clip != null;

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: MusicConfig not assigned on MusicController.", this);
            if (_alertLevelChanged == null) Debug.LogWarning($"{name}: AlertLevelChanged channel not assigned.", this);
            if (_calm == null) Debug.LogWarning($"{name}: Calm layer not assigned on MusicController.", this);
        }
    }
}
