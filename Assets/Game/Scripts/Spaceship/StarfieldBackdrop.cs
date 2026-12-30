using UnityEngine;

namespace BeyondEarth.Spaceship
{
    /// <summary>
    /// Subtle, Android-friendly starfield drift for the deep-space vista outside observation windows.
    /// </summary>
    public class StarfieldBackdrop : MonoBehaviour
    {
        [SerializeField] private float _driftSpeedDegreesPerSecond = 0.25f;
        [SerializeField] private Vector3 _driftAxis = new Vector3(0.15f, 1f, 0.05f);

        private Vector3 _normalizedAxis;

        private void Awake()
        {
            _normalizedAxis = _driftAxis.sqrMagnitude > 0.0001f ? _driftAxis.normalized : Vector3.up;
        }

        private void Update()
        {
            transform.Rotate(_normalizedAxis, _driftSpeedDegreesPerSecond * Time.deltaTime, Space.Self);
        }
    }
}
