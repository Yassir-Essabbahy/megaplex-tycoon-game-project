using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;
using UnityEditor;
using UnityEditor.SceneManagement;
using Unity.AI.Navigation;
using Unity.Cinemachine;
using TMPro;

namespace MegaPlexMania.Editor
{
    public static class StarterSceneBuilder
    {
        [MenuItem("MegaPlex/Build Starter Scene")]
        public static void BuildScene()
        {
            EnsureDirectories();

            // 1. Materials
            var matGround = GetOrCreateMaterial("Assets/Materials/Mat_Ground.mat", new Color(0.35f, 0.38f, 0.42f));
            var matLobbyFloor = GetOrCreateMaterial("Assets/Materials/Mat_LobbyFloor.mat", new Color(0.92f, 0.92f, 0.95f));
            var matCinemaFloor = GetOrCreateMaterial("Assets/Materials/Mat_CinemaFloor.mat", new Color(0.45f, 0.1f, 0.15f));
            var matBuildingWall = GetOrCreateMaterial("Assets/Materials/Mat_BuildingWall.mat", new Color(0.18f, 0.2f, 0.26f));
            var matGlass = GetOrCreateMaterial("Assets/Materials/Mat_Glass.mat", new Color(0.4f, 0.8f, 0.95f, 0.6f));
            var matNeonSign = GetOrCreateMaterial("Assets/Materials/Mat_NeonSign.mat", new Color(1.0f, 0.2f, 0.6f), true);
            var matPlayer = GetOrCreateMaterial("Assets/Materials/Mat_Player.mat", new Color(0.0f, 0.75f, 1.0f));
            var matVisor = GetOrCreateMaterial("Assets/Materials/Mat_Visor.mat", new Color(1.0f, 0.85f, 0.0f));
            var matPad = GetOrCreateMaterial("Assets/Materials/Mat_UnlockPad.mat", new Color(0.0f, 0.85f, 0.4f, 0.85f));
            var matTicketDesk = GetOrCreateMaterial("Assets/Materials/Mat_TicketDesk.mat", new Color(0.15f, 0.55f, 0.9f));
            var matScreen = GetOrCreateMaterial("Assets/Materials/Mat_Screen.mat", new Color(0.0f, 0.9f, 1.0f), true);
            var matSeat = GetOrCreateMaterial("Assets/Materials/Mat_Seat.mat", new Color(0.75f, 0.15f, 0.15f));
            var matPopcorn = GetOrCreateMaterial("Assets/Materials/Mat_Popcorn.mat", new Color(1.0f, 0.6f, 0.1f));
            var matArcade = GetOrCreateMaterial("Assets/Materials/Mat_Arcade.mat", new Color(0.6f, 0.15f, 0.8f));
            var matCustomer = GetOrCreateMaterial("Assets/Materials/Mat_Customer.mat", new Color(0.3f, 0.8f, 0.4f));

            // Ghost & Grid Materials
            var matValidGhost = GetOrCreateMaterial("Assets/Materials/Mat_ValidGhost.mat", new Color(0.0f, 0.9f, 0.3f, 0.5f));
            var matInvalidGhost = GetOrCreateMaterial("Assets/Materials/Mat_InvalidGhost.mat", new Color(0.9f, 0.1f, 0.1f, 0.5f));
            var matGridVisual = GetOrCreateMaterial("Assets/Materials/Mat_GridVisual.mat", new Color(0.0f, 0.7f, 1.0f, 0.35f));

            // 2. Prefabs
            var customerPrefab = CreateCustomerPrefab(matCustomer);
            var prefabCinema = CreateCinemaPrefab(matCinemaFloor, matBuildingWall, matScreen, matSeat);
            var prefabTicket = CreateTicketPrefab(matTicketDesk);
            var prefabPopcorn = CreatePopcornPrefab(matPopcorn);
            var prefabArcade = CreateArcadePrefab(matArcade, matScreen);
            var prefabSeats = CreateSeatsPrefab(matSeat);

            // 3. New Scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 4. Directional Light
            var lightObj = new GameObject("Directional Light");
            var light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1.0f, 0.96f, 0.92f);
            light.intensity = 1.25f;
            light.shadows = LightShadows.Soft;
            lightObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // 5. Environment Root & NavMesh Ground
            var envRoot = new GameObject("Environment");

            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Outdoor_Ground";
            ground.transform.parent = envRoot.transform;
            ground.transform.position = new Vector3(0, -0.5f, 0);
            ground.transform.localScale = new Vector3(40, 1, 40);
            ground.GetComponent<MeshRenderer>().sharedMaterial = matGround;

            var navSurface = ground.AddComponent<NavMeshSurface>();
            navSurface.collectObjects = CollectObjects.All;

            // Grid Overlay Plane (active in Build Mode)
            var gridVisual = GameObject.CreatePrimitive(PrimitiveType.Plane);
            gridVisual.name = "Grid_Plane_Visual";
            gridVisual.transform.parent = envRoot.transform;
            gridVisual.transform.position = new Vector3(0, 0.02f, 0);
            gridVisual.transform.localScale = new Vector3(4, 1, 4); // 40x40 units
            gridVisual.GetComponent<MeshRenderer>().sharedMaterial = matGridVisual;
            Object.DestroyImmediate(gridVisual.GetComponent<Collider>());
            gridVisual.SetActive(false);

