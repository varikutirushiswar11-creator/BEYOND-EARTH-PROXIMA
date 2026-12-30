using System.Collections.Generic;

namespace BeyondEarth.Core
{
    /// <summary>
    /// Canonical scene identifiers for BEYOND EARTH: PROXIMA.
    /// Centralizes scene names to prevent hardcoded string drift across systems.
    /// </summary>
    public enum GameSceneId
    {
        MainMenu = 0,
        SpaceshipInterior = 1,
        PlanetLanding = 2,
        ResearchCentre = 3,
        AlienCity = 4
    }

    public static class SceneRegistry
    {
        private static readonly Dictionary<GameSceneId, string> SceneNames = new Dictionary<GameSceneId, string>
        {
            { GameSceneId.MainMenu, "MainMenu" },
            { GameSceneId.SpaceshipInterior, "SpaceshipInterior" },
            { GameSceneId.PlanetLanding, "PlanetLanding" },
            { GameSceneId.ResearchCentre, "ResearchCentre" },
            { GameSceneId.AlienCity, "AlienCity" }
        };

        public static string GetSceneName(GameSceneId sceneId)
        {
            return SceneNames.TryGetValue(sceneId, out string name) ? name : "MainMenu";
        }
    }
}
