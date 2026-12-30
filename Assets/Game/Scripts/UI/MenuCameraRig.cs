using UnityEngine;

namespace BeyondEarth.UI
{
    /// <summary>
    /// Gentle cinematic camera drift overlooking the spacecraft bridge and deep-space vista.
    /// </summary>
    public class MenuCameraRig : MonoBehaviour
    {
        [SerializeField] private float _yawAmplitude = 1.8f;
        [SerializeField] private float _pitchAmplitude = 0.7f;
        [SerializeField] private float _driftFrequency = 0.18f;

        private Quaternion _initialRotation;

        private void Awake()
        {
            _initialRotation = transform.localRotation;
        }

        private void Update()
        {
            float t = Time.time * _driftFrequency;
            float yaw = Mathf.Sin(t) * _yawAmplitude;
            float pitch = Mathf.Cos(t * 0.75f) * _pitchAmplitude;
            transform.localRotation = _initialRotation * Quaternion.Euler(pitch, yaw, 0f);
        }
    }
}