            // Customer Spawn point outside
            var spawnPointObj = new GameObject("Customer_SpawnPoint");
            spawnPointObj.transform.parent = envRoot.transform;
            spawnPointObj.transform.position = new Vector3(0, 0.1f, -16f);

            // 6. Megaplex Building (Contains 1 Cinema)
            var megaplexObj = new GameObject("Megaplex_Building");
            megaplexObj.transform.parent = envRoot.transform;
            megaplexObj.transform.position = Vector3.zero;

            // Lobby Floor
            var lobbyFloor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lobbyFloor.name = "Lobby_Floor";
            lobbyFloor.transform.parent = megaplexObj.transform;
            lobbyFloor.transform.position = new Vector3(0, 0.01f, -4f);
            lobbyFloor.transform.localScale = new Vector3(28, 0.05f, 18);
            lobbyFloor.GetComponent<MeshRenderer>().sharedMaterial = matLobbyFloor;

            // Outer Walls
            CreateBox(megaplexObj.transform, matBuildingWall, "North_Wall", new Vector3(0, 2.5f, 15f), new Vector3(28, 5, 1));
            CreateBox(megaplexObj.transform, matBuildingWall, "West_Wall", new Vector3(-14f, 2.5f, 0.5f), new Vector3(1, 5, 30));
            CreateBox(megaplexObj.transform, matBuildingWall, "East_Wall", new Vector3(14f, 2.5f, 0.5f), new Vector3(1, 5, 30));
            CreateBox(megaplexObj.transform, matBuildingWall, "South_Wall_Left", new Vector3(-8.5f, 2.5f, -13f), new Vector3(11, 5, 1));
            CreateBox(megaplexObj.transform, matBuildingWall, "South_Wall_Right", new Vector3(8.5f, 2.5f, -13f), new Vector3(11, 5, 1));
            CreateBox(megaplexObj.transform, matGlass, "Glass_Doors", new Vector3(0, 2f, -13f), new Vector3(6, 4, 0.2f), false);

            // Neon Sign
            var sign = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sign.name = "Megaplex_Neon_Sign";
            sign.transform.parent = megaplexObj.transform;
            sign.transform.position = new Vector3(0, 5.5f, -13f);
            sign.transform.localScale = new Vector3(10, 1.2f, 0.5f);
            sign.GetComponent<MeshRenderer>().sharedMaterial = matNeonSign;

            // Cinema Hall 1 (Inside Megaplex)
            var cinema1Obj = new GameObject("Cinema_Hall_1");
            cinema1Obj.transform.parent = megaplexObj.transform;
            cinema1Obj.transform.position = new Vector3(0, 0, 7f);

            var cinemaFloor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cinemaFloor.name = "Cinema_Carpet";
            cinemaFloor.transform.parent = cinema1Obj.transform;
            cinemaFloor.transform.position = new Vector3(0, 0.02f, 0);
            cinemaFloor.transform.localScale = new Vector3(24, 0.05f, 14);
            cinemaFloor.GetComponent<MeshRenderer>().sharedMaterial = matCinemaFloor;

            CreateBox(cinema1Obj.transform, matBuildingWall, "Divider_Left", new Vector3(-8f, 2.5f, -7f), new Vector3(10, 5, 0.8f));
            CreateBox(cinema1Obj.transform, matBuildingWall, "Divider_Right", new Vector3(8f, 2.5f, -7f), new Vector3(10, 5, 0.8f));

            var screenObj = GameObject.CreatePrimitive(PrimitiveType.Quad);
            screenObj.name = "Movie_Screen";
            screenObj.transform.parent = cinema1Obj.transform;
            screenObj.transform.position = new Vector3(0, 3.2f, 6.8f);
            screenObj.transform.rotation = Quaternion.Euler(0, 180f, 0);
            screenObj.transform.localScale = new Vector3(16, 4.5f, 1);
            screenObj.GetComponent<MeshRenderer>().sharedMaterial = matScreen;
            Object.DestroyImmediate(screenObj.GetComponent<Collider>());

            var cinemaRoom = cinema1Obj.AddComponent<CinemaRoom>();
            var seatsList = new List<Transform>();
            for (int row = 0; row < 2; row++)
            {
                float z = row == 0 ? 0.5f : -3.5f;
                for (int col = 0; col < 4; col++)
                {
                    float x = -6f + col * 4f;
                    var seat = CreateTheaterSeat(cinema1Obj.transform, matSeat, new Vector3(x, 0, z));
                    seatsList.Add(seat);
                }
            }
            SetPrivateField(cinemaRoom, "seatTransforms", seatsList);
            SetPrivateField(cinemaRoom, "movieDuration", 10f);

            // Lobby Stations
            var ticketObj = CreateTicketStation(megaplexObj.transform, matTicketDesk, new Vector3(-4f, 0, -8f));
            ticketObj.SetActive(false);

