using UnityEngine;
using UnityEngine.Rendering;

namespace EyesOfTheState.Environment
{
    /// <summary>
    /// Moves a background layer with a fraction of the camera's movement, so far layers drift slowly and look distant.
    /// Horizontally the layer sits where it was placed in the scene when the camera is centred on that spot;
    /// vertically it sits at its scene Y while the camera is at its rest height (Karl on the street).
    /// Factor 0 = fixed in the world (like the level), 1 = glued to the camera (like the sky).
    /// </summary>
    public sealed class ParallaxLayer : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("The Main Camera (the one Cinemachine moves).")]
        [SerializeField] private Camera _camera;

        [Header("Parallax")]
        [Tooltip("How much of the camera's horizontal movement the layer copies. 0 = static, 1 = moves with the camera.")]
        [SerializeField, Range(0f, 1f)] private float _factorX = 0.5f;
        [Tooltip("How much of the camera's vertical movement the layer copies. 0 = static, 1 = moves with the camera.")]
        [SerializeField, Range(0f, 1f)] private float _factorY = 0.5f;
        [Tooltip("Camera height when Karl stands on the street. The layer's Y in the scene is where it sits at this " +
                 "camera height, so changing Y moves the layer on screen by exactly that much.")]
        [SerializeField] private float _cameraRestY = 2.2f;

        private Vector2 _anchor;

        private void Awake()
        {
            _anchor = transform.position;
        }

        private void OnEnable()
        {
            if (_camera == null)
            {
                Debug.LogWarning($"{name}: ParallaxLayer has no Camera assigned.", this);
                enabled = false;
                return;
            }

            // Runs after Cinemachine has moved the camera this frame, so the layer never lags a frame behind.
            RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
        }

        private void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
        }

        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera renderingCamera)
        {
            if (renderingCamera != _camera) return;

            Vector2 cameraPosition = _camera.transform.position;
            float offsetX = cameraPosition.x - _anchor.x;
            float offsetY = cameraPosition.y - _cameraRestY;
            transform.position = new Vector3(
                _anchor.x + offsetX * _factorX,
                _anchor.y + offsetY * _factorY,
                transform.position.z);
        }
    }
}
