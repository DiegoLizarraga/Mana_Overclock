using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Grimorio.EditorTools
{
    // Monta la escena Ciudad (El Recinto, GDD 10) desde el menú Grimorio → Montar escena Ciudad.
    // Distrito de manzanas con calles, aceras, edificios low-poly de colores planos, parques
    // y la torre de Vértice. Se genera con una semilla fija: regenerar da siempre la misma ciudad.
    // Pasada 1: trazado y volumetría. Ventanas, farolas e iluminación nocturna llegan después.
    public static class CitySceneBuilder
    {
        private const string SCENE_PATH = "Assets/_Project/Scenes/Ciudad.unity";
        private const string ENVIRONMENT_CONFIG_PATH = "Assets/_Project/Data/EnvironmentConfig.asset";

        // Trazado (escenario, no números de diseño del juego)
        private const int BLOCKS_X = 4;
        private const int BLOCKS_Z = 4;
        private const float BLOCK_SIZE = 30f;
        private const float STREET_WIDTH = 10f;
        private const float SIDEWALK_WIDTH = 2.5f;
        private const float SIDEWALK_HEIGHT = 0.15f;
        private const float BOUNDARY_HEIGHT = 10f;
        private const int RANDOM_SEED = 1234;

        // Marcas viales
        private const float DASH_LENGTH = 3f;
        private const float DASH_GAP = 3f;
        private const float DASH_WIDTH = 0.2f;

        // Edificios: cada manzana se parte en 2 × 2 parcelas
        private const float MIN_BUILDING_FOOTPRINT = 8f;
        private const float MAX_BUILDING_FOOTPRINT = 11.5f;
        private static readonly float[] BUILDING_HEIGHTS = { 7f, 9f, 12f, 15f, 18f, 24f };
        private const float ROOF_OVERHANG = 0.4f;
        private const float ROOF_THICKNESS = 0.6f;
        private static readonly Vector3 DOOR_SIZE = new Vector3(1.6f, 2.4f, 0.2f);

        // Manzanas especiales (índice x, z)
        private static readonly Vector2Int TOWER_BLOCK = new Vector2Int(2, 2);
        private static readonly Vector2Int[] PARK_BLOCKS = { new Vector2Int(0, 3), new Vector2Int(3, 0), new Vector2Int(1, 1) };
        private const float TOWER_FOOTPRINT = 16f;
        private const float TOWER_HEIGHT = 60f;
        private const int TREES_PER_PARK = 7;

        // Paleta (GDD 13): ladrillos y colores de fachada variados, la torre fría y corporativa
        private static readonly Color ASPHALT = new Color(0.2f, 0.21f, 0.23f);
        // Llueve: el asfalto y la acera brillan un poco para reflejar farolas y neones
        private const float WET_ASPHALT_SMOOTHNESS = 0.55f;
        private const float WET_SIDEWALK_SMOOTHNESS = 0.3f;
        private static readonly Color LANE_MARK = new Color(0.92f, 0.9f, 0.8f);
        private static readonly Color SIDEWALK = new Color(0.68f, 0.68f, 0.66f);
        private static readonly Color GRASS = new Color(0.36f, 0.62f, 0.27f);
        private static readonly Color TRUNK = new Color(0.4f, 0.27f, 0.18f);
        private static readonly Color CANOPY = new Color(0.45f, 0.78f, 0.3f);
        private static readonly Color DOOR = new Color(0.28f, 0.18f, 0.12f);
        private static readonly Color TOWER_GLASS = new Color(0.55f, 0.75f, 0.85f);
        private static readonly Color TOWER_FRAME = new Color(0.9f, 0.92f, 0.94f);
        private static readonly Color[] FACADES =
        {
            new Color(0.72f, 0.35f, 0.25f), // ladrillo rojo
            new Color(0.86f, 0.7f, 0.38f),  // amarillo
            new Color(0.55f, 0.38f, 0.33f), // ladrillo oscuro
            new Color(0.55f, 0.62f, 0.72f), // azul grisáceo
            new Color(0.85f, 0.78f, 0.65f), // beige
            new Color(0.62f, 0.5f, 0.45f),  // piedra
        };
        private static readonly Color[] ROOFS =
        {
            new Color(0.55f, 0.2f, 0.18f),
            new Color(0.32f, 0.3f, 0.35f),
            new Color(0.25f, 0.35f, 0.42f),
        };

        private static System.Random _detailRandom;

        private static float CityWidth => BLOCKS_X * BLOCK_SIZE + (BLOCKS_X + 1) * STREET_WIDTH;
        private static float CityDepth => BLOCKS_Z * BLOCK_SIZE + (BLOCKS_Z + 1) * STREET_WIDTH;

        [MenuItem("Grimorio/Montar escena Ciudad")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            bool sceneExists = AssetDatabase.LoadAssetAtPath<SceneAsset>(SCENE_PATH) != null;
            if (sceneExists && !EditorUtility.DisplayDialog(
                    "Montar escena Ciudad",
                    $"Ya existe {SCENE_PATH}. ¿Regenerarla desde cero? Se pierden los cambios hechos a mano en esa escena.",
                    "Regenerar", "Cancelar"))
            {
                return;
            }

            BuildScene();
        }

        // Versión sin diálogos para automatizar desde el Unity CLI
        public static void BuildWithoutPrompts()
        {
            BuildScene();
        }

        private static void BuildScene()
        {
            BootstrapSceneBuilder.EnsureFolder("Assets/_Project", "Scenes");
            GraphicsQualitySetup.EnsureQualityLevels();

            // Los configs se cargan después de crear la escena (NewScene descarga assets sin usar)
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            PlayerConfig config = BootstrapSceneBuilder.GetOrCreateAsset<PlayerConfig>(BootstrapSceneBuilder.CONFIG_PATH);
            CameraConfig cameraConfig = BootstrapSceneBuilder.GetOrCreateAsset<CameraConfig>(BootstrapSceneBuilder.CAMERA_CONFIG_PATH);

            System.Random random = new System.Random(RANDOM_SEED);
            // Los detalles usan su propia semilla para que añadirlos no cambie el trazado ni los edificios
            _detailRandom = new System.Random(RANDOM_SEED + 1);
            Transform city = new GameObject("City").transform;

            CreateStreets(city);
            for (int x = 0; x < BLOCKS_X; x++)
            {
                for (int z = 0; z < BLOCKS_Z; z++)
                {
                    CreateBlock(city, new Vector2Int(x, z), random);
                }
            }
            CreateBoundaries(city);

            // Pasada 3: farolas, papeleras y pasos de cebra
            Vector3[] intersections = Intersections();
            CityProps.AddCrosswalks(city, intersections, STREET_WIDTH, CityWidth / 2f);
            CityProps.AddStreetLights(city, intersections, STREET_WIDTH, SIDEWALK_HEIGHT);

            // M2: NavMesh horneado con toda la ciudad ya montada, y los autómatas con sus rutas
            CityEnemies.Build(city);

            // El jugador aparece en el cruce central (0, 0), mirando hacia la torre
            PlayerMotor motor = BootstrapSceneBuilder.CreatePlayer(config);
            BootstrapSceneBuilder.SetupCamera(motor, cameraConfig);
            BootstrapSceneBuilder.CreateDebugOverlay(motor);

            // Pasada 4: noche, lluvia y posprocesado
            CityAtmosphere.Apply(motor.transform);

            // M2: gestor de percepción enlazado con el jugador y el panel F1
            CityEnemies.CreatePerception(motor);

            // Opciones provisionales: calidad gráfica (F2) y día/noche (F3)
            CreateEnvironmentOptions(city, motor);

            EditorSceneManager.SaveScene(scene, SCENE_PATH);
            AssetDatabase.SaveAssets();
            Debug.Log($"Grimorio: ciudad guardada en {SCENE_PATH} ({CityWidth} × {CityDepth} m).");
        }

        // Asfalto bajo toda la ciudad y líneas discontinuas en el centro de cada calle
        private static void CreateStreets(Transform city)
        {
            Transform streets = new GameObject("Streets").transform;
            streets.SetParent(city);

            GameObject asphalt = CreateBox("Asphalt", streets, new Vector3(0f, -0.1f, 0f),
                new Vector3(CityWidth, 0.2f, CityDepth), FlatMaterials.Get("City_Asphalt", ASPHALT, WET_ASPHALT_SMOOTHNESS));
            asphalt.isStatic = true;

            Material laneMaterial = FlatMaterials.Get("City_LaneMark", LANE_MARK);

            // Calles que corren a lo largo de Z (una por cada línea entre manzanas, en X)
            for (int i = 0; i <= BLOCKS_X; i++)
            {
                float x = StreetCenter(i, CityWidth);
                CreateDashes(streets, $"LanesZ_{i}", new Vector3(x, 0f, 0f), true, CityDepth, laneMaterial);
            }

            // Calles que corren a lo largo de X
            for (int i = 0; i <= BLOCKS_Z; i++)
            {
                float z = StreetCenter(i, CityDepth);
                CreateDashes(streets, $"LanesX_{i}", new Vector3(0f, 0f, z), false, CityWidth, laneMaterial);
            }
        }

        private static void CreateDashes(Transform parent, string name, Vector3 center, bool alongZ, float length, Material material)
        {
            Transform line = new GameObject(name).transform;
            line.SetParent(parent);

            float start = -length / 2f + DASH_LENGTH / 2f;
            for (float d = start; d < length / 2f; d += DASH_LENGTH + DASH_GAP)
            {
                Vector3 position = alongZ ? new Vector3(center.x, 0.005f, d) : new Vector3(d, 0.005f, center.z);
                Vector3 size = alongZ ? new Vector3(DASH_WIDTH, 0.01f, DASH_LENGTH) : new Vector3(DASH_LENGTH, 0.01f, DASH_WIDTH);
                GameObject dash = CreateBox("Dash", line, position, size, material);
                BootstrapSceneBuilder.RemoveCollider(dash);
            }
        }

        // Una manzana: losa de acera elevada y, encima, edificios, un parque o la torre
        private static void CreateBlock(Transform city, Vector2Int index, System.Random random)
        {
            Vector3 center = BlockCenter(index);
            Transform block = new GameObject($"Block_{index.x}_{index.y}").transform;
            block.SetParent(city);
            block.position = center;

            CreateBox("Sidewalk", block, new Vector3(center.x, SIDEWALK_HEIGHT / 2f, center.z),
                new Vector3(BLOCK_SIZE, SIDEWALK_HEIGHT, BLOCK_SIZE), FlatMaterials.Get("City_Sidewalk", SIDEWALK, WET_SIDEWALK_SMOOTHNESS));

            if (index == TOWER_BLOCK)
            {
                CreateTower(block, center);
                return;
            }

            if (System.Array.IndexOf(PARK_BLOCKS, index) >= 0)
            {
                CreatePark(block, center, random);
                return;
            }

            // 2 × 2 parcelas dentro del borde de acera
            float lot = BLOCK_SIZE - SIDEWALK_WIDTH * 2f;
            float parcel = lot / 2f;
            for (int px = 0; px < 2; px++)
            {
                for (int pz = 0; pz < 2; pz++)
                {
                    Vector3 parcelCenter = center + new Vector3((px - 0.5f) * parcel, 0f, (pz - 0.5f) * parcel);
                    // La puerta da a la calle más cercana en Z
                    float doorSide = pz == 0 ? -1f : 1f;
                    CreateBuilding(block, parcelCenter, doorSide, random);
                }
            }
        }

        private static void CreateBuilding(Transform block, Vector3 parcelCenter, float doorSide, System.Random random)
        {
            float width = Range(random, MIN_BUILDING_FOOTPRINT, MAX_BUILDING_FOOTPRINT);
            float depth = Range(random, MIN_BUILDING_FOOTPRINT, MAX_BUILDING_FOOTPRINT);
            float height = BUILDING_HEIGHTS[random.Next(BUILDING_HEIGHTS.Length)];
            int facade = random.Next(FACADES.Length);
            int roof = random.Next(ROOFS.Length);

            // Pegado al lado de la calle para que la fachada forme línea con la acera
            float parcel = (BLOCK_SIZE - SIDEWALK_WIDTH * 2f) / 2f;
            float pushZ = (parcel - depth) / 2f * doorSide;
            Vector3 basePosition = parcelCenter + new Vector3(0f, SIDEWALK_HEIGHT, pushZ);

            Transform building = new GameObject("Building").transform;
            building.SetParent(block);
            building.position = basePosition;

            CreateBox("Walls", building, basePosition + Vector3.up * (height / 2f),
                new Vector3(width, height, depth), FlatMaterials.Get($"City_Facade_{facade}", FACADES[facade]));

            GameObject roofBox = CreateBox("Roof", building, basePosition + Vector3.up * (height + ROOF_THICKNESS / 2f),
                new Vector3(width + ROOF_OVERHANG, ROOF_THICKNESS, depth + ROOF_OVERHANG), FlatMaterials.Get($"City_Roof_{roof}", ROOFS[roof]));
            BootstrapSceneBuilder.RemoveCollider(roofBox);

            GameObject door = CreateBox("Door", building,
                basePosition + new Vector3(0f, DOOR_SIZE.y / 2f, (depth / 2f + DOOR_SIZE.z / 2f) * doorSide),
                DOOR_SIZE, FlatMaterials.Get("City_Door", DOOR));
            BootstrapSceneBuilder.RemoveCollider(door);

            // Pasada 2: ventanas y cornisas
            CityFacades.AddBuildingDetails(building, width, depth, height, doorSide, _detailRandom);

            // Pasada 3: letrero de neón en algunas plantas bajas
            CityProps.AddNeonSign(building, width, depth, doorSide, _detailRandom);
        }

        // La torre de Vértice: alta, fría y corporativa, visible desde cualquier calle
        private static void CreateTower(Transform block, Vector3 center)
        {
            Transform tower = new GameObject("VerticeTower").transform;
            tower.SetParent(block);
            Vector3 basePosition = center + Vector3.up * SIDEWALK_HEIGHT;
            tower.position = basePosition;

            Material glass = FlatMaterials.Get("City_TowerGlass", TOWER_GLASS);
            Material frame = FlatMaterials.Get("City_TowerFrame", TOWER_FRAME);

            // Pasada 5: planta baja jugable (vestíbulo, oficinas, pasarela, servidores)
            TowerInterior.Build(tower, glass, frame);

            // El fuste arranca encima del forjado del vestíbulo
            float shaftBase = TowerInterior.LOBBY_HEIGHT + TowerInterior.SLAB_THICKNESS;
            float shaftHeight = TOWER_HEIGHT - shaftBase;
            CreateBox("Shaft", tower, basePosition + Vector3.up * (shaftBase + shaftHeight / 2f),
                new Vector3(TOWER_FOOTPRINT, shaftHeight, TOWER_FOOTPRINT), glass);
            GameObject crown = CreateBox("Crown", tower, basePosition + Vector3.up * (TOWER_HEIGHT + 3f),
                new Vector3(TOWER_FOOTPRINT * 0.6f, 6f, TOWER_FOOTPRINT * 0.6f), frame);
            BootstrapSceneBuilder.RemoveCollider(crown);

            CityFacades.AddTowerBands(tower, TOWER_FOOTPRINT, shaftBase, TOWER_HEIGHT);
        }

        private static void CreatePark(Transform block, Vector3 center, System.Random random)
        {
            float lot = BLOCK_SIZE - SIDEWALK_WIDTH * 2f;
            GameObject grass = CreateBox("Grass", block, center + Vector3.up * (SIDEWALK_HEIGHT + 0.01f),
                new Vector3(lot, 0.02f, lot), FlatMaterials.Get("City_Grass", GRASS));
            BootstrapSceneBuilder.RemoveCollider(grass);

            Material trunk = FlatMaterials.Get("City_Trunk", TRUNK);
            Material canopy = FlatMaterials.Get("City_Canopy", CANOPY);

            for (int i = 0; i < TREES_PER_PARK; i++)
            {
                float x = Range(random, -lot / 2f + 2f, lot / 2f - 2f);
                float z = Range(random, -lot / 2f + 2f, lot / 2f - 2f);
                float scale = Range(random, 0.8f, 1.3f);
                Vector3 basePosition = center + new Vector3(x, SIDEWALK_HEIGHT, z);

                Transform tree = new GameObject("Tree").transform;
                tree.SetParent(block);
                tree.position = basePosition;

                CreateBox("Trunk", tree, basePosition + Vector3.up * (1.5f * scale),
                    new Vector3(0.4f, 3f, 0.4f) * scale, trunk);
                GameObject top = CreateBox("Canopy", tree, basePosition + Vector3.up * (3.8f * scale),
                    Vector3.one * (2.8f * scale), canopy);
                top.transform.rotation = Quaternion.Euler(0f, Range(random, 0f, 90f), 0f);
                BootstrapSceneBuilder.RemoveCollider(top);
            }

            CityProps.AddParkBenches(block, center, lot, SIDEWALK_HEIGHT + 0.02f, _detailRandom);
        }

        // Calidad gráfica (F2) y día/noche (F3), enlazados con la lluvia, el sol y las farolas
        private static void CreateEnvironmentOptions(Transform city, PlayerMotor motor)
        {
            EnvironmentConfig environment = BootstrapSceneBuilder.GetOrCreateAsset<EnvironmentConfig>(ENVIRONMENT_CONFIG_PATH);
            InputReader input = motor.GetComponent<InputReader>();
            RainController rain = motor.GetComponentInChildren<RainController>();

            Light sun = null;
            foreach (Light light in Object.FindObjectsByType<Light>())
            {
                if (light.type == LightType.Directional)
                {
                    sun = light;
                    break;
                }
            }

            GameObject options = new GameObject("EnvironmentOptions");

            GraphicsQuality quality = options.AddComponent<GraphicsQuality>();
            SetRef(quality, "_config", environment);
            SetRef(quality, "_input", input);
            SetRef(quality, "_rain", rain);

            DayNightController dayNight = options.AddComponent<DayNightController>();
            SetRef(dayNight, "_config", environment);
            SetRef(dayNight, "_input", input);
            SetRef(dayNight, "_sun", sun);
            SetRef(dayNight, "_streetLights", city.Find("StreetLights"));
            SetRef(dayNight, "_rain", rain);
        }

        private static void SetRef(Object target, string field, Object value)
        {
            SerializedObject serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // Centros de todos los cruces de calles
        private static Vector3[] Intersections()
        {
            Vector3[] result = new Vector3[(BLOCKS_X + 1) * (BLOCKS_Z + 1)];
            int n = 0;
            for (int i = 0; i <= BLOCKS_X; i++)
            {
                for (int j = 0; j <= BLOCKS_Z; j++)
                {
                    result[n++] = new Vector3(StreetCenter(i, CityWidth), 0f, StreetCenter(j, CityDepth));
                }
            }
            return result;
        }

        // Muros invisibles en el borde exterior para no caerse del mapa
        private static void CreateBoundaries(Transform city)
        {
            Transform bounds = new GameObject("Boundaries").transform;
            bounds.SetParent(city);

            float halfW = CityWidth / 2f;
            float halfD = CityDepth / 2f;
            Vector3[] positions =
            {
                new Vector3(0f, BOUNDARY_HEIGHT / 2f, halfD + 0.5f),
                new Vector3(0f, BOUNDARY_HEIGHT / 2f, -halfD - 0.5f),
                new Vector3(halfW + 0.5f, BOUNDARY_HEIGHT / 2f, 0f),
                new Vector3(-halfW - 0.5f, BOUNDARY_HEIGHT / 2f, 0f),
            };
            Vector3[] sizes =
            {
                new Vector3(CityWidth + 2f, BOUNDARY_HEIGHT, 1f),
                new Vector3(CityWidth + 2f, BOUNDARY_HEIGHT, 1f),
                new Vector3(1f, BOUNDARY_HEIGHT, CityDepth + 2f),
                new Vector3(1f, BOUNDARY_HEIGHT, CityDepth + 2f),
            };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.name = $"Boundary_{i}";
                wall.transform.SetParent(bounds);
                wall.transform.position = positions[i];
                wall.transform.localScale = sizes[i];
                Object.DestroyImmediate(wall.GetComponent<MeshRenderer>());
            }
        }

        internal static GameObject CreateBox(string name, Transform parent, Vector3 position, Vector3 size, Material material)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent);
            box.transform.position = position;
            box.transform.localScale = size;
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
            return box;
        }

        // Centro de la calle número i (0 = borde exterior) a lo largo de un eje de longitud total "length"
        private static float StreetCenter(int i, float length)
        {
            return -length / 2f + STREET_WIDTH / 2f + i * (BLOCK_SIZE + STREET_WIDTH);
        }

        private static Vector3 BlockCenter(Vector2Int index)
        {
            float x = -CityWidth / 2f + STREET_WIDTH + BLOCK_SIZE / 2f + index.x * (BLOCK_SIZE + STREET_WIDTH);
            float z = -CityDepth / 2f + STREET_WIDTH + BLOCK_SIZE / 2f + index.y * (BLOCK_SIZE + STREET_WIDTH);
            return new Vector3(x, 0f, z);
        }

        private static float Range(System.Random random, float min, float max)
        {
            return min + (float)random.NextDouble() * (max - min);
        }
    }
}