            var popcornObj = CreateConcessionStand(megaplexObj.transform, matPopcorn, new Vector3(4f, 0, -8f));
            popcornObj.SetActive(false);

            var arcadeObj = CreateArcadeZone(megaplexObj.transform, matArcade, matScreen, new Vector3(-9f, 0, -3f));
            arcadeObj.SetActive(false);

            // 7. Tycoon Unlock Pads
            var pad1 = CreateUnlockPad(envRoot.transform, matPad, "Buy Megaplex", 1500f, "🏢", new Vector3(0, 0.05f, -10f), megaplexObj);
            var pad2 = CreateUnlockPad(megaplexObj.transform, matPad, "Ticket Machine", 250f, "🎟️", new Vector3(-4f, 0.05f, -8f), ticketObj);
            var pad3 = CreateUnlockPad(megaplexObj.transform, matPad, "Popcorn Stand", 400f, "🍿", new Vector3(4f, 0.05f, -8f), popcornObj);
            var pad4 = CreateUnlockPad(megaplexObj.transform, matPad, "Arcade Corner", 700f, "🕹️", new Vector3(-9f, 0.05f, -3f), arcadeObj);

            SetPrivateField(pad1, "nextPadsToEnable", new List<TycoonUnlockPad> { pad2 });
            SetPrivateField(pad2, "nextPadsToEnable", new List<TycoonUnlockPad> { pad3, pad4 });
            SetPrivateField(pad2, "prerequisitePad", pad1);
            SetPrivateField(pad3, "prerequisitePad", pad2);
            SetPrivateField(pad4, "prerequisitePad", pad2);

            megaplexObj.SetActive(false);

            // 8. Player Setup
            var playerObj = new GameObject("Player");
            playerObj.transform.position = new Vector3(0, 0.9f, -14f);

            var charController = playerObj.AddComponent<CharacterController>();
            charController.radius = 0.4f;
            charController.height = 1.8f;
            charController.center = new Vector3(0, 0.9f, 0);

            var playerVisual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerVisual.name = "Visual";
            playerVisual.transform.parent = playerObj.transform;
            playerVisual.transform.localPosition = new Vector3(0, 0.9f, 0);
            Object.DestroyImmediate(playerVisual.GetComponent<Collider>());
            playerVisual.GetComponent<MeshRenderer>().sharedMaterial = matPlayer;

            var visor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visor.name = "Visor";
            visor.transform.parent = playerVisual.transform;
            visor.transform.localPosition = new Vector3(0, 0.4f, 0.35f);
            visor.transform.localScale = new Vector3(0.55f, 0.2f, 0.3f);
            Object.DestroyImmediate(visor.GetComponent<Collider>());
            visor.GetComponent<MeshRenderer>().sharedMaterial = matVisor;

            var playerCtrl = playerObj.AddComponent<PlayerController>();

            // 9. Cinemachine Cameras Setup
            // Main Camera with CinemachineBrain
            var camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            var cam = camObj.AddComponent<Camera>();
            camObj.AddComponent<AudioListener>();
            camObj.AddComponent<CinemachineBrain>();

            // Virtual Camera 1: Player Follow (Active in Play Mode)
            var cmPlayerCamObj = new GameObject("CM_PlayerCamera");
            cmPlayerCamObj.transform.rotation = Quaternion.Euler(45f, 0, 0);
            var cmPlayerCam = cmPlayerCamObj.AddComponent<CinemachineCamera>();
            cmPlayerCam.Follow = playerObj.transform;
            cmPlayerCam.Priority.Value = 10;
            var cmFollow = cmPlayerCamObj.AddComponent<CinemachineFollow>();
            cmFollow.FollowOffset = new Vector3(0, 9f, -8f);

            // Virtual Camera 2: Top-down Grid View (Active in Build Mode)
            var cmBuildCamObj = new GameObject("CM_BuildCamera");
            cmBuildCamObj.transform.position = new Vector3(0, 24f, -4f);
            cmBuildCamObj.transform.rotation = Quaternion.Euler(65f, 0, 0);
            var cmBuildCam = cmBuildCamObj.AddComponent<CinemachineCamera>();
            cmBuildCam.Priority.Value = 0;

            // 10. Managers Setup
            var mgrs = new GameObject("--- MANAGERS ---");
            var gm = mgrs.AddComponent<GameManager>();
            var em = mgrs.AddComponent<EconomyManager>();
            SetPrivateField(em, "currentMoney", 2000f);

            var tm = mgrs.AddComponent<TimeManager>();
            SetPrivateField(tm, "directionalLight", light);

            var sm = mgrs.AddComponent<SaveManager>();
            var zm = mgrs.AddComponent<ZoneManager>();
            var ts = mgrs.AddComponent<TaskSystem>();

            var spawner = mgrs.AddComponent<CustomerSpawner>();
            SetPrivateField(spawner, "spawnPoint", spawnPointObj.transform);
            SetPrivateField(spawner, "customerPrefab", customerPrefab.GetComponent<CustomerAI>());
            SetPrivateField(spawner, "baseSpawnInterval", 6.5f);

