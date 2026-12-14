using System.Collections;
using EyesOfTheState.Core.Events;
using EyesOfTheState.Level;
using UnityEngine;

namespace EyesOfTheState.UI
{
    /// <summary>
    /// Full-screen black overlay. Fades to black on <c>RespawnStarted</c> and back on <c>PlayerRespawned</c>,
    /// using the durations from the same <see cref="RespawnConfig"/> as the PlayerRespawner. Put it on a full-screen
    /// black Image with a CanvasGroup, on the top-most canvas.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class ScreenFader : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RespawnConfig _config;

        [Header("Events")]
        [Tooltip("Asset: ScriptableObjects/Events/RespawnStarted.")]
        [SerializeField] private VoidEventChannel _respawnStarted;

        [Tooltip("Asset: ScriptableObjects/Events/PlayerRespawned.")]
        [SerializeField] private VoidEventChannel _playerRespawned;

        [Header("Start")]
        [Tooltip("Start black and fade in when the scene starts.")]
        [SerializeField] private bool _fadeInOnStart = true;

        private CanvasGroup _group;
        private Coroutine _routine;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.interactable = false;
            _group.blocksRaycasts = false; // never swallow clicks meant for menus underneath
            _group.alpha = _fadeInOnStart ? 1f : 0f;

            if (_config == null)
            {
                Debug.LogError($"{nameof(ScreenFader)} on '{name}': Config not assigned. Disabled.", this);
                _group.alpha = 0f;
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_respawnStarted != null) _respawnStarted.OnRaised += FadeOut;
            if (_playerRespawned != null) _playerRespawned.OnRaised += FadeIn;
        }

        private void Start()
        {
            if (_fadeInOnStart) FadeIn();
        }

        private void OnDisable()
        {
            if (_respawnStarted != null) _respawnStarted.OnRaised -= FadeOut;
            if (_playerRespawned != null) _playerRespawned.OnRaised -= FadeIn;

            if (_routine != null)
            {
                StopCoroutine(_routine);
                _routine = null;
            }
        }

        private void FadeOut() => FadeTo(1f, _config.FadeOutDuration);

        private void FadeIn() => FadeTo(0f, _config.FadeInDuration);

        private void FadeTo(float targetAlpha, float duration)
        {
            if (!enabled) return;
            if (_routine != null) StopCoroutine(_routine);
            _routine = StartCoroutine(Fade(targetAlpha, duration));
        }

        private IEnumerator Fade(float targetAlpha, float duration)
        {
            float startAlpha = _group.alpha;
            float time = 0f;

            while (time < duration)
            {
                time += Time.deltaTime;
                _group.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
                yield return null;
            }

            _group.alpha = targetAlpha;
            _routine = null;
        }
    }
}
