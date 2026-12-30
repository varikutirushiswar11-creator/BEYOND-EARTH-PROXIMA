using BeyondEarth.Core;
using UnityEngine;

namespace BeyondEarth.Audio
{
    /// <summary>
    /// Controls ambient music and UI/ship sound effects while honoring SettingsManager volumes.
    /// </summary>
    public class AmbientAudioController : MonoBehaviour
    {
        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioSource _sfxSource;
        [SerializeField] private float _baseMusicVolume = 0.55f;
        [SerializeField] private float _baseSfxVolume = 0.8f;

        private void OnEnable()
        {
            SettingsManager.OnSettingsChanged += ApplyVolumes;
            ApplyVolumes();
        }

        private void OnDisable()
        {
            SettingsManager.OnSettingsChanged -= ApplyVolumes;
        }

        public void PlaySfx(AudioClip clip)
        {
            if (_sfxSource == null || clip == null)
                return;

            _sfxSource.PlayOneShot(clip, _baseSfxVolume * SettingsManager.SfxVolume);
        }

        private void ApplyVolumes()
        {
            if (_musicSource != null)
                _musicSource.volume = _baseMusicVolume * SettingsManager.MusicVolume;

            if (_sfxSource != null)
                _sfxSource.volume = _baseSfxVolume * SettingsManager.SfxVolume;
        }
    }
}
