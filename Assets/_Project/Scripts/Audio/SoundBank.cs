using UnityEngine;

namespace EyesOfTheState.Audio
{
    /// <summary>
    /// A set of variations of one sound (e.g. eight footsteps) with a volume and pitch range. Each play picks a
    /// random clip, never the same one twice in a row, so repeated sounds don't sound mechanical.
    /// </summary>
    [CreateAssetMenu(menuName = "Eyes of the State/Audio/Sound Bank", fileName = "SoundBank")]
    public sealed class SoundBank : ScriptableObject
    {
        [Tooltip("Variations of the sound. One is picked at random each time.")]
        [SerializeField] private AudioClip[] _clips;

        [Tooltip("Random volume range for each play (before the caller's volume scale).")]
        [SerializeField] private Vector2 _volumeRange = new Vector2(0.8f, 1f);

        [Tooltip("Random pitch range for each play. 1 = original pitch.")]
        [SerializeField] private Vector2 _pitchRange = new Vector2(0.95f, 1.05f);

        private int _lastIndex = -1;

        public bool HasClips => _clips != null && _clips.Length > 0;

        /// <summary>
        /// Plays one variation on <paramref name="source"/> as a one-shot. Sets the source's pitch, so give each bank
        /// user its own AudioSource if pitches must not affect each other.
        /// </summary>
        public void Play(AudioSource source, float volumeScale = 1f, float pitchScale = 1f)
        {
            if (source == null || !HasClips) return;

            AudioClip clip = _clips[PickIndex()];
            if (clip == null) return;

            source.pitch = Random.Range(_pitchRange.x, _pitchRange.y) * pitchScale;
            source.PlayOneShot(clip, Random.Range(_volumeRange.x, _volumeRange.y) * volumeScale);
        }

        private int PickIndex()
        {
            if (_clips.Length == 1) return 0;

            int index;
            if (_lastIndex < 0 || _lastIndex >= _clips.Length)
            {
                index = Random.Range(0, _clips.Length);
            }
            else
            {
                // Pick from all clips except the last one, without a retry loop.
                index = Random.Range(0, _clips.Length - 1);
                if (index >= _lastIndex) index++;
            }

            _lastIndex = index;
            return index;
        }

        private void OnValidate()
        {
            if (_volumeRange.y < _volumeRange.x) _volumeRange.y = _volumeRange.x;
            if (_pitchRange.y < _pitchRange.x) _pitchRange.y = _pitchRange.x;
            if (!HasClips) Debug.LogWarning($"{name}: Sound Bank has no clips.", this);
        }
    }
}