            // Grid Builder System on Managers
            var gridBuilder = mgrs.AddComponent<MegaplexGridBuilder>();
            SetPrivateField(gridBuilder, "cellSize", 2.0f);
            SetPrivateField(gridBuilder, "playerCamera", cmPlayerCam);
            SetPrivateField(gridBuilder, "buildCamera", cmBuildCam);
            SetPrivateField(gridBuilder, "gridPlaneVisual", gridVisual);
            SetPrivateField(gridBuilder, "validGhostMaterial", matValidGhost);
            SetPrivateField(gridBuilder, "invalidGhostMaterial", matInvalidGhost);

            // Populate Catalog in GridBuilder
            var catalog = new List<BuildableItem>
            {
                new BuildableItem { itemName = "Cinema Hall", cost = 1500f, sizeInCells = new Vector2Int(3, 3), prefab = prefabCinema, icon = "🎬" },
                new BuildableItem { itemName = "Ticket Kiosk", cost = 250f, sizeInCells = new Vector2Int(1, 1), prefab = prefabTicket, icon = "🎟️" },
                new BuildableItem { itemName = "Popcorn Stand", cost = 400f, sizeInCells = new Vector2Int(1, 1), prefab = prefabPopcorn, icon = "🍿" },
                new BuildableItem { itemName = "Arcade Game", cost = 300f, sizeInCells = new Vector2Int(1, 1), prefab = prefabArcade, icon = "🕹️" },
                new BuildableItem { itemName = "Seats Row", cost = 150f, sizeInCells = new Vector2Int(1, 1), prefab = prefabSeats, icon = "💺" }
            };
            SetPrivateField(gridBuilder, "catalog", catalog);

            // 11. UI Canvas (HUD + Build Menu)
            CreateTycoonAndBuildHUD(gridBuilder);

            // 12. Bake NavMesh
            navSurface.BuildNavMesh();

            // 13. Save Scene
            string scenePath = "Assets/Scenes/StarterScene.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("<color=#00FF88><b>[MegaPlex] Tycoon + Cinemachine + Grid System Scene built successfully!</b></color>");
        }

        private static void EnsureDirectories()
        {
            if (!Directory.Exists("Assets/Materials")) Directory.CreateDirectory("Assets/Materials");
            if (!Directory.Exists("Assets/Prefabs")) Directory.CreateDirectory("Assets/Prefabs");
            if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");
        }

