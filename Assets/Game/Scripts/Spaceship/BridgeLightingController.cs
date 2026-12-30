using UnityEngine;

namespace BeyondEarth.Spaceship
{
    /// <summary>
    /// Subtle animated accent lighting for the spacecraft bridge.
    /// Uses minimal real-time lights and zero per-frame allocations for PC + Android scalability.
    /// </summary>
    public class BridgeLightingController : MonoBehaviour
    {
        [Header("Warm Accent Lights")]
        [SerializeField] private Light[] _accentLights;
        [SerializeField] private float _minIntensity = 0.9f;
        [SerializeField] private float _maxIntensity = 1.6f;
        [SerializeField] private float _pulseSpeed = 0.65f;

        [Header("Emissive Console Strip")]
        [SerializeField] private Renderer[] _emissiveRenderers;
        [SerializeField] private Color _baseEmissionColor = new Color(0.15f, 0.68f, 1.0f, 1f);
        [SerializeField] private float _minEmission = 1.1f;
        [SerializeField] private float _maxEmission = 1.65f;

        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private MaterialPropertyBlock _propBlock;

        private void Awake()
        {
            _propBlock = new MaterialPropertyBlock();
        }

        private void Update()
        {
            float t = 0.5f + 0.5f * Mathf.Sin(Time.time * _pulseSpeed);

            if (_accentLights != null)
            {
                float intensity = Mathf.Lerp(_minIntensity, _maxIntensity, t);
                for (int i = 0; i < _accentLights.Length; i++)
                {
                    if (_accentLights[i] != null)
                        _accentLights[i].intensity = intensity;
                }
            }

            if (_emissiveRenderers != null && _emissiveRenderers.Length > 0)
            {
                float emission = Mathf.Lerp(_minEmission, _maxEmission, t);
                _propBlock.SetColor(EmissionColorId, _baseEmissionColor * emission);
                for (int i = 0; i < _emissiveRenderers.Length; i++)
                {
                    if (_emissiveRenderers[i] != null)
                        _emissiveRenderers[i].SetPropertyBlock(_propBlock);
                }
            }
        }
    }
}
