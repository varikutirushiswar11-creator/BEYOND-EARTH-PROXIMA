using System;
using UnityEngine;

namespace BeyondEarth.Core
{
    /// <summary>
    /// Persistent audio and graphics settings manager for Windows PC and Android.
    /// </summary>
    public static class SettingsManager
    {
        private const string KeyMasterVolume = "BEP.Audio.Master";
        private const string KeyMusicVolume = "BEP.Audio.Music";
        private const string KeySfxVolume = "BEP.Audio.Sfx";
        private const string KeyQualityIndex = "BEP.Graphics.Quality";
        private const string KeyFullscreen = "BEP.Graphics.Fullscreen";
        private const string KeyResolutionIndex = "BEP.Graphics.Resolution";

        public static event Action OnSettingsChanged;

        public static float MasterVolume { get; private set; } = 0.85f;
        public static float MusicVolume { get; private set; } = 0.75f;
        public static float SfxVolume { get; private set; } = 0.85f;
        public static int QualityIndex { get; private set; }
        public static bool IsFullscreen { get; private set; } = true;
        public static int ResolutionIndex { get; private set; } = -1;

        public static bool SupportsResolutionAndFullscreen => !Application.isMobilePlatform;

        public static void Initialize()
        {
            MasterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyMasterVolume, 0.85f));
            MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyMusicVolume, 0.75f));
            SfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeySfxVolume, 0.85f));

            int maxQuality = Mathf.Max(0, QualitySettings.names.Length - 1);
            int defaultQuality = QualitySettings.GetQualityLevel();
            QualityIndex = Mathf.Clamp(PlayerPrefs.GetInt(KeyQualityIndex, defaultQuality), 0, maxQuality);

            IsFullscreen = PlayerPrefs.GetInt(KeyFullscreen, Screen.fullScreen ? 1 : 0) == 1;
            ResolutionIndex = PlayerPrefs.GetInt(KeyResolutionIndex, GetCurrentResolutionIndex());

            ApplyAll();
        }

        public static void SetMasterVolume(float value)
        {
            MasterVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(KeyMasterVolume, MasterVolume);
            ApplyAudio();
            OnSettingsChanged?.Invoke();
        }

        public static void SetMusicVolume(float value)
        {
            MusicVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(KeyMusicVolume, MusicVolume);
            OnSettingsChanged?.Invoke();
        }

        public static void SetSfxVolume(float value)
        {
            SfxVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(KeySfxVolume, SfxVolume);
            OnSettingsChanged?.Invoke();
        }

        public static void SetQualityIndex(int index)
        {
            int maxQuality = Mathf.Max(0, QualitySettings.names.Length - 1);
            QualityIndex = Mathf.Clamp(index, 0, maxQuality);
            PlayerPrefs.SetInt(KeyQualityIndex, QualityIndex);
            QualitySettings.SetQualityLevel(QualityIndex, true);
            OnSettingsChanged?.Invoke();
        }

        public static void SetFullscreen(bool fullscreen)
        {
            if (!SupportsResolutionAndFullscreen)
                return;

            IsFullscreen = fullscreen;
            PlayerPrefs.SetInt(KeyFullscreen, IsFullscreen ? 1 : 0);
            Screen.fullScreen = IsFullscreen;
            OnSettingsChanged?.Invoke();
        }

        public static void SetResolutionIndex(int index)
        {
            if (!SupportsResolutionAndFullscreen)
                return;

            Resolution[] resolutions = Screen.resolutions;
            if (resolutions == null || resolutions.Length == 0)
                return;

            ResolutionIndex = Mathf.Clamp(index, 0, resolutions.Length - 1);
            PlayerPrefs.SetInt(KeyResolutionIndex, ResolutionIndex);

            Resolution res = resolutions[ResolutionIndex];
            Screen.SetResolution(res.width, res.height, IsFullscreen);
            OnSettingsChanged?.Invoke();
        }

        public static void Save()
        {
            PlayerPrefs.Save();
        }

        public static void ApplyAll()
        {
            ApplyAudio();

            if (QualitySettings.names.Length > 0)
                QualitySettings.SetQualityLevel(QualityIndex, true);

            if (SupportsResolutionAndFullscreen)
            {
                Screen.fullScreen = IsFullscreen;
                Resolution[] resolutions = Screen.resolutions;
                if (resolutions != null && ResolutionIndex >= 0 && ResolutionIndex < resolutions.Length)
                {
                    Resolution res = resolutions[ResolutionIndex];
                    Screen.SetResolution(res.width, res.height, IsFullscreen);
                }
            }
        }

        private static void ApplyAudio()
        {
            AudioListener.volume = MasterVolume;
        }

        private static int GetCurrentResolutionIndex()
        {
            Resolution[] resolutions = Screen.resolutions;
            if (resolutions == null || resolutions.Length == 0)
                return 0;

            for (int i = 0; i < resolutions.Length; i++)
            {
                if (resolutions[i].width == Screen.currentResolution.width &&
                    resolutions[i].height == Screen.currentResolution.height)
                {
                    return i;
                }
            }

            return resolutions.Length - 1;
        }
    }
}