        private static Material GetOrCreateMaterial(string path, Color color, bool emission = false)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                mat = new Material(shader);
                mat.color = color;
                if (color.a < 1.0f)
                {
                    mat.SetFloat("_Surface", 1); // Transparent
                    mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                    mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    mat.SetInt("_ZWrite", 0);
                    mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                }
                if (emission)
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", color * 1.6f);
                }
                AssetDatabase.CreateAsset(mat, path);
            }
            return mat;
        }

        private static GameObject CreateCustomerPrefab(Material mat)
        {
            string prefabPath = "Assets/Prefabs/Customer.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (existing != null) return existing;

            var root = new GameObject("Customer");
            var col = root.AddComponent<CapsuleCollider>();
            col.radius = 0.4f;
            col.height = 1.8f;
            col.center = new Vector3(0, 0.9f, 0);

            var visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "Visual";
            visual.transform.parent = root.transform;
            visual.transform.localPosition = new Vector3(0, 0.9f, 0);
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            visual.GetComponent<MeshRenderer>().sharedMaterial = mat;

            var agent = root.AddComponent<NavMeshAgent>();
            agent.speed = 3.5f;
            agent.stoppingDistance = 0.4f;
            agent.radius = 0.4f;
            agent.height = 1.8f;

            var ai = root.AddComponent<CustomerAI>();

            var moodObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            moodObj.name = "MoodBall";
            moodObj.transform.parent = root.transform;
            moodObj.transform.localPosition = new Vector3(0, 2.1f, 0);
            moodObj.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
            Object.DestroyImmediate(moodObj.GetComponent<Collider>());
            var moodRenderer = moodObj.GetComponent<MeshRenderer>();
            moodRenderer.sharedMaterial = mat;

            SetPrivateField(ai, "moodRenderer", moodRenderer);

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateCinemaPrefab(Material matFloor, Material matWall, Material matScreen, Material matSeat)
        {
            string path = "Assets/Prefabs/Prefab_CinemaRoom.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;

            var root = new GameObject("Cinema_Room_Item");
            var cinema = root.AddComponent<CinemaRoom>();

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.transform.parent = root.transform;
            floor.transform.localPosition = new Vector3(0, 0.02f, 0);
            floor.transform.localScale = new Vector3(6, 0.05f, 6);
            floor.GetComponent<MeshRenderer>().sharedMaterial = matFloor;

            var screen = GameObject.CreatePrimitive(PrimitiveType.Quad);
            screen.transform.parent = root.transform;
            screen.transform.localPosition = new Vector3(0, 2f, 2.95f);
            screen.transform.localRotation = Quaternion.Euler(0, 180f, 0);
            screen.transform.localScale = new Vector3(5, 2.5f, 1);
            screen.GetComponent<MeshRenderer>().sharedMaterial = matScreen;
            Object.DestroyImmediate(screen.GetComponent<Collider>());

            var seats = new List<Transform>();
            for (int i = 0; i < 3; i++)
            {
                var s = CreateTheaterSeat(root.transform, matSeat, new Vector3(-1.8f + i * 1.8f, 0, -1f));
                seats.Add(s);
            }
            SetPrivateField(cinema, "seatTransforms", seats);

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateTicketPrefab(Material matDesk)
        {
            string path = "Assets/Prefabs/Prefab_TicketStation.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;

            var root = new GameObject("Ticket_Kiosk_Item");
            var station = root.AddComponent<TicketStation>();

            var desk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            desk.transform.parent = root.transform;
            desk.transform.localPosition = new Vector3(0, 0.5f, 0);
            desk.transform.localScale = new Vector3(1.8f, 1f, 1.2f);
            desk.GetComponent<MeshRenderer>().sharedMaterial = matDesk;

            var queue = new GameObject("QueuePoint");
            queue.transform.parent = root.transform;
            queue.transform.localPosition = new Vector3(0, 0, -1.2f);
            SetPrivateField(station, "customerQueuePoint", queue.transform);

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreatePopcornPrefab(Material matPopcorn)
        {
            string path = "Assets/Prefabs/Prefab_PopcornStand.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;

            var root = new GameObject("Popcorn_Stand_Item");
            var stand = root.AddComponent<ConcessionStand>();

            var desk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            desk.transform.parent = root.transform;
            desk.transform.localPosition = new Vector3(0, 0.5f, 0);
            desk.transform.localScale = new Vector3(1.8f, 1f, 1.2f);
            desk.GetComponent<MeshRenderer>().sharedMaterial = matPopcorn;

            var spot = new GameObject("CounterSpot");
            spot.transform.parent = root.transform;
            spot.transform.localPosition = new Vector3(0, 0, -1.2f);
            SetPrivateField(stand, "counterSpot", spot.transform);

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateArcadePrefab(Material matArcade, Material matScreen)
        {
            string path = "Assets/Prefabs/Prefab_ArcadeCabinet.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;

            var root = new GameObject("Arcade_Cabinet_Item");
            CreateArcadeMachine(root.transform, matArcade, matScreen, Vector3.zero, "Cabinet");

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateSeatsPrefab(Material matSeat)
        {
            string path = "Assets/Prefabs/Prefab_TheaterSeats.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;

            var root = new GameObject("Seats_Row_Item");
            CreateTheaterSeat(root.transform, matSeat, new Vector3(-0.8f, 0, 0));
            CreateTheaterSeat(root.transform, matSeat, new Vector3(0.8f, 0, 0));

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static TycoonUnlockPad CreateUnlockPad(Transform parent, Material matPad, string name, float cost, string icon, Vector3 pos, GameObject target)
        {
            var padObj = new GameObject("Pad_" + name.Replace(" ", "_"));
            padObj.transform.parent = parent;
            padObj.transform.position = pos;

            var cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cylinder.name = "PadVisual";
            cylinder.transform.parent = padObj.transform;
            cylinder.transform.localPosition = Vector3.zero;
            cylinder.transform.localScale = new Vector3(2.6f, 0.04f, 2.6f);
            var rend = cylinder.GetComponent<MeshRenderer>();
            rend.sharedMaterial = matPad;
            cylinder.GetComponent<Collider>().isTrigger = true;

            var padCol = padObj.AddComponent<BoxCollider>();
            padCol.isTrigger = true;
            padCol.size = new Vector3(3.4f, 3f, 3.4f);
            padCol.center = new Vector3(0, 1.5f, 0);

            var textObj = new GameObject("Label");
            textObj.transform.parent = padObj.transform;
            textObj.transform.localPosition = new Vector3(0, 1.8f, 0);
            textObj.transform.localRotation = Quaternion.Euler(30f, 0, 0);

            var tmp = textObj.AddComponent<TextMeshPro>();
            tmp.fontSize = 4.5f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.text = $"{icon} <b>{name}</b>\n<color=#00FF88>${cost:N0}</color>";
            tmp.rectTransform.sizeDelta = new Vector2(6, 3);

            var pad = padObj.AddComponent<TycoonUnlockPad>();
            SetPrivateField(pad, "padName", name);
            SetPrivateField(pad, "cost", cost);
            SetPrivateField(pad, "icon", icon);
            SetPrivateField(pad, "targetToUnlock", target);
            SetPrivateField(pad, "labelText", tmp);
            SetPrivateField(pad, "padRenderer", rend);
            SetPrivateField(pad, "detectionRadius", 1.8f);
            SetPrivateField(pad, "purchaseDelay", 0.15f);

            return pad;
        }

        private static GameObject CreateTicketStation(Transform parent, Material matDesk, Vector3 pos)
        {
            var root = new GameObject("Ticket_Station");
            root.transform.parent = parent;
            root.transform.position = pos;

            var desk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            desk.name = "Counter";
            desk.transform.parent = root.transform;
            desk.transform.localPosition = new Vector3(0, 0.6f, 0);
            desk.transform.localScale = new Vector3(3f, 1.2f, 1.2f);
            desk.GetComponent<MeshRenderer>().sharedMaterial = matDesk;

            var station = root.AddComponent<TicketStation>();
            SetPrivateField(station, "ticketPrice", 25f);

            var queuePoint = new GameObject("QueuePoint");
            queuePoint.transform.parent = root.transform;
            queuePoint.transform.localPosition = new Vector3(0, 0, -1.5f);
            SetPrivateField(station, "customerQueuePoint", queuePoint.transform);

            return root;
        }

        private static GameObject CreateConcessionStand(Transform parent, Material matPopcorn, Vector3 pos)
        {
            var root = new GameObject("Concession_Stand");
            root.transform.parent = parent;
            root.transform.position = pos;

            var desk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            desk.name = "Popcorn_Counter";
            desk.transform.parent = root.transform;
            desk.transform.localPosition = new Vector3(0, 0.6f, 0);
            desk.transform.localScale = new Vector3(3f, 1.2f, 1.2f);
            desk.GetComponent<MeshRenderer>().sharedMaterial = matPopcorn;

            var stand = root.AddComponent<ConcessionStand>();
            SetPrivateField(stand, "snackPrice", 15f);

            var counterSpot = new GameObject("CounterSpot");
            counterSpot.transform.parent = root.transform;
            counterSpot.transform.localPosition = new Vector3(0, 0, -1.5f);
            SetPrivateField(stand, "counterSpot", counterSpot.transform);

            return root;
        }

        private static GameObject CreateArcadeZone(Transform parent, Material matArcade, Material matScreen, Vector3 pos)
        {
            var root = new GameObject("Arcade_Zone");
            root.transform.parent = parent;
            root.transform.position = pos;

            CreateArcadeMachine(root.transform, matArcade, matScreen, new Vector3(-1f, 0, 0), "Arcade_1");
            CreateArcadeMachine(root.transform, matArcade, matScreen, new Vector3(1f, 0, 0), "Arcade_2");

            return root;
        }

        private static void CreateArcadeMachine(Transform parent, Material matBody, Material matScreen, Vector3 localPos, string name)
        {
            var cabinet = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cabinet.name = name;
            cabinet.transform.parent = parent;
            cabinet.transform.localPosition = localPos + new Vector3(0, 1.0f, 0);
            cabinet.transform.localScale = new Vector3(0.9f, 2.0f, 0.9f);
            cabinet.GetComponent<MeshRenderer>().sharedMaterial = matBody;

            var screen = GameObject.CreatePrimitive(PrimitiveType.Quad);
            screen.name = "Screen";
            screen.transform.parent = cabinet.transform;
            screen.transform.localPosition = new Vector3(0, 0.25f, -0.46f);
            screen.transform.localRotation = Quaternion.Euler(15f, 0, 0);
            screen.transform.localScale = new Vector3(0.65f, 0.45f, 1f);
            screen.GetComponent<MeshRenderer>().sharedMaterial = matScreen;
            Object.DestroyImmediate(screen.GetComponent<Collider>());
        }

        private static Transform CreateTheaterSeat(Transform parent, Material matSeat, Vector3 localPos)
        {
            var seat = GameObject.CreatePrimitive(PrimitiveType.Cube);
            seat.name = "Seat";
            seat.transform.parent = parent;
            seat.transform.localPosition = localPos + new Vector3(0, 0.35f, 0);
            seat.transform.localScale = new Vector3(1.2f, 0.7f, 1.0f);
            seat.GetComponent<MeshRenderer>().sharedMaterial = matSeat;

            var back = GameObject.CreatePrimitive(PrimitiveType.Cube);
            back.name = "Backrest";
            back.transform.parent = seat.transform;
            back.transform.localPosition = new Vector3(0, 0.5f, -0.35f);
            back.transform.localScale = new Vector3(1.0f, 0.8f, 0.25f);
            back.GetComponent<MeshRenderer>().sharedMaterial = matSeat;
            Object.DestroyImmediate(back.GetComponent<Collider>());

            seat.transform.localRotation = Quaternion.identity;
            return seat.transform;
        }

        private static void CreateBox(Transform parent, Material mat, string name, Vector3 pos, Vector3 scale, bool collider = true)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.parent = parent;
            box.transform.position = pos;
            box.transform.localScale = scale;
            box.GetComponent<MeshRenderer>().sharedMaterial = mat;
            if (!collider) Object.DestroyImmediate(box.GetComponent<Collider>());
        }

        private static void CreateTycoonAndBuildHUD(MegaplexGridBuilder gridBuilder)
        {
            var canvasObj = new GameObject("HUD_Canvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObj.AddComponent<GraphicRaycaster>();

            if (Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var eventObj = new GameObject("EventSystem");
                eventObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventObj.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            }

            // Top Bar
            var topPanel = new GameObject("TopBar");
            topPanel.transform.parent = canvasObj.transform;
            var topRect = topPanel.AddComponent<RectTransform>();
            topRect.anchorMin = new Vector2(0, 1);
            topRect.anchorMax = new Vector2(1, 1);
            topRect.pivot = new Vector2(0.5f, 1);
            topRect.anchoredPosition = Vector2.zero;
            topRect.sizeDelta = new Vector2(0, 85);
            var topImg = topPanel.AddComponent<Image>();
            topImg.color = new Color(0.1f, 0.12f, 0.18f, 0.9f);

            // Money Display
            var moneyObj = new GameObject("MoneyText");
            moneyObj.transform.parent = topPanel.transform;
            var moneyRect = moneyObj.AddComponent<RectTransform>();
            moneyRect.anchorMin = new Vector2(0, 0.5f);
            moneyRect.anchorMax = new Vector2(0, 0.5f);
            moneyRect.pivot = new Vector2(0, 0.5f);
            moneyRect.anchoredPosition = new Vector2(35, 0);
            moneyRect.sizeDelta = new Vector2(320, 60);
            var moneyTMP = moneyObj.AddComponent<TextMeshProUGUI>();
            moneyTMP.fontSize = 40;
            moneyTMP.fontStyle = FontStyles.Bold;
            moneyTMP.text = "<color=#00FF88>$</color>2,000";

            // Objective
            var goalObj = new GameObject("GoalText");
            goalObj.transform.parent = topPanel.transform;
            var goalRect = goalObj.AddComponent<RectTransform>();
            goalRect.anchorMin = new Vector2(0.5f, 0.5f);
            goalRect.anchorMax = new Vector2(0.5f, 0.5f);
            goalRect.pivot = new Vector2(0.5f, 0.5f);
            goalRect.anchoredPosition = Vector2.zero;
            goalRect.sizeDelta = new Vector2(650, 60);
            var goalTMP = goalObj.AddComponent<TextMeshProUGUI>();
            goalTMP.fontSize = 24;
            goalTMP.alignment = TextAlignmentOptions.Center;
            goalTMP.text = "<b>Goal:</b> Step on pad to <b>Buy Megaplex ($1,500)</b>";

            // Top-Right: Build Mode Button
            var buildBtnObj = new GameObject("Build_Toggle_Button");
            buildBtnObj.transform.parent = topPanel.transform;
            var buildBtnRect = buildBtnObj.AddComponent<RectTransform>();
            buildBtnRect.anchorMin = new Vector2(1, 0.5f);
            buildBtnRect.anchorMax = new Vector2(1, 0.5f);
            buildBtnRect.pivot = new Vector2(1, 0.5f);
            buildBtnRect.anchoredPosition = new Vector2(-30, 0);
            buildBtnRect.sizeDelta = new Vector2(200, 60);
            var buildBtnImg = buildBtnObj.AddComponent<Image>();
            buildBtnImg.color = new Color(0.0f, 0.65f, 1.0f, 0.95f);
            var buildBtn = buildBtnObj.AddComponent<Button>();

            var buildBtnTextObj = new GameObject("Text");
            buildBtnTextObj.transform.parent = buildBtnObj.transform;
            var buildBtnTextRect = buildBtnTextObj.AddComponent<RectTransform>();
            buildBtnTextRect.anchorMin = Vector2.zero;
            buildBtnTextRect.anchorMax = Vector2.one;
            buildBtnTextRect.sizeDelta = Vector2.zero;
            var buildBtnTMP = buildBtnTextObj.AddComponent<TextMeshProUGUI>();
            buildBtnTMP.fontSize = 22;
            buildBtnTMP.fontStyle = FontStyles.Bold;
            buildBtnTMP.alignment = TextAlignmentOptions.Center;
            buildBtnTMP.text = "🏗️ BUILD [B]";

            // Bottom Build Menu Dock (Panel)
            var buildDock = new GameObject("Build_Dock_Panel");
            buildDock.transform.parent = canvasObj.transform;
            var dockRect = buildDock.AddComponent<RectTransform>();
            dockRect.anchorMin = new Vector2(0, 0);
            dockRect.anchorMax = new Vector2(1, 0);
            dockRect.pivot = new Vector2(0.5f, 0);
            dockRect.anchoredPosition = Vector2.zero;
            dockRect.sizeDelta = new Vector2(0, 140);
            var dockImg = buildDock.AddComponent<Image>();
            dockImg.color = new Color(0.1f, 0.12f, 0.16f, 0.95f);

            // Container for item cards
            var itemContainer = new GameObject("ItemContainer");
            itemContainer.transform.parent = buildDock.transform;
            var itemContainerRect = itemContainer.AddComponent<RectTransform>();
            itemContainerRect.anchorMin = new Vector2(0, 0);
            itemContainerRect.anchorMax = new Vector2(0.85f, 1);
            itemContainerRect.pivot = new Vector2(0, 0.5f);
            itemContainerRect.anchoredPosition = new Vector2(30, 0);
            var layout = itemContainer.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 20;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = false;

            // Rotate Button on right side of dock
            var rotateBtnObj = new GameObject("Rotate_Button");
            rotateBtnObj.transform.parent = buildDock.transform;
            var rotRect = rotateBtnObj.AddComponent<RectTransform>();
            rotRect.anchorMin = new Vector2(1, 0.5f);
            rotRect.anchorMax = new Vector2(1, 0.5f);
            rotRect.pivot = new Vector2(1, 0.5f);
            rotRect.anchoredPosition = new Vector2(-180, 0);
            rotRect.sizeDelta = new Vector2(140, 70);
            var rotImg = rotateBtnObj.AddComponent<Image>();
            rotImg.color = new Color(0.2f, 0.35f, 0.55f);
            var rotBtn = rotateBtnObj.AddComponent<Button>();

            var rotTxtObj = new GameObject("Text");
            rotTxtObj.transform.parent = rotateBtnObj.transform;
            var rotTxtRect = rotTxtObj.AddComponent<RectTransform>();
            rotTxtRect.anchorMin = Vector2.zero;
            rotTxtRect.anchorMax = Vector2.one;
            rotTxtRect.sizeDelta = Vector2.zero;
            var rotTMP = rotTxtObj.AddComponent<TextMeshProUGUI>();
            rotTMP.fontSize = 18;
            rotTMP.alignment = TextAlignmentOptions.Center;
            rotTMP.text = "<b>↻ ROTATE [R]</b>";

            // Close Button on right side of dock
            var closeBtnObj = new GameObject("Close_Button");
            closeBtnObj.transform.parent = buildDock.transform;
            var closeRect = closeBtnObj.AddComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(1, 0.5f);
            closeRect.anchorMax = new Vector2(1, 0.5f);
            closeRect.pivot = new Vector2(1, 0.5f);
            closeRect.anchoredPosition = new Vector2(-30, 0);
            closeRect.sizeDelta = new Vector2(130, 70);
            var closeImg = closeBtnObj.AddComponent<Image>();
            closeImg.color = new Color(0.85f, 0.2f, 0.2f);
            var closeBtn = closeBtnObj.AddComponent<Button>();

            var closeTxtObj = new GameObject("Text");
            closeTxtObj.transform.parent = closeBtnObj.transform;
            var closeTxtRect = closeTxtObj.AddComponent<RectTransform>();
            closeTxtRect.anchorMin = Vector2.zero;
            closeTxtRect.anchorMax = Vector2.one;
            closeTxtRect.sizeDelta = Vector2.zero;
            var closeTMP = closeTxtObj.AddComponent<TextMeshProUGUI>();
            closeTMP.fontSize = 18;
            closeTMP.alignment = TextAlignmentOptions.Center;
            closeTMP.text = "<b>✕ EXIT</b>";

            // Attach BuildMenuUI component
            var buildMenuUI = canvasObj.AddComponent<BuildMenuUI>();
            SetPrivateField(buildMenuUI, "buildMenuPanel", buildDock);
            SetPrivateField(buildMenuUI, "buildModeToggleButton", buildBtn);
            SetPrivateField(buildMenuUI, "closeBuildModeButton", closeBtn);
            SetPrivateField(buildMenuUI, "rotateButton", rotBtn);
            SetPrivateField(buildMenuUI, "itemContainer", itemContainer.transform);

            // Virtual Joystick for mobile
            var joystickBg = new GameObject("Mobile_Joystick");
            joystickBg.transform.parent = canvasObj.transform;
            var joyRect = joystickBg.AddComponent<RectTransform>();
            joyRect.anchorMin = new Vector2(0, 0);
            joyRect.anchorMax = new Vector2(0, 0);
            joyRect.pivot = new Vector2(0, 0);
            joyRect.anchoredPosition = new Vector2(60, 60);
            joyRect.sizeDelta = new Vector2(160, 160);
            var joyImg = joystickBg.AddComponent<Image>();
            joyImg.color = new Color(1, 1, 1, 0.25f);

            var joyHandle = new GameObject("Handle");
            joyHandle.transform.parent = joystickBg.transform;
            var handleRect = joyHandle.AddComponent<RectTransform>();
            handleRect.anchorMin = new Vector2(0.5f, 0.5f);
            handleRect.anchorMax = new Vector2(0.5f, 0.5f);
            handleRect.pivot = new Vector2(0.5f, 0.5f);
            handleRect.anchoredPosition = Vector2.zero;
            handleRect.sizeDelta = new Vector2(70, 70);
            var handleImg = joyHandle.AddComponent<Image>();
            handleImg.color = new Color(0.0f, 0.75f, 1.0f, 0.85f);

            var joystick = joystickBg.AddComponent<VirtualJoystick>();
            SetPrivateField(joystick, "handle", handleRect);
            SetPrivateField(joystick, "handleLimit", 55f);

            // SimpleHUD script
            var hud = canvasObj.AddComponent<SimpleHUD>();
            SetPrivateField(hud, "moneyText", moneyTMP);
            SetPrivateField(hud, "objectiveText", goalTMP);
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            if (field != null)
            {
                field.SetValue(target, value);
            }
            else
            {
                var baseType = target.GetType().BaseType;
                while (baseType != null)
                {
                    field = baseType.GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
                    if (field != null)
                    {
                        field.SetValue(target, value);
                        break;
                    }
                    baseType = baseType.BaseType;
                }
            }

            if (target is UnityEngine.Object uObj)
            {
                EditorUtility.SetDirty(uObj);
            }
        }
    }
}
