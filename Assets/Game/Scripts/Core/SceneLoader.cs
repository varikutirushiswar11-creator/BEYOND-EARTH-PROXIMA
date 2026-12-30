using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BeyondEarth.Core
{
    /// <summary>
    /// Single authoritative scene-loading service for BEYOND EARTH: PROXIMA.
    /// Avoids duplicate scene-loading systems across menus and gameplay.
    /// </summary>
    public class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }

        public event Action<string> OnSceneLoadStarted;
        public event Action<float> OnSceneLoadProgress;
        public event Action<string> OnSceneLoadCompleted;

        private bool _isLoading;

        public bool IsLoading => _isLoading;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            SettingsManager.Initialize();
            EnsureInstance();
        }

        public static SceneLoader EnsureInstance()
        {
            if (Instance != null)
                return Instance;

            GameObject go = new GameObject("[SceneLoader]");
            Instance = go.AddComponent<SceneLoader>();
            DontDestroyOnLoad(go);
            return Instance;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void LoadScene(GameSceneId sceneId)
        {
            LoadScene(SceneRegistry.GetSceneName(sceneId));
        }

        public void LoadScene(string sceneName)
        {
            if (_isLoading)
                return;

            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Debug.LogError("[SceneLoader] Cannot load an empty scene name.");
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"[SceneLoader] Scene '{sceneName}' is not in Build Settings / Build Profiles.");
                return;
            }

            StartCoroutine(LoadSceneRoutine(sceneName));
        }

        private IEnumerator LoadSceneRoutine(string sceneName)
        {
            _isLoading = true;
            OnSceneLoadStarted?.Invoke(sceneName);

            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            if (op == null)
            {
                _isLoading = false;
                yield break;
            }

            while (!op.isDone)
            {
                OnSceneLoadProgress?.Invoke(Mathf.Clamp01(op.progress / 0.9f));
                yield return null;
            }

            OnSceneLoadProgress?.Invoke(1f);
            _isLoading = false;
            OnSceneLoadCompleted?.Invoke(sceneName);
        }
    }
}
