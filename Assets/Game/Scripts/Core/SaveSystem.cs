using System;
using UnityEngine;

namespace BeyondEarth.Core
{
    /// <summary>
    /// Lightweight save metadata for STEP 02 Main Menu Continue/New Game flow.
    /// Designed to be extended in later steps with survival, inventory, and co-op state.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        public string sceneName;
        public string savedAtUtc;
        public int formatVersion = 1;
    }

    public static class SaveSystem
    {
        private const string SaveKey = "BeyondEarthProxima.SaveData";

        public static bool HasValidSave()
        {
            if (!PlayerPrefs.HasKey(SaveKey))
                return false;

            SaveData data = Load();
            return data != null && !string.IsNullOrEmpty(data.sceneName);
        }

        public static SaveData Load()
        {
            string json = PlayerPrefs.GetString(SaveKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
                return null;

            try
            {
                return JsonUtility.FromJson<SaveData>(json);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Failed to parse save data: {ex.Message}");
                return null;
            }
        }

        public static void CreateNewGameSave(GameSceneId startingScene = GameSceneId.SpaceshipInterior)
        {
            SaveData data = new SaveData
            {
                sceneName = SceneRegistry.GetSceneName(startingScene),
                savedAtUtc = DateTime.UtcNow.ToString("o"),
                formatVersion = 1
            };

            Save(data);
        }

        public static void Save(SaveData data)
        {
            if (data == null)
                return;

            string json = JsonUtility.ToJson(data);
            PlayerPrefs.SetString(SaveKey, json);
            PlayerPrefs.Save();
        }

        public static void ClearSave()
        {
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
        }
    }
}
