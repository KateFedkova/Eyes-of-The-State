using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace EyesOfTheState.UI
{
    /// <summary>
    /// Blurred, darkened picture of the frozen game behind the pause menu or end screen, so the text is easy to read.
    /// On pause it takes one screenshot (before the menu is drawn), shrinks it several times and scales it back up
    /// with smooth filtering, which blurs it, then shows it full-screen on this RawImage. No shader or package needed.
    /// Put it on a full-screen RawImage under the pause canvas, drawn behind the pause and controls panels.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RawImage))]
    public sealed class PauseBackgroundBlur : MonoBehaviour
    {
        [Header("Look")]
        [Tooltip("How many times the screenshot is halved. More = blurrier. 4 = 1/16 of the screen size.")]
        [SerializeField, Range(1, 6)] private int _blurSteps = 4;

        [Tooltip("Multiplied over the blurred picture. Darker = white text easier to read.")]
        [SerializeField] private Color _tint = new(0.5f, 0.5f, 0.5f, 1f);

        private RawImage _image;
        private RenderTexture _blurred;

        private void Awake()
        {
            _image = GetComponent<RawImage>();
            _image.raycastTarget = false;
            _image.enabled = false;
        }

        private void OnDestroy()
        {
            ReleaseBlurred();
        }

        /// <summary>
        /// Waits for the end of the current frame (so the menu is not in the picture yet), captures the screen and
        /// shows it blurred. Works while time is frozen. Run it as a coroutine and open the menu afterwards.
        /// </summary>
        public IEnumerator CaptureAndShow()
        {
            yield return new WaitForEndOfFrame();

            Texture2D screen = ScreenCapture.CaptureScreenshotAsTexture();
            ReleaseBlurred();
            _blurred = Blur(screen, _blurSteps);
            Destroy(screen);

            _image.texture = _blurred;
            _image.color = _tint;
            _image.enabled = true;
        }

        public void Hide()
        {
            if (_image == null) return;

            _image.enabled = false;
            _image.texture = null;
            ReleaseBlurred();
        }

        private void ReleaseBlurred()
        {
            if (_blurred == null) return;

            RenderTexture.ReleaseTemporary(_blurred);
            _blurred = null;
        }

        /// <summary>Halve the picture <paramref name="steps"/> times, then double it back up all but once.</summary>
        private static RenderTexture Blur(Texture source, int steps)
        {
            int width = source.width;
            int height = source.height;
            RenderTexture current = null;

            for (int i = 0; i < steps; i++)
            {
                width = Mathf.Max(1, width / 2);
                height = Mathf.Max(1, height / 2);
                current = BlitTo(current != null ? current : source, width, height, current);
            }

            // Scaling back up in small steps smooths the blocky look of the tiny picture.
            for (int i = 0; i < steps - 1; i++)
            {
                width *= 2;
                height *= 2;
                current = BlitTo(current, width, height, current);
            }

            return current;
        }

        private static RenderTexture BlitTo(Texture from, int width, int height, RenderTexture toRelease)
        {
            RenderTexture target = RenderTexture.GetTemporary(width, height, 0);
            target.filterMode = FilterMode.Bilinear;
            Graphics.Blit(from, target);
            if (toRelease != null) RenderTexture.ReleaseTemporary(toRelease);
            return target;
        }
    }
}
