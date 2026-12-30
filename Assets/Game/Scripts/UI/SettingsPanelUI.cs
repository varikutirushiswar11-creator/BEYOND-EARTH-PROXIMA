using System.Collections.Generic;
using BeyondEarth.Core;
using UnityEngine;
using UnityEngine.UI;

namespace BeyondEarth.UI
{
    /// <summary>
    /// Binds Settings UI controls (Master/Music/SFX volume, Quality, Resolution, Fullscreen) to SettingsManager.
    /// </summary>
    public class SettingsPanelUI : MonoBehaviour
    {
        [Header("Audio")]
        [SerializeField] private Slider _masterSlider;
        [SerializeField] private Slider _musicSlider;
        [SerializeField] private Slider _sfxSlider;

        [Header("Graphics & Display")]
        [SerializeField] private Dropdown _qualityDropdown;
        [SerializeField] private Dropdown _resolutionDropdown;
        [SerializeField] private GameObject _resolutionRow;
        [SerializeField] private Toggle _fullscreenToggle;
        [SerializeField] private GameObject _fullscreenRow;

        [Header("Navigation")]
        [SerializeField] private Button _backButton;

        public Button BackButton => _backButton;

        private bool _isPopulating;

        private void OnEnable()
        {
            PopulateControls();
            BindListeners();
        }

        private void OnDisable()
        {
            UnbindListeners();
            SettingsManager.Save();
        }

        private void PopulateControls()
        {
            _isPopulating = true;

            if (_masterSlider != null) _masterSlider.value = SettingsManager.MasterVolume;
            if (_musicSlider != null) _musicSlider.value = SettingsManager.MusicVolume;
            if (_sfxSlider != null) _sfxSlider.value = SettingsManager.SfxVolume;

            if (_qualityDropdown != null)
            {
                _qualityDropdown.ClearOptions();
                _qualityDropdown.AddOptions(new List<string>(QualitySettings.names));
                _qualityDropdown.value = SettingsManager.QualityIndex;
                _qualityDropdown.RefreshShownValue();
            }

            bool desktopDisplay = SettingsManager.SupportsResolutionAndFullscreen;
            if (_resolutionRow != null) _resolutionRow.SetActive(desktopDisplay);
            if (_fullscreenRow != null) _fullscreenRow.SetActive(desktopDisplay);

            if (desktopDisplay)
            {
                if (_fullscreenToggle != null)
                    _fullscreenToggle.isOn = SettingsManager.IsFullscreen;

                if (_resolutionDropdown != null)
                {
                    _resolutionDropdown.ClearOptions();
                    Resolution[] resolutions = Screen.resolutions;
                    var options = new List<string>(resolutions.Length);
                    for (int i = 0; i < resolutions.Length; i++)
                    {
                        options.Add($"{resolutions[i].width} x {resolutions[i].height}");
                    }

                    if (options.Count == 0)
                        options.Add($"{Screen.width} x {Screen.height}");

                    _resolutionDropdown.AddOptions(options);
                    _resolutionDropdown.value = Mathf.Clamp(SettingsManager.ResolutionIndex, 0, options.Count - 1);
                    _resolutionDropdown.RefreshShownValue();
                }
            }

            _isPopulating = false;
        }

        private void BindListeners()
        {
            if (_masterSlider != null) _masterSlider.onValueChanged.AddListener(OnMasterChanged);
            if (_musicSlider != null) _musicSlider.onValueChanged.AddListener(OnMusicChanged);
            if (_sfxSlider != null) _sfxSlider.onValueChanged.AddListener(OnSfxChanged);
            if (_qualityDropdown != null) _qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
            if (_resolutionDropdown != null) _resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
            if (_fullscreenToggle != null) _fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
        }

        private void UnbindListeners()
        {
            if (_masterSlider != null) _masterSlider.onValueChanged.RemoveListener(OnMasterChanged);
            if (_musicSlider != null) _musicSlider.onValueChanged.RemoveListener(OnMusicChanged);
            if (_sfxSlider != null) _sfxSlider.onValueChanged.RemoveListener(OnSfxChanged);
            if (_qualityDropdown != null) _qualityDropdown.onValueChanged.RemoveListener(OnQualityChanged);
            if (_resolutionDropdown != null) _resolutionDropdown.onValueChanged.RemoveListener(OnResolutionChanged);
            if (_fullscreenToggle != null) _fullscreenToggle.onValueChanged.RemoveListener(OnFullscreenChanged);
        }

        private void OnMasterChanged(float value)
        {
            if (!_isPopulating) SettingsManager.SetMasterVolume(value);
        }

        private void OnMusicChanged(float value)
        {
            if (!_isPopulating) SettingsManager.SetMusicVolume(value);
        }

        private void OnSfxChanged(float value)
        {
            if (!_isPopulating) SettingsManager.SetSfxVolume(value);
        }

        private void OnQualityChanged(int index)
        {
            if (!_isPopulating) SettingsManager.SetQualityIndex(index);
        }

        private void OnResolutionChanged(int index)
        {
            if (!_isPopulating) SettingsManager.SetResolutionIndex(index);
        }

        private void OnFullscreenChanged(bool isFullscreen)
        {
            if (!_isPopulating) SettingsManager.SetFullscreen(isFullscreen);
        }
    }
}
