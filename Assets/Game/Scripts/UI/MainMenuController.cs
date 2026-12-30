using System.Collections;
using BeyondEarth.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BeyondEarth.UI
{
    /// <summary>
    /// Controls the Main Menu experience for BEYOND EARTH: PROXIMA.
    /// Supports PC (mouse/keyboard) and Android (touch) with lightweight panel transitions.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private CanvasGroup _mainMenuPanel;
        [SerializeField] private CanvasGroup _settingsPanel;
        [SerializeField] private CanvasGroup _creditsPanel;
        [SerializeField] private CanvasGroup _fadeOverlay;

        [Header("Main Buttons")]
        [SerializeField] private Button _newGameButton;
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _creditsButton;
        [SerializeField] private Button _exitButton;

        [Header("Sub-Panel References")]
        [SerializeField] private SettingsPanelUI _settingsPanelUI;
        [SerializeField] private Button _creditsBackButton;

        [Header("Transition")]
        [SerializeField] private float _fadeDuration = 0.35f;

        private bool _isTransitioning;

        private void Awake()
        {
            SettingsManager.Initialize();
            SceneLoader.EnsureInstance();
        }

        private void Start()
        {
            BindButtons();
            RefreshContinueState();
            ShowPanel(_mainMenuPanel, _newGameButton != null ? _newGameButton.gameObject : null);

            if (_fadeOverlay != null)
            {
                _fadeOverlay.alpha = 0f;
                _fadeOverlay.blocksRaycasts = false;
            }
        }

        private void OnDestroy()
        {
            if (_newGameButton != null) _newGameButton.onClick.RemoveListener(OnNewGameClicked);
            if (_continueButton != null) _continueButton.onClick.RemoveListener(OnContinueClicked);
            if (_settingsButton != null) _settingsButton.onClick.RemoveListener(OnSettingsClicked);
            if (_creditsButton != null) _creditsButton.onClick.RemoveListener(OnCreditsClicked);
            if (_exitButton != null) _exitButton.onClick.RemoveListener(OnExitClicked);
            if (_creditsBackButton != null) _creditsBackButton.onClick.RemoveListener(OnBackToMainClicked);

            if (_settingsPanelUI != null && _settingsPanelUI.BackButton != null)
                _settingsPanelUI.BackButton.onClick.RemoveListener(OnBackToMainClicked);
        }

        private void BindButtons()
        {
            if (_newGameButton != null) _newGameButton.onClick.AddListener(OnNewGameClicked);
            if (_continueButton != null) _continueButton.onClick.AddListener(OnContinueClicked);
            if (_settingsButton != null) _settingsButton.onClick.AddListener(OnSettingsClicked);
            if (_creditsButton != null) _creditsButton.onClick.AddListener(OnCreditsClicked);
            if (_exitButton != null) _exitButton.onClick.AddListener(OnExitClicked);
            if (_creditsBackButton != null) _creditsBackButton.onClick.AddListener(OnBackToMainClicked);

            if (_settingsPanelUI != null && _settingsPanelUI.BackButton != null)
                _settingsPanelUI.BackButton.onClick.AddListener(OnBackToMainClicked);
        }

        private void RefreshContinueState()
        {
            if (_continueButton == null)
                return;

            bool hasSave = SaveSystem.HasValidSave();
            _continueButton.interactable = hasSave;
        }

        public void OnNewGameClicked()
        {
            if (_isTransitioning)
                return;

            SaveSystem.CreateNewGameSave(GameSceneId.SpaceshipInterior);
            StartCoroutine(FadeAndLoadRoutine(SceneRegistry.GetSceneName(GameSceneId.SpaceshipInterior)));
        }

        public void OnContinueClicked()
        {
            if (_isTransitioning || !SaveSystem.HasValidSave())
                return;

            SaveData save = SaveSystem.Load();
            string targetScene = save != null && !string.IsNullOrEmpty(save.sceneName)
                ? save.sceneName
                : SceneRegistry.GetSceneName(GameSceneId.SpaceshipInterior);

            StartCoroutine(FadeAndLoadRoutine(targetScene));
        }

        public void OnSettingsClicked()
        {
            if (_isTransitioning)
                return;

            GameObject focusTarget = _settingsPanelUI != null && _settingsPanelUI.BackButton != null
                ? _settingsPanelUI.BackButton.gameObject
                : null;
            ShowPanel(_settingsPanel, focusTarget);
        }

        public void OnCreditsClicked()
        {
            if (_isTransitioning)
                return;

            ShowPanel(_creditsPanel, _creditsBackButton != null ? _creditsBackButton.gameObject : null);
        }

        public void OnBackToMainClicked()
        {
            if (_isTransitioning)
                return;

            ShowPanel(_mainMenuPanel, _newGameButton != null ? _newGameButton.gameObject : null);
        }

        public void OnExitClicked()
        {
            if (_isTransitioning)
                return;

#if UNITY_EDITOR
            Debug.Log("[MainMenuController] Exit Game pressed (stopping Play Mode in Unity Editor).");
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void ShowPanel(CanvasGroup target, GameObject defaultSelected)
        {
            SetPanelActive(_mainMenuPanel, target == _mainMenuPanel);
            SetPanelActive(_settingsPanel, target == _settingsPanel);
            SetPanelActive(_creditsPanel, target == _creditsPanel);

            if (defaultSelected != null && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(defaultSelected);
        }

        private static void SetPanelActive(CanvasGroup group, bool active)
        {
            if (group == null)
                return;

            group.gameObject.SetActive(active);
            group.alpha = active ? 1f : 0f;
            group.interactable = active;
            group.blocksRaycasts = active;
        }

        private IEnumerator FadeAndLoadRoutine(string sceneName)
        {
            _isTransitioning = true;

            if (_fadeOverlay != null)
            {
                _fadeOverlay.blocksRaycasts = true;
                float elapsed = 0f;
                while (elapsed < _fadeDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    _fadeOverlay.alpha = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, _fadeDuration));
                    yield return null;
                }
                _fadeOverlay.alpha = 1f;
            }

            SceneLoader.EnsureInstance().LoadScene(sceneName);
        }
    }
}
