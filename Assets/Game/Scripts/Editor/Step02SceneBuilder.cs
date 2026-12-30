using System;
using System.Collections.Generic;
using System.IO;
using BeyondEarth.Audio;
using BeyondEarth.Spaceship;
using BeyondEarth.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BeyondEarth.Editor
{
    /// <summary>
    /// STEP 02 builder that generates URP materials, reusable spaceship prefabs,
    /// SpaceshipInterior.unity, MainMenu.unity, and updates Build Settings.
    /// </summary>
    public static class Step02SceneBuilder
    {
        private const string MaterialsRoot = "Assets/Game/Materials/Spaceship";
        private const string PrefabsRoot = "Assets/Game/Prefabs/Spaceship";
        private const string ScenesRoot = "Assets/Game/Scenes";

        private class MaterialSet
        {
            public Material HullDarkMetal;
            public Material HullTrimSlate;
            public Material DeckFloorPlate;
            public Material ConsoleChassis;
            public Material GlassViewport;
            public Material EmissiveCyan;
            public Material EmissiveAmber;
            public Material EmissiveCeiling;
            public Material SpaceExoplanet;
            public Material SpaceRedDwarf;
            public Material SpaceSkybox;
        }

        private class PrefabSet
        {
            public GameObject CommandConsole;
            public GameObject PilotSeat;
            public GameObject BulkheadDoor;
            public GameObject EquipmentRack;
            public GameObject SpaceVista;
        }

        [MenuItem("BeyondEarth/STEP 02/Build MainMenu and SpaceshipInterior")]
        public static void BuildAllMenu()
        {
            BuildAllInternal();
        }

        public static void BuildAllFromBatch()
        {
            BuildAllInternal();
            AssetDatabase.SaveAssets();
        }

        private static void BuildAllInternal()
        {
            EnsureFolder(MaterialsRoot);
            EnsureFolder(PrefabsRoot);
            EnsureFolder(ScenesRoot);

            MaterialSet mats = CreateMaterials();
            PrefabSet prefabs = CreatePrefabs(mats);

            string spaceshipScenePath = $"{ScenesRoot}/SpaceshipInterior.unity";
            string mainMenuScenePath = $"{ScenesRoot}/MainMenu.unity";

            BuildSpaceshipInteriorScene(spaceshipScenePath, mats, prefabs);
            BuildMainMenuScene(mainMenuScenePath, mats, prefabs);

            UpdateBuildSettings(mainMenuScenePath, spaceshipScenePath);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Step02SceneBuilder] STEP 02 MainMenu & SpaceshipInterior build completed.");
        }

        private static MaterialSet CreateMaterials()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null)
                throw new InvalidOperationException("Universal Render Pipeline/Lit shader not found. Verify URP is installed.");

            var set = new MaterialSet
            {
                HullDarkMetal = CreateOrUpdateLitMat("M_HullDarkMetal", urpLit, new Color(0.11f, 0.13f, 0.16f), 0.82f, 0.48f),
                HullTrimSlate = CreateOrUpdateLitMat("M_HullTrimSlate", urpLit, new Color(0.20f, 0.24f, 0.29f), 0.68f, 0.42f),
                DeckFloorPlate = CreateOrUpdateLitMat("M_DeckFloorPlate", urpLit, new Color(0.08f, 0.09f, 0.11f), 0.55f, 0.35f),
                ConsoleChassis = CreateOrUpdateLitMat("M_ConsoleChassis", urpLit, new Color(0.06f, 0.07f, 0.09f), 0.40f, 0.58f),
                GlassViewport = CreateGlassMat("M_GlassViewport", urpLit),
                EmissiveCyan = CreateEmissiveMat("M_EmissiveCyanDisplay", urpLit, new Color(0.04f, 0.15f, 0.22f), new Color(0.12f, 0.72f, 1.0f) * 1.45f),
                EmissiveAmber = CreateEmissiveMat("M_EmissiveAmberAccent", urpLit, new Color(0.20f, 0.09f, 0.02f), new Color(1.0f, 0.45f, 0.08f) * 1.6f),
                EmissiveCeiling = CreateEmissiveMat("M_EmissiveCeilingStrip", urpLit, new Color(0.14f, 0.20f, 0.28f), new Color(0.55f, 0.78f, 1.0f) * 1.35f),
                SpaceExoplanet = CreateOrUpdateLitMat("M_SpaceExoplanet", urpLit, new Color(0.26f, 0.18f, 0.16f), 0.05f, 0.18f),
                SpaceRedDwarf = CreateEmissiveMat("M_SpaceRedDwarf", urpLit, new Color(0.85f, 0.22f, 0.08f), new Color(1.0f, 0.30f, 0.10f) * 2.4f),
                SpaceSkybox = CreateSpaceSkyboxMat()
            };

            return set;
        }

        private static Material CreateOrUpdateLitMat(string name, Shader shader, Color baseColor, float metallic, float smoothness)
        {
            string path = $"{MaterialsRoot}/{name}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = shader;
            }

            mat.SetColor("_BaseColor", baseColor);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateEmissiveMat(string name, Shader shader, Color baseColor, Color emissionColor)
        {
            Material mat = CreateOrUpdateLitMat(name, shader, baseColor, 0.2f, 0.65f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emissionColor);
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateGlassMat(string name, Shader shader)
        {
            Material mat = CreateOrUpdateLitMat(name, shader, new Color(0.55f, 0.78f, 0.95f, 0.12f), 0.1f, 0.94f);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateSpaceSkyboxMat()
        {
            string path = $"{MaterialsRoot}/M_SpaceSkybox.mat";
            Shader procSky = Shader.Find("Skybox/Procedural");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(procSky != null ? procSky : Shader.Find("Universal Render Pipeline/Unlit"));
                AssetDatabase.CreateAsset(mat, path);
            }

            if (procSky != null && mat.shader == procSky)
            {
                mat.SetFloat("_SunSize", 0.015f);
                mat.SetFloat("_AtmosphereThickness", 0.08f);
                mat.SetColor("_SkyTint", new Color(0.01f, 0.015f, 0.03f));
                mat.SetColor("_GroundColor", new Color(0.005f, 0.008f, 0.015f));
                mat.SetFloat("_Exposure", 0.35f);
            }

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static PrefabSet CreatePrefabs(MaterialSet mats)
        {
            return new PrefabSet
            {
                CommandConsole = BuildCommandConsolePrefab(mats),
                PilotSeat = BuildPilotSeatPrefab(mats),
                BulkheadDoor = BuildBulkheadDoorPrefab(mats),
                EquipmentRack = BuildEquipmentRackPrefab(mats),
                SpaceVista = BuildSpaceVistaPrefab(mats)
            };
        }

        private static GameObject BuildCommandConsolePrefab(MaterialSet mats)
        {
            GameObject root = new GameObject("PF_CommandConsole");

            CreatePart("BasePedestal", PrimitiveType.Cube, root.transform, new Vector3(0f, 0.42f, 0f), new Vector3(1.8f, 0.84f, 0.72f), Vector3.zero, mats.ConsoleChassis);
            CreatePart("LowerTrim", PrimitiveType.Cube, root.transform, new Vector3(0f, 0.06f, 0f), new Vector3(1.92f, 0.12f, 0.84f), Vector3.zero, mats.HullTrimSlate);
            CreatePart("DeckSurface", PrimitiveType.Cube, root.transform, new Vector3(0f, 0.88f, -0.05f), new Vector3(1.95f, 0.10f, 0.88f), new Vector3(14f, 0f, 0f), mats.HullDarkMetal);
            CreatePart("MainScreenFrame", PrimitiveType.Cube, root.transform, new Vector3(0f, 1.18f, 0.24f), new Vector3(1.58f, 0.56f, 0.06f), new Vector3(-20f, 0f, 0f), mats.HullTrimSlate);
            CreatePart("MainScreenDisplay", PrimitiveType.Quad, root.transform, new Vector3(0f, 1.18f, 0.205f), new Vector3(1.46f, 0.46f, 1f), new Vector3(-20f, 180f, 0f), mats.EmissiveCyan);
            CreatePart("TouchKeypadLeft", PrimitiveType.Cube, root.transform, new Vector3(-0.48f, 0.94f, -0.14f), new Vector3(0.58f, 0.03f, 0.28f), new Vector3(14f, 0f, 0f), mats.EmissiveCyan);
            CreatePart("TouchKeypadRight", PrimitiveType.Cube, root.transform, new Vector3(0.48f, 0.94f, -0.14f), new Vector3(0.58f, 0.03f, 0.28f), new Vector3(14f, 0f, 0f), mats.EmissiveAmber);
            CreatePart("AmberAccentBar", PrimitiveType.Cube, root.transform, new Vector3(0f, 0.80f, -0.37f), new Vector3(1.60f, 0.035f, 0.03f), Vector3.zero, mats.EmissiveAmber);

            return SaveAsPrefab(root, $"{PrefabsRoot}/PF_CommandConsole.prefab");
        }

        private static GameObject BuildPilotSeatPrefab(MaterialSet mats)
        {
            GameObject root = new GameObject("PF_PilotSeat");

            CreatePart("Pedestal", PrimitiveType.Cylinder, root.transform, new Vector3(0f, 0.22f, 0f), new Vector3(0.32f, 0.22f, 0.32f), Vector3.zero, mats.HullTrimSlate);
            CreatePart("SeatCushion", PrimitiveType.Cube, root.transform, new Vector3(0f, 0.48f, 0.02f), new Vector3(0.62f, 0.12f, 0.58f), Vector3.zero, mats.ConsoleChassis);
            CreatePart("Backrest", PrimitiveType.Cube, root.transform, new Vector3(0f, 0.92f, -0.24f), new Vector3(0.56f, 0.82f, 0.12f), new Vector3(-10f, 0f, 0f), mats.ConsoleChassis);
            CreatePart("Headrest", PrimitiveType.Cube, root.transform, new Vector3(0f, 1.42f, -0.30f), new Vector3(0.36f, 0.24f, 0.10f), new Vector3(-6f, 0f, 0f), mats.HullTrimSlate);
            CreatePart("ArmrestLeft", PrimitiveType.Cube, root.transform, new Vector3(-0.34f, 0.66f, 0.04f), new Vector3(0.08f, 0.08f, 0.46f), Vector3.zero, mats.HullTrimSlate);
            CreatePart("ArmrestRight", PrimitiveType.Cube, root.transform, new Vector3(0.34f, 0.66f, 0.04f), new Vector3(0.08f, 0.08f, 0.46f), Vector3.zero, mats.HullTrimSlate);

            return SaveAsPrefab(root, $"{PrefabsRoot}/PF_PilotSeat.prefab");
        }

        private static GameObject BuildBulkheadDoorPrefab(MaterialSet mats)
        {
            GameObject root = new GameObject("PF_BulkheadDoor");

            CreatePart("FrameLeft", PrimitiveType.Cube, root.transform, new Vector3(-1.35f, 1.6f, 0f), new Vector3(0.35f, 3.2f, 0.48f), Vector3.zero, mats.HullTrimSlate);
            CreatePart("FrameRight", PrimitiveType.Cube, root.transform, new Vector3(1.35f, 1.6f, 0f), new Vector3(0.35f, 3.2f, 0.48f), Vector3.zero, mats.HullTrimSlate);
            CreatePart("FrameHeader", PrimitiveType.Cube, root.transform, new Vector3(0f, 3.05f, 0f), new Vector3(3.05f, 0.38f, 0.48f), Vector3.zero, mats.HullTrimSlate);
            CreatePart("DoorLeafLeft", PrimitiveType.Cube, root.transform, new Vector3(-0.58f, 1.45f, 0f), new Vector3(1.14f, 2.85f, 0.18f), Vector3.zero, mats.HullDarkMetal);
            CreatePart("DoorLeafRight", PrimitiveType.Cube, root.transform, new Vector3(0.58f, 1.45f, 0f), new Vector3(1.14f, 2.85f, 0.18f), Vector3.zero, mats.HullDarkMetal);
            CreatePart("DoorSeamLight", PrimitiveType.Cube, root.transform, new Vector3(0f, 1.45f, 0.10f), new Vector3(0.04f, 2.5f, 0.02f), Vector3.zero, mats.EmissiveAmber);
            CreatePart("HeaderBeacon", PrimitiveType.Cube, root.transform, new Vector3(0f, 3.05f, 0.25f), new Vector3(0.65f, 0.08f, 0.03f), Vector3.zero, mats.EmissiveCyan);

            return SaveAsPrefab(root, $"{PrefabsRoot}/PF_BulkheadDoor.prefab");
        }

        private static GameObject BuildEquipmentRackPrefab(MaterialSet mats)
        {
            GameObject root = new GameObject("PF_EquipmentRack");

            CreatePart("CabinetBody", PrimitiveType.Cube, root.transform, new Vector3(0f, 1.25f, 0f), new Vector3(1.35f, 2.5f, 0.55f), Vector3.zero, mats.HullDarkMetal);
            CreatePart("TrimTop", PrimitiveType.Cube, root.transform, new Vector3(0f, 2.52f, 0.02f), new Vector3(1.42f, 0.12f, 0.62f), Vector3.zero, mats.HullTrimSlate);
            CreatePart("DisplayBayUpper", PrimitiveType.Cube, root.transform, new Vector3(0f, 1.82f, 0.28f), new Vector3(1.05f, 0.52f, 0.03f), Vector3.zero, mats.EmissiveCyan);
            CreatePart("ModuleDrawer1", PrimitiveType.Cube, root.transform, new Vector3(0f, 1.05f, 0.28f), new Vector3(1.05f, 0.32f, 0.04f), Vector3.zero, mats.ConsoleChassis);
            CreatePart("ModuleDrawer2", PrimitiveType.Cube, root.transform, new Vector3(0f, 0.58f, 0.28f), new Vector3(1.05f, 0.32f, 0.04f), Vector3.zero, mats.ConsoleChassis);
            CreatePart("StatusStrip", PrimitiveType.Cube, root.transform, new Vector3(0.56f, 1.25f, 0.29f), new Vector3(0.04f, 1.9f, 0.02f), Vector3.zero, mats.EmissiveAmber);

            return SaveAsPrefab(root, $"{PrefabsRoot}/PF_EquipmentRack.prefab");
        }

        private static GameObject BuildSpaceVistaPrefab(MaterialSet mats)
        {
            GameObject root = new GameObject("PF_SpaceVista");

            // Starfield particles
            GameObject starsGo = new GameObject("StarfieldParticles");
            starsGo.transform.SetParent(root.transform, false);
            starsGo.transform.localPosition = new Vector3(0f, 2f, 80f);
            starsGo.AddComponent<StarfieldBackdrop>();

            ParticleSystem ps = starsGo.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.playOnAwake = true;
            main.maxParticles = 600;
            main.startLifetime = 9999f;
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.25f, 0.85f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.75f, 0.86f, 1f), new Color(1f, 0.88f, 0.72f));
            main.simulationSpace = ParticleSystemSimulationSpace.Local;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 600) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 120f;

            ParticleSystemRenderer psRenderer = starsGo.GetComponent<ParticleSystemRenderer>();
            Shader particleShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (particleShader != null)
            {
                Material starMat = new Material(particleShader);
                starMat.SetColor("_BaseColor", Color.white);
                string starMatPath = $"{MaterialsRoot}/M_StarParticle.mat";
                AssetDatabase.CreateAsset(starMat, starMatPath);
                psRenderer.sharedMaterial = starMat;
            }

            // Distant exoplanet silhouette / limb-lit world
            GameObject planet = CreatePart("DistantExoplanet", PrimitiveType.Sphere, root.transform, new Vector3(26f, 6f, 95f), new Vector3(36f, 36f, 36f), new Vector3(12f, -30f, 0f), mats.SpaceExoplanet);
            RemoveCollider(planet);

            // Distant red dwarf star
            GameObject redDwarf = CreatePart("DistantRedDwarf", PrimitiveType.Sphere, root.transform, new Vector3(-28f, 14f, 115f), new Vector3(7.5f, 7.5f, 7.5f), Vector3.zero, mats.SpaceRedDwarf);
            RemoveCollider(redDwarf);

            return SaveAsPrefab(root, $"{PrefabsRoot}/PF_SpaceVista.prefab");
        }

        private static void BuildSpaceshipInteriorScene(string scenePath, MaterialSet mats, PrefabSet prefabs)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = mats.SpaceSkybox;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.08f, 0.14f, 0.24f);
            RenderSettings.fog = false;

            BuildSharedBridgeEnvironment(mats, prefabs);

            // Player Spawn Location (for STEP 05 first-person controller)
            GameObject spawnGo = new GameObject("PlayerSpawn");
            spawnGo.transform.position = new Vector3(0f, 0f, -4.6f);
            spawnGo.transform.rotation = Quaternion.identity;
            spawnGo.AddComponent<PlayerSpawnPoint>();

            // Preview camera aligned at eye height from PlayerSpawn
            GameObject camGo = new GameObject("BridgePreviewCamera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 1.72f, -4.6f);
            camGo.transform.rotation = Quaternion.Euler(4f, 0f, 0f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.fieldOfView = 62f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 500f;
            camGo.AddComponent<AudioListener>();

            // Ambient Audio
            GameObject audioGo = new GameObject("[AmbientAudio]");
            AudioSource musicSrc = audioGo.AddComponent<AudioSource>();
            musicSrc.loop = true;
            musicSrc.playOnAwake = false;
            audioGo.AddComponent<AmbientAudioController>();

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void BuildMainMenuScene(string scenePath, MaterialSet mats, PrefabSet prefabs)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = mats.SpaceSkybox;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.08f, 0.14f, 0.24f);
            RenderSettings.fog = false;

            BuildSharedBridgeEnvironment(mats, prefabs);

            // Cinematic Menu Camera overlooking the bridge and observation vista
            GameObject camGo = new GameObject("MainMenuCamera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(3.4f, 2.35f, -3.6f);
            camGo.transform.rotation = Quaternion.Euler(7f, -18f, 0f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.fieldOfView = 55f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 500f;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<MenuCameraRig>();

            // EventSystem (InputSystemUIInputModule)
            GameObject eventGo = new GameObject("EventSystem");
            eventGo.AddComponent<EventSystem>();
            eventGo.AddComponent<InputSystemUIInputModule>();

            // Main Menu UI Canvas
            BuildMainMenuCanvas();

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void BuildSharedBridgeEnvironment(MaterialSet mats, PrefabSet prefabs)
        {
            GameObject envRoot = new GameObject("[SpaceshipBridge]");

            // Space vista outside observation window
            GameObject vista = (GameObject)PrefabUtility.InstantiatePrefab(prefabs.SpaceVista);
            vista.transform.SetParent(envRoot.transform, false);

            // A. Deck & Command Dais
            GameObject deck = new GameObject("DeckAndDais");
            deck.transform.SetParent(envRoot.transform, false);
            CreatePart("MainBridgeFloor", PrimitiveType.Cube, deck.transform, new Vector3(0f, -0.1f, 0f), new Vector3(13f, 0.2f, 16f), Vector3.zero, mats.DeckFloorPlate);
            CreatePart("CommandDaisStep1", PrimitiveType.Cube, deck.transform, new Vector3(0f, 0.08f, 1.5f), new Vector3(7.6f, 0.16f, 6.2f), Vector3.zero, mats.HullTrimSlate);
            CreatePart("CommandDaisStep2", PrimitiveType.Cube, deck.transform, new Vector3(0f, 0.20f, 3.0f), new Vector3(4.8f, 0.12f, 3.2f), Vector3.zero, mats.HullDarkMetal);
            CreatePart("CorridorFloor", PrimitiveType.Cube, deck.transform, new Vector3(0f, -0.1f, -11f), new Vector3(4.2f, 0.2f, 7.5f), Vector3.zero, mats.DeckFloorPlate);

            // B. Observation Window & Forward Bulkhead
            GameObject obs = new GameObject("ObservationArea");
            obs.transform.SetParent(envRoot.transform, false);
            CreatePart("LowerWindowSill", PrimitiveType.Cube, obs.transform, new Vector3(0f, 0.6f, 7.6f), new Vector3(12.6f, 1.2f, 0.6f), Vector3.zero, mats.HullDarkMetal);
            CreatePart("UpperWindowHeader", PrimitiveType.Cube, obs.transform, new Vector3(0f, 4.7f, 7.4f), new Vector3(12.8f, 0.8f, 0.7f), new Vector3(-12f, 0f, 0f), mats.HullDarkMetal);
            CreatePart("MullionCenterLeft", PrimitiveType.Cube, obs.transform, new Vector3(-2.4f, 2.75f, 7.5f), new Vector3(0.24f, 3.6f, 0.36f), new Vector3(-8f, 0f, 0f), mats.HullTrimSlate);
            CreatePart("MullionCenterRight", PrimitiveType.Cube, obs.transform, new Vector3(2.4f, 2.75f, 7.5f), new Vector3(0.24f, 3.6f, 0.36f), new Vector3(-8f, 0f, 0f), mats.HullTrimSlate);
            CreatePart("WindowGlass", PrimitiveType.Cube, obs.transform, new Vector3(0f, 2.75f, 7.55f), new Vector3(11.6f, 3.3f, 0.05f), new Vector3(-8f, 0f, 0f), mats.GlassViewport);

            // C. Side Walls, Hull Ribs, Ceiling & Aft Corridor
            GameObject shell = new GameObject("HullAndCorridor");
            shell.transform.SetParent(envRoot.transform, false);
            CreatePart("PortWall", PrimitiveType.Cube, shell.transform, new Vector3(-6.2f, 2.4f, 0f), new Vector3(0.4f, 4.8f, 15.6f), Vector3.zero, mats.HullDarkMetal);
            CreatePart("StarboardWall", PrimitiveType.Cube, shell.transform, new Vector3(6.2f, 2.4f, 0f), new Vector3(0.4f, 4.8f, 15.6f), Vector3.zero, mats.HullDarkMetal);
            CreatePart("CeilingMain", PrimitiveType.Cube, shell.transform, new Vector3(0f, 4.85f, -0.4f), new Vector3(12.8f, 0.3f, 15.2f), Vector3.zero, mats.HullDarkMetal);

            // Corridor walls & aft bulkhead
            CreatePart("CorridorWallLeft", PrimitiveType.Cube, shell.transform, new Vector3(-2.1f, 2.0f, -11.0f), new Vector3(0.3f, 4.0f, 7.4f), Vector3.zero, mats.HullDarkMetal);
            CreatePart("CorridorWallRight", PrimitiveType.Cube, shell.transform, new Vector3(2.1f, 2.0f, -11.0f), new Vector3(0.3f, 4.0f, 7.4f), Vector3.zero, mats.HullDarkMetal);
            CreatePart("CorridorCeiling", PrimitiveType.Cube, shell.transform, new Vector3(0f, 3.9f, -11.0f), new Vector3(4.5f, 0.25f, 7.4f), Vector3.zero, mats.HullDarkMetal);
            CreatePart("AftWallLeft", PrimitiveType.Cube, shell.transform, new Vector3(-4.1f, 2.4f, -7.6f), new Vector3(4.4f, 4.8f, 0.4f), Vector3.zero, mats.HullDarkMetal);
            CreatePart("AftWallRight", PrimitiveType.Cube, shell.transform, new Vector3(4.1f, 2.4f, -7.6f), new Vector3(4.4f, 4.8f, 0.4f), Vector3.zero, mats.HullDarkMetal);

            // Structural ribs + ceiling light strips
            for (int i = -1; i <= 2; i++)
            {
                float z = i * 2.4f;
                CreatePart($"PortRib_{i}", PrimitiveType.Cube, shell.transform, new Vector3(-5.85f, 2.4f, z), new Vector3(0.35f, 4.6f, 0.42f), new Vector3(0f, 0f, -6f), mats.HullTrimSlate);
                CreatePart($"StarboardRib_{i}", PrimitiveType.Cube, shell.transform, new Vector3(5.85f, 2.4f, z), new Vector3(0.35f, 4.6f, 0.42f), new Vector3(0f, 0f, 6f), mats.HullTrimSlate);
                CreatePart($"CeilingStrip_{i}", PrimitiveType.Cube, shell.transform, new Vector3(0f, 4.68f, z), new Vector3(5.4f, 0.06f, 0.14f), Vector3.zero, mats.EmissiveCeiling);
            }

            // D. Command Stations, Pilot Seats, Doors & Equipment
            GameObject props = new GameObject("BridgeStations");
            props.transform.SetParent(envRoot.transform, false);

            // Navigation / Central Command Console
            InstantiateAt(prefabs.CommandConsole, props.transform, "NavigationConsole_Center", new Vector3(0f, 0.26f, 3.8f), new Vector3(0f, 0f, 0f));
            // Port & Starboard Pilot Consoles
            InstantiateAt(prefabs.CommandConsole, props.transform, "PilotConsole_Port", new Vector3(-2.6f, 0.16f, 2.5f), new Vector3(0f, -18f, 0f));
            InstantiateAt(prefabs.CommandConsole, props.transform, "PilotConsole_Starboard", new Vector3(2.6f, 0.16f, 2.5f), new Vector3(0f, 18f, 0f));

            // Pilot Seats
            InstantiateAt(prefabs.PilotSeat, props.transform, "CommanderSeat", new Vector3(0f, 0.26f, 2.45f), Vector3.zero);
            InstantiateAt(prefabs.PilotSeat, props.transform, "PilotSeat_Port", new Vector3(-2.3f, 0.16f, 1.35f), new Vector3(0f, -14f, 0f));
            InstantiateAt(prefabs.PilotSeat, props.transform, "PilotSeat_Starboard", new Vector3(2.3f, 0.16f, 1.35f), new Vector3(0f, 14f, 0f));

            // Equipment Racks along walls
            InstantiateAt(prefabs.EquipmentRack, props.transform, "EquipmentStation_Port1", new Vector3(-5.55f, 0f, -1.2f), new Vector3(0f, 90f, 0f));
            InstantiateAt(prefabs.EquipmentRack, props.transform, "EquipmentStation_Port2", new Vector3(-5.55f, 0f, 1.4f), new Vector3(0f, 90f, 0f));
            InstantiateAt(prefabs.EquipmentRack, props.transform, "EquipmentStation_Starboard1", new Vector3(5.55f, 0f, -1.2f), new Vector3(0f, -90f, 0f));
            InstantiateAt(prefabs.EquipmentRack, props.transform, "EquipmentStation_Starboard2", new Vector3(5.55f, 0f, 1.4f), new Vector3(0f, -90f, 0f));

            // Aft Corridor Bulkhead Door
            InstantiateAt(prefabs.BulkheadDoor, props.transform, "AftCorridorDoor", new Vector3(0f, 0f, -14.2f), Vector3.zero);

            // E. Environmental Lighting (URP, Android-safe light count)
            GameObject lightsRoot = new GameObject("BridgeLighting");
            lightsRoot.transform.SetParent(envRoot.transform, false);

            GameObject starKeyGo = new GameObject("StarKeyDirectionalLight");
            starKeyGo.transform.SetParent(lightsRoot.transform, false);
            starKeyGo.transform.rotation = Quaternion.Euler(22f, 198f, 0f);
            Light starKey = starKeyGo.AddComponent<Light>();
            starKey.type = LightType.Directional;
            starKey.color = new Color(1.0f, 0.62f, 0.42f);
            starKey.intensity = 1.45f;
            starKey.shadows = LightShadows.Soft;

            Light blueFill1 = CreatePointLight("BridgeBlueFill_Forward", lightsRoot.transform, new Vector3(0f, 4.1f, 2.2f), new Color(0.28f, 0.58f, 1.0f), 1.6f, 12f);
            Light blueFill2 = CreatePointLight("CorridorBlueFill_Aft", lightsRoot.transform, new Vector3(0f, 3.2f, -9.5f), new Color(0.25f, 0.52f, 0.95f), 1.2f, 9f);
            Light orangeAccent1 = CreatePointLight("ConsoleOrangeAccent_Port", lightsRoot.transform, new Vector3(-3.2f, 1.8f, 2.2f), new Color(1.0f, 0.48f, 0.14f), 1.2f, 6.5f);
            Light orangeAccent2 = CreatePointLight("ConsoleOrangeAccent_Starboard", lightsRoot.transform, new Vector3(3.2f, 1.8f, 2.2f), new Color(1.0f, 0.48f, 0.14f), 1.2f, 6.5f);

            BridgeLightingController lightingCtrl = lightsRoot.AddComponent<BridgeLightingController>();
            SerializedObject so = new SerializedObject(lightingCtrl);
            SerializedProperty accentProp = so.FindProperty("_accentLights");
            accentProp.arraySize = 2;
            accentProp.GetArrayElementAtIndex(0).objectReferenceValue = orangeAccent1;
            accentProp.GetArrayElementAtIndex(1).objectReferenceValue = orangeAccent2;
            so.ApplyModifiedPropertiesWithoutUndo();
            _ = blueFill1;
            _ = blueFill2;
        }

        private static void BuildMainMenuCanvas()
        {
            GameObject canvasGo = new GameObject("MainMenuCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            MainMenuController controller = canvasGo.AddComponent<MainMenuController>();

            // Main Menu Panel
            CanvasGroup mainPanel = CreatePanel("MainMenuPanel", canvasGo.transform, Color.clear);
            CreateText("TitleBeyondEarth", mainPanel.transform, uiFont, "BEYOND EARTH", 62, FontStyle.Bold, new Color(0.88f, 0.94f, 1f), new Vector2(120f, -130f), new Vector2(760f, 76f), TextAnchor.MiddleLeft);
            CreateText("TitleProxima", mainPanel.transform, uiFont, "PROXIMA", 84, FontStyle.Bold, new Color(0.24f, 0.78f, 1f), new Vector2(120f, -205f), new Vector2(760f, 96f), TextAnchor.MiddleLeft);
            CreateText("Tagline", mainPanel.transform, uiFont, "THE FIRST CONTACT", 24, FontStyle.Normal, new Color(1f, 0.60f, 0.25f), new Vector2(124f, -278f), new Vector2(600f, 36f), TextAnchor.MiddleLeft);

            // Button Container (touch-friendly)
            GameObject btnList = new GameObject("MenuButtons");
            btnList.transform.SetParent(mainPanel.transform, false);
            RectTransform btnRect = btnList.AddComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0f, 1f);
            btnRect.anchorMax = new Vector2(0f, 1f);
            btnRect.pivot = new Vector2(0f, 1f);
            btnRect.anchoredPosition = new Vector2(120f, -380f);
            btnRect.sizeDelta = new Vector2(380f, 440f);

            VerticalLayoutGroup vlg = btnList.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 16f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            Button newGameBtn = CreateMenuButton("Btn_NewGame", btnList.transform, uiFont, "NEW GAME");
            Button continueBtn = CreateMenuButton("Btn_Continue", btnList.transform, uiFont, "CONTINUE");
            Button settingsBtn = CreateMenuButton("Btn_Settings", btnList.transform, uiFont, "SETTINGS");
            Button creditsBtn = CreateMenuButton("Btn_Credits", btnList.transform, uiFont, "CREDITS");
            Button exitBtn = CreateMenuButton("Btn_ExitGame", btnList.transform, uiFont, "EXIT GAME");

            // Settings Panel
            CanvasGroup settingsPanel = CreatePanel("SettingsPanel", canvasGo.transform, new Color(0.03f, 0.05f, 0.09f, 0.88f));
            SettingsPanelUI settingsUI = settingsPanel.gameObject.AddComponent<SettingsPanelUI>();
            CreateText("SettingsHeader", settingsPanel.transform, uiFont, "SETTINGS", 48, FontStyle.Bold, new Color(0.24f, 0.78f, 1f), new Vector2(120f, -120f), new Vector2(520f, 64f), TextAnchor.MiddleLeft);

            Slider masterSlider = CreateLabeledSlider("MasterVolume", settingsPanel.transform, uiFont, "MASTER VOLUME", new Vector2(120f, -220f));
            Slider musicSlider = CreateLabeledSlider("MusicVolume", settingsPanel.transform, uiFont, "MUSIC VOLUME", new Vector2(120f, -295f));
            Slider sfxSlider = CreateLabeledSlider("SfxVolume", settingsPanel.transform, uiFont, "SFX VOLUME", new Vector2(120f, -370f));
            Dropdown qualityDropdown = CreateLabeledDropdown("GraphicsQuality", settingsPanel.transform, uiFont, "GRAPHICS QUALITY", new Vector2(120f, -455f));
            Dropdown resolutionDropdown = CreateLabeledDropdown("Resolution", settingsPanel.transform, uiFont, "RESOLUTION", new Vector2(120f, -535f), out GameObject resRow);
            Toggle fullscreenToggle = CreateLabeledToggle("Fullscreen", settingsPanel.transform, uiFont, "FULLSCREEN", new Vector2(120f, -615f), out GameObject fsRow);
            Button settingsBackBtn = CreateMenuButton("Btn_SettingsBack", settingsPanel.transform, uiFont, "BACK", new Vector2(120f, -710f), new Vector2(260f, 64f));

            SerializedObject settingsSo = new SerializedObject(settingsUI);
            settingsSo.FindProperty("_masterSlider").objectReferenceValue = masterSlider;
            settingsSo.FindProperty("_musicSlider").objectReferenceValue = musicSlider;
            settingsSo.FindProperty("_sfxSlider").objectReferenceValue = sfxSlider;
            settingsSo.FindProperty("_qualityDropdown").objectReferenceValue = qualityDropdown;
            settingsSo.FindProperty("_resolutionDropdown").objectReferenceValue = resolutionDropdown;
            settingsSo.FindProperty("_resolutionRow").objectReferenceValue = resRow;
            settingsSo.FindProperty("_fullscreenToggle").objectReferenceValue = fullscreenToggle;
            settingsSo.FindProperty("_fullscreenRow").objectReferenceValue = fsRow;
            settingsSo.FindProperty("_backButton").objectReferenceValue = settingsBackBtn;
            settingsSo.ApplyModifiedPropertiesWithoutUndo();

            // Credits Panel
            CanvasGroup creditsPanel = CreatePanel("CreditsPanel", canvasGo.transform, new Color(0.03f, 0.05f, 0.09f, 0.88f));
            CreateText("CreditsHeader", creditsPanel.transform, uiFont, "CREDITS", 48, FontStyle.Bold, new Color(0.24f, 0.78f, 1f), new Vector2(120f, -120f), new Vector2(520f, 64f), TextAnchor.MiddleLeft);
            CreateText("CreditsTitle", creditsPanel.transform, uiFont, "BEYOND EARTH: PROXIMA\nTHE FIRST CONTACT", 40, FontStyle.Bold, Color.white, new Vector2(120f, -240f), new Vector2(800f, 120f), TextAnchor.MiddleLeft);
            CreateText("CreditsStudio", creditsPanel.transform, uiFont, "Developed by Proxima Studios", 30, FontStyle.Normal, new Color(1f, 0.60f, 0.25f), new Vector2(120f, -380f), new Vector2(700f, 50f), TextAnchor.MiddleLeft);
            Button creditsBackBtn = CreateMenuButton("Btn_CreditsBack", creditsPanel.transform, uiFont, "BACK", new Vector2(120f, -500f), new Vector2(260f, 64f));

            // Fade Overlay
            CanvasGroup fadeOverlay = CreatePanel("FadeOverlay", canvasGo.transform, Color.black);
            fadeOverlay.alpha = 0f;
            fadeOverlay.blocksRaycasts = false;
            fadeOverlay.interactable = false;

            // Wire MainMenuController
            SerializedObject ctrlSo = new SerializedObject(controller);
            ctrlSo.FindProperty("_mainMenuPanel").objectReferenceValue = mainPanel;
            ctrlSo.FindProperty("_settingsPanel").objectReferenceValue = settingsPanel;
            ctrlSo.FindProperty("_creditsPanel").objectReferenceValue = creditsPanel;
            ctrlSo.FindProperty("_fadeOverlay").objectReferenceValue = fadeOverlay;
            ctrlSo.FindProperty("_newGameButton").objectReferenceValue = newGameBtn;
            ctrlSo.FindProperty("_continueButton").objectReferenceValue = continueBtn;
            ctrlSo.FindProperty("_settingsButton").objectReferenceValue = settingsBtn;
            ctrlSo.FindProperty("_creditsButton").objectReferenceValue = creditsBtn;
            ctrlSo.FindProperty("_exitButton").objectReferenceValue = exitBtn;
            ctrlSo.FindProperty("_settingsPanelUI").objectReferenceValue = settingsUI;
            ctrlSo.FindProperty("_creditsBackButton").objectReferenceValue = creditsBackBtn;
            ctrlSo.ApplyModifiedPropertiesWithoutUndo();

            // Ambient Audio
            GameObject audioGo = new GameObject("[AmbientAudio]");
            AudioSource musicSrc = audioGo.AddComponent<AudioSource>();
            musicSrc.loop = true;
            musicSrc.playOnAwake = false;
            audioGo.AddComponent<AmbientAudioController>();
        }

        private static void UpdateBuildSettings(string mainMenuPath, string spaceshipPath)
        {
            var scenes = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(mainMenuPath, true),
                new EditorBuildSettingsScene(spaceshipPath, true)
            };
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static GameObject CreatePart(string name, PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Vector3 euler, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(euler);
            go.transform.localScale = scale;

            Renderer r = go.GetComponent<Renderer>();
            if (r != null && mat != null)
                r.sharedMaterial = mat;

            return go;
        }

        private static void RemoveCollider(GameObject go)
        {
            Collider col = go.GetComponent<Collider>();
            if (col != null)
                UnityEngine.Object.DestroyImmediate(col);
        }

        private static Light CreatePointLight(string name, Transform parent, Vector3 pos, Color color, float intensity, float range)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            Light l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.shadows = LightShadows.None;
            return l;
        }

        private static GameObject InstantiateAt(GameObject prefab, Transform parent, string name, Vector3 pos, Vector3 euler)
        {
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(euler);
            return go;
        }

        private static GameObject SaveAsPrefab(GameObject root, string path)
        {
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return saved;
        }

        private static CanvasGroup CreatePanel(string name, Transform parent, Color bgColor)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            if (bgColor.a > 0.001f)
            {
                Image img = go.AddComponent<Image>();
                img.color = bgColor;
            }

            return go.AddComponent<CanvasGroup>();
        }

        private static Text CreateText(string name, Transform parent, Font font, string text, int size, FontStyle style, Color color, Vector2 anchoredPos, Vector2 sizeDelta, TextAnchor align)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;

            Text t = go.AddComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = color;
            t.alignment = align;
            return t;
        }

        private static Button CreateMenuButton(string name, Transform parent, Font font, string label, Vector2? anchoredPos = null, Vector2? sizeDelta = null)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            if (anchoredPos.HasValue) rt.anchoredPosition = anchoredPos.Value;
            rt.sizeDelta = sizeDelta ?? new Vector2(360f, 64f);

            Image img = go.AddComponent<Image>();
            img.color = new Color(0.08f, 0.14f, 0.22f, 0.85f);

            Button btn = go.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.normalColor = new Color(0.08f, 0.14f, 0.22f, 0.85f);
            cb.highlightedColor = new Color(0.16f, 0.42f, 0.62f, 0.95f);
            cb.pressedColor = new Color(0.12f, 0.65f, 0.90f, 1f);
            cb.selectedColor = new Color(0.16f, 0.42f, 0.62f, 0.95f);
            cb.disabledColor = new Color(0.06f, 0.08f, 0.10f, 0.45f);
            btn.colors = cb;

            GameObject lblGo = new GameObject("Label");
            lblGo.transform.SetParent(go.transform, false);
            RectTransform lblRt = lblGo.AddComponent<RectTransform>();
            lblRt.anchorMin = Vector2.zero;
            lblRt.anchorMax = Vector2.one;
            lblRt.offsetMin = new Vector2(24f, 0f);
            lblRt.offsetMax = new Vector2(-16f, 0f);

            Text t = lblGo.AddComponent<Text>();
            t.font = font;
            t.text = label;
            t.fontSize = 24;
            t.fontStyle = FontStyle.Bold;
            t.color = new Color(0.90f, 0.95f, 1f);
            t.alignment = TextAnchor.MiddleLeft;

            return btn;
        }

        private static Slider CreateLabeledSlider(string name, Transform parent, Font font, string label, Vector2 anchoredPos)
        {
            GameObject row = CreateSettingsRow(name, parent, font, label, anchoredPos);

            GameObject sliderGo = new GameObject("Slider");
            sliderGo.transform.SetParent(row.transform, false);
            RectTransform sRt = sliderGo.AddComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 0.5f);
            sRt.anchorMax = new Vector2(0f, 0.5f);
            sRt.pivot = new Vector2(0f, 0.5f);
            sRt.anchoredPosition = new Vector2(300f, 0f);
            sRt.sizeDelta = new Vector2(340f, 28f);

            Image bg = sliderGo.AddComponent<Image>();
            bg.color = new Color(0.12f, 0.18f, 0.25f, 1f);

            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(sliderGo.transform, false);
            RectTransform faRt = fillArea.AddComponent<RectTransform>();
            faRt.anchorMin = Vector2.zero;
            faRt.anchorMax = Vector2.one;
            faRt.offsetMin = Vector2.zero;
            faRt.offsetMax = Vector2.zero;

            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            RectTransform fRt = fill.AddComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero;
            fRt.anchorMax = Vector2.one;
            fRt.offsetMin = Vector2.zero;
            fRt.offsetMax = Vector2.zero;
            Image fillImg = fill.AddComponent<Image>();
            fillImg.color = new Color(0.22f, 0.72f, 0.98f, 1f);

            GameObject handleArea = new GameObject("Handle Slide Area");
            handleArea.transform.SetParent(sliderGo.transform, false);
            RectTransform haRt = handleArea.AddComponent<RectTransform>();
            haRt.anchorMin = Vector2.zero;
            haRt.anchorMax = Vector2.one;
            haRt.offsetMin = Vector2.zero;
            haRt.offsetMax = Vector2.zero;

            GameObject handle = new GameObject("Handle");
            handle.transform.SetParent(handleArea.transform, false);
            RectTransform hRt = handle.AddComponent<RectTransform>();
            hRt.sizeDelta = new Vector2(24f, 36f);
            Image handleImg = handle.AddComponent<Image>();
            handleImg.color = Color.white;

            Slider slider = sliderGo.AddComponent<Slider>();
            slider.fillRect = fRt;
            slider.handleRect = hRt;
            slider.targetGraphic = handleImg;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0.8f;

            return slider;
        }

        private static Dropdown CreateLabeledDropdown(string name, Transform parent, Font font, string label, Vector2 anchoredPos)
        {
            return CreateLabeledDropdown(name, parent, font, label, anchoredPos, out _);
        }

        private static Dropdown CreateLabeledDropdown(string name, Transform parent, Font font, string label, Vector2 anchoredPos, out GameObject rowObj)
        {
            rowObj = CreateSettingsRow(name, parent, font, label, anchoredPos);

            GameObject ddGo = new GameObject("Dropdown");
            ddGo.transform.SetParent(rowObj.transform, false);
            RectTransform ddRt = ddGo.AddComponent<RectTransform>();
            ddRt.anchorMin = new Vector2(0f, 0.5f);
            ddRt.anchorMax = new Vector2(0f, 0.5f);
            ddRt.pivot = new Vector2(0f, 0.5f);
            ddRt.anchoredPosition = new Vector2(300f, 0f);
            ddRt.sizeDelta = new Vector2(340f, 44f);

            Image ddBg = ddGo.AddComponent<Image>();
            ddBg.color = new Color(0.10f, 0.16f, 0.24f, 1f);

            Dropdown dd = ddGo.AddComponent<Dropdown>();

            GameObject capGo = new GameObject("Label");
            capGo.transform.SetParent(ddGo.transform, false);
            RectTransform capRt = capGo.AddComponent<RectTransform>();
            capRt.anchorMin = Vector2.zero;
            capRt.anchorMax = Vector2.one;
            capRt.offsetMin = new Vector2(12f, 0f);
            capRt.offsetMax = new Vector2(-24f, 0f);
            Text capText = capGo.AddComponent<Text>();
            capText.font = font;
            capText.fontSize = 20;
            capText.color = Color.white;
            capText.alignment = TextAnchor.MiddleLeft;
            dd.captionText = capText;

            // Template
            GameObject template = new GameObject("Template");
            template.transform.SetParent(ddGo.transform, false);
            template.SetActive(false);
            RectTransform tRt = template.AddComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0f, 0f);
            tRt.anchorMax = new Vector2(1f, 0f);
            tRt.pivot = new Vector2(0.5f, 1f);
            tRt.sizeDelta = new Vector2(0f, 160f);
            Image tBg = template.AddComponent<Image>();
            tBg.color = new Color(0.06f, 0.10f, 0.16f, 0.98f);
            ScrollRect sr = template.AddComponent<ScrollRect>();

            GameObject viewport = new GameObject("Viewport");
            viewport.transform.SetParent(template.transform, false);
            RectTransform vpRt = viewport.AddComponent<RectTransform>();
            vpRt.anchorMin = Vector2.zero;
            vpRt.anchorMax = Vector2.one;
            vpRt.offsetMin = Vector2.zero;
            vpRt.offsetMax = Vector2.zero;
            viewport.AddComponent<Image>().color = Color.white;
            viewport.AddComponent<Mask>().showMaskGraphic = false;

            GameObject content = new GameObject("Content");
            content.transform.SetParent(viewport.transform, false);
            RectTransform cRt = content.AddComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0f, 1f);
            cRt.anchorMax = new Vector2(1f, 1f);
            cRt.pivot = new Vector2(0.5f, 1f);
            cRt.sizeDelta = new Vector2(0f, 40f);

            GameObject item = new GameObject("Item");
            item.transform.SetParent(content.transform, false);
            RectTransform iRt = item.AddComponent<RectTransform>();
            iRt.anchorMin = new Vector2(0f, 0.5f);
            iRt.anchorMax = new Vector2(1f, 0.5f);
            iRt.sizeDelta = new Vector2(0f, 38f);
            Toggle itemToggle = item.AddComponent<Toggle>();

            GameObject itemLbl = new GameObject("Item Label");
            itemLbl.transform.SetParent(item.transform, false);
            RectTransform ilRt = itemLbl.AddComponent<RectTransform>();
            ilRt.anchorMin = Vector2.zero;
            ilRt.anchorMax = Vector2.one;
            ilRt.offsetMin = new Vector2(12f, 0f);
            ilRt.offsetMax = new Vector2(-12f, 0f);
            Text ilText = itemLbl.AddComponent<Text>();
            ilText.font = font;
            ilText.fontSize = 18;
            ilText.color = Color.white;
            ilText.alignment = TextAnchor.MiddleLeft;

            sr.content = cRt;
            sr.viewport = vpRt;
            dd.template = tRt;
            dd.itemText = ilText;
            _ = itemToggle;

            return dd;
        }

        private static Toggle CreateLabeledToggle(string name, Transform parent, Font font, string label, Vector2 anchoredPos, out GameObject rowObj)
        {
            rowObj = CreateSettingsRow(name, parent, font, label, anchoredPos);

            GameObject tGo = new GameObject("Toggle");
            tGo.transform.SetParent(rowObj.transform, false);
            RectTransform tRt = tGo.AddComponent<RectTransform>();
            tRt.anchorMin = new Vector2(0f, 0.5f);
            tRt.anchorMax = new Vector2(0f, 0.5f);
            tRt.pivot = new Vector2(0f, 0.5f);
            tRt.anchoredPosition = new Vector2(300f, 0f);
            tRt.sizeDelta = new Vector2(40f, 40f);

            Image bg = tGo.AddComponent<Image>();
            bg.color = new Color(0.10f, 0.16f, 0.24f, 1f);

            GameObject checkGo = new GameObject("Checkmark");
            checkGo.transform.SetParent(tGo.transform, false);
            RectTransform cRt = checkGo.AddComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0.2f, 0.2f);
            cRt.anchorMax = new Vector2(0.8f, 0.8f);
            cRt.offsetMin = Vector2.zero;
            cRt.offsetMax = Vector2.zero;
            Image checkImg = checkGo.AddComponent<Image>();
            checkImg.color = new Color(0.24f, 0.78f, 1f, 1f);

            Toggle toggle = tGo.AddComponent<Toggle>();
            toggle.targetGraphic = bg;
            toggle.graphic = checkImg;
            toggle.isOn = true;

            return toggle;
        }

        private static GameObject CreateSettingsRow(string name, Transform parent, Font font, string label, Vector2 anchoredPos)
        {
            GameObject row = new GameObject($"Row_{name}");
            row.transform.SetParent(parent, false);
            RectTransform rt = row.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = new Vector2(720f, 54f);

            Text t = CreateText("Label", row.transform, font, label, 22, FontStyle.Bold, new Color(0.85f, 0.90f, 0.96f), new Vector2(0f, -8f), new Vector2(280f, 40f), TextAnchor.MiddleLeft);
            _ = t;
            return row;
        }

        private static void EnsureFolder(string assetPath)
        {
            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), assetPath);
            if (!Directory.Exists(fullPath))
                Directory.CreateDirectory(fullPath);
        }
    }
}
