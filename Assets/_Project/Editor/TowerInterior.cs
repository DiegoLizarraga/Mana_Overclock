using UnityEngine;

namespace Grimorio.EditorTools
{
    // Pasada 5 de la ciudad: planta baja jugable de la torre de Vértice (GDD 10).
    // Vestíbulo a doble altura con entrada al sur, recepción, pilares, fuente (agua para Mojado),
    // oficinas, escalera a una pasarela elevada y sala de servidores con el núcleo de datos (objetivo).
    // Coordenadas locales: origen en el centro de la base de la torre; −Z es la fachada de entrada.
    public static class TowerInterior
    {
        public const float LOBBY_SIZE = 20f;
        public const float LOBBY_HEIGHT = 8f;
        public const float SLAB_THICKNESS = 0.4f;

        private const float WALL = 0.4f;
        private const float ENTRANCE_WIDTH = 4f;
        private const float ENTRANCE_HEIGHT = 4f;

        // Pasarela y escalera (peldaños de 0.25 m: el CharacterController sube hasta 0.3)
        private const float WALKWAY_HEIGHT = 4f;
        private const float WALKWAY_DEPTH = 3.1f;
        private const float WALKWAY_EAST_END = 2.5f;
        private const float STEP_HEIGHT = 0.25f;
        private const float STEP_DEPTH = 0.35f;
        private const float STAIR_WIDTH = 1.5f;
        private const float STAIR_START_Z = 0.9f;
        private const float RAILING_HEIGHT = 1f;

        // Sala de servidores (esquina noreste)
        private const float SERVER_WEST_X = 3f;
        private const float SERVER_SOUTH_Z = 1f;
        private const float SERVER_HEIGHT = 4f;
        private const float SERVER_DOOR_FROM = 4f;
        private const float SERVER_DOOR_TO = 5.6f;

        // Luces
        private const float LOBBY_LIGHT_INTENSITY = 15f;
        private const float LOBBY_LIGHT_RANGE = 12f;
        private const float CORE_LIGHT_INTENSITY = 8f;
        private const float CORE_LIGHT_RANGE = 6f;

        private static readonly Color FLOOR = new Color(0.72f, 0.74f, 0.78f);
        private static readonly Color DESK = new Color(0.88f, 0.9f, 0.92f);
        private static readonly Color STONE = new Color(0.55f, 0.57f, 0.6f);
        private static readonly Color WATER = new Color(0.2f, 0.45f, 0.7f);
        private static readonly Color RACK = new Color(0.12f, 0.13f, 0.15f);
        private static readonly Color LED = new Color(0.2f, 1f, 0.45f);
        private static readonly Color SCREEN = new Color(0.3f, 0.85f, 1f);
        private static readonly Color CORE = new Color(0.25f, 0.95f, 1f);
        private static readonly Color CHAIR = new Color(0.2f, 0.22f, 0.26f);
        private static readonly Color INTERIOR_LIGHT = new Color(1f, 0.95f, 0.85f);

        private static Transform _root;

        public static void Build(Transform tower, Material wallMaterial, Material frameMaterial)
        {
            _root = new GameObject("Interior").transform;
            _root.SetParent(tower, false);

            Material floor = FlatMaterials.Get("Tower_Floor", FLOOR, 0.7f);
            Material desk = FlatMaterials.Get("Tower_Desk", DESK);
            Material stone = FlatMaterials.Get("Tower_Stone", STONE);

            BuildShell(wallMaterial, frameMaterial, floor);
            BuildReception(desk, frameMaterial, stone);
            BuildOffices(desk);
            BuildWalkway(frameMaterial, stone);
            BuildServerRoom(wallMaterial, frameMaterial);
            BuildLights();
        }

        // Muros con hueco de entrada al sur, suelo pulido y forjado que sostiene el fuste de la torre
        private static void BuildShell(Material wall, Material frame, Material floor)
        {
            float half = LOBBY_SIZE / 2f;
            float inner = half - WALL;
            float y = LOBBY_HEIGHT / 2f;

            Box("Floor", new Vector3(0f, 0.025f, 0f), new Vector3(inner * 2f, 0.05f, inner * 2f), floor, true);
            Box("WallNorth", new Vector3(0f, y, half - WALL / 2f), new Vector3(LOBBY_SIZE, LOBBY_HEIGHT, WALL), wall, true);
            Box("WallEast", new Vector3(half - WALL / 2f, y, 0f), new Vector3(WALL, LOBBY_HEIGHT, LOBBY_SIZE), wall, true);
            Box("WallWest", new Vector3(-half + WALL / 2f, y, 0f), new Vector3(WALL, LOBBY_HEIGHT, LOBBY_SIZE), wall, true);

            float segment = (LOBBY_SIZE - ENTRANCE_WIDTH) / 2f;
            float segmentX = ENTRANCE_WIDTH / 2f + segment / 2f;
            float southZ = -half + WALL / 2f;
            Box("WallSouthWest", new Vector3(-segmentX, y, southZ), new Vector3(segment, LOBBY_HEIGHT, WALL), wall, true);
            Box("WallSouthEast", new Vector3(segmentX, y, southZ), new Vector3(segment, LOBBY_HEIGHT, WALL), wall, true);
            float lintel = LOBBY_HEIGHT - ENTRANCE_HEIGHT;
            Box("Lintel", new Vector3(0f, ENTRANCE_HEIGHT + lintel / 2f, southZ), new Vector3(ENTRANCE_WIDTH, lintel, WALL), frame, true);

            Box("Ceiling", new Vector3(0f, LOBBY_HEIGHT + SLAB_THICKNESS / 2f, 0f),
                new Vector3(LOBBY_SIZE, SLAB_THICKNESS, LOBBY_SIZE), frame, true);

            // Rótulo de Vértice sobre la entrada, por fuera
            Box("VerticeSign", new Vector3(0f, ENTRANCE_HEIGHT + 1.2f, -half - 0.15f), new Vector3(6f, 0.8f, 0.2f),
                FlatMaterials.GetEmissive("Tower_Sign", CORE, 1.8f), false);
        }

        private static void BuildReception(Material desk, Material frame, Material stone)
        {
            Box("ReceptionDesk", new Vector3(0f, 0.55f, -3.5f), new Vector3(4f, 1.1f, 1f), desk, true);
            Box("ReceptionScreen", new Vector3(0f, 1.35f, -3.2f), new Vector3(0.8f, 0.5f, 0.05f),
                FlatMaterials.GetEmissive("Tower_Screen", SCREEN, 1.1f), false);

            Box("PillarWest", new Vector3(-6f, LOBBY_HEIGHT / 2f, -2f), new Vector3(0.8f, LOBBY_HEIGHT, 0.8f), frame, true);
            Box("PillarEast", new Vector3(6f, LOBBY_HEIGHT / 2f, -2f), new Vector3(0.8f, LOBBY_HEIGHT, 0.8f), frame, true);

            // Fuente: pila de piedra con agua (sirve para el estado Mojado, GDD 6.4)
            Box("FountainBasin", new Vector3(-5f, 0.25f, -6.5f), new Vector3(3f, 0.5f, 3f), stone, true);
            Box("FountainWater", new Vector3(-5f, 0.5f, -6.5f), new Vector3(2.6f, 0.04f, 2.6f),
                FlatMaterials.Get("Tower_Water", WATER, 0.9f), false);
            Box("FountainSpout", new Vector3(-5f, 0.9f, -6.5f), new Vector3(0.3f, 0.8f, 0.3f), stone, false);
        }

        // Puestos de oficina en la zona oeste: mesa, pantalla encendida y silla
        private static void BuildOffices(Material desk)
        {
            Material screen = FlatMaterials.GetEmissive("Tower_Screen", SCREEN, 1.1f);
            Material chair = FlatMaterials.Get("Tower_Chair", CHAIR);
            float[] rows = { -0.5f, 2.2f, 4.9f };

            foreach (float z in rows)
            {
                foreach (float x in new[] { -5.8f, -3.4f })
                {
                    Box("Desk", new Vector3(x, 0.375f, z), new Vector3(1.6f, 0.75f, 0.8f), desk, true);
                    Box("Monitor", new Vector3(x, 1.0f, z + 0.3f), new Vector3(0.7f, 0.45f, 0.05f), screen, false);
                    Box("Chair", new Vector3(x, 0.25f, z - 0.75f), new Vector3(0.5f, 0.5f, 0.5f), chair, true);
                }
            }
        }

        // Pasarela a 4 m junto al muro norte, con barandilla, y escalera pegada al muro oeste
        private static void BuildWalkway(Material frame, Material stone)
        {
            float half = LOBBY_SIZE / 2f - WALL;
            float westX = -half;
            float length = WALKWAY_EAST_END - westX;
            float southZ = half - WALKWAY_DEPTH;

            Box("Walkway", new Vector3(westX + length / 2f, WALKWAY_HEIGHT - 0.15f, half - WALKWAY_DEPTH / 2f),
                new Vector3(length, 0.3f, WALKWAY_DEPTH), frame, true);

            // Barandilla con hueco donde llega la escalera
            float railFrom = westX + STAIR_WIDTH;
            float railLength = WALKWAY_EAST_END - railFrom;
            Box("RailingSouth", new Vector3(railFrom + railLength / 2f, WALKWAY_HEIGHT + RAILING_HEIGHT / 2f, southZ),
                new Vector3(railLength, RAILING_HEIGHT, 0.08f), stone, true);
            Box("RailingEast", new Vector3(WALKWAY_EAST_END, WALKWAY_HEIGHT + RAILING_HEIGHT / 2f, half - WALKWAY_DEPTH / 2f),
                new Vector3(0.08f, RAILING_HEIGHT, WALKWAY_DEPTH), stone, true);

            // Peldaños macizos hasta el suelo para que no queden huecos debajo
            int steps = Mathf.RoundToInt(WALKWAY_HEIGHT / STEP_HEIGHT);
            float stairX = westX + STAIR_WIDTH / 2f;
            for (int i = 0; i < steps; i++)
            {
                float top = (i + 1) * STEP_HEIGHT;
                float z = STAIR_START_Z + i * STEP_DEPTH + STEP_DEPTH / 2f;
                Box($"Step_{i}", new Vector3(stairX, top / 2f, z), new Vector3(STAIR_WIDTH, top, STEP_DEPTH), stone, true);
            }
        }

        // Sala de servidores cerrada con una puerta, racks con LEDs y el núcleo de datos
        private static void BuildServerRoom(Material wall, Material frame)
        {
            float half = LOBBY_SIZE / 2f - WALL;
            float y = SERVER_HEIGHT / 2f;

            // Muro sur con hueco de puerta
            float westSegment = SERVER_DOOR_FROM - SERVER_WEST_X;
            float eastSegment = half - SERVER_DOOR_TO;
            Box("ServerWallSouthA", new Vector3(SERVER_WEST_X + westSegment / 2f, y, SERVER_SOUTH_Z),
                new Vector3(westSegment, SERVER_HEIGHT, 0.3f), wall, true);
            Box("ServerWallSouthB", new Vector3(SERVER_DOOR_TO + eastSegment / 2f, y, SERVER_SOUTH_Z),
                new Vector3(eastSegment, SERVER_HEIGHT, 0.3f), wall, true);
            float doorLintel = SERVER_HEIGHT - 2.4f;
            Box("ServerDoorLintel", new Vector3((SERVER_DOOR_FROM + SERVER_DOOR_TO) / 2f, 2.4f + doorLintel / 2f, SERVER_SOUTH_Z),
                new Vector3(SERVER_DOOR_TO - SERVER_DOOR_FROM, doorLintel, 0.3f), wall, true);

            float depth = half - SERVER_SOUTH_Z;
            Box("ServerWallWest", new Vector3(SERVER_WEST_X, y, SERVER_SOUTH_Z + depth / 2f),
                new Vector3(0.3f, SERVER_HEIGHT, depth), wall, true);
            float width = half - SERVER_WEST_X;
            Box("ServerCeiling", new Vector3(SERVER_WEST_X + width / 2f, SERVER_HEIGHT + 0.15f, SERVER_SOUTH_Z + depth / 2f),
                new Vector3(width, 0.3f, depth), frame, true);

            Material rack = FlatMaterials.Get("Tower_Rack", RACK);
            Material led = FlatMaterials.GetEmissive("Tower_Led", LED, 1.4f);
            foreach (float z in new[] { 4.5f, 7.5f })
            {
                foreach (float x in new[] { 4.6f, 5.6f, 6.6f })
                {
                    Box("Rack", new Vector3(x, 1.1f, z), new Vector3(0.8f, 2.2f, 0.6f), rack, true);
                    Box("RackLeds", new Vector3(x, 1.6f, z - 0.31f), new Vector3(0.6f, 0.06f, 0.02f), led, false);
                    Box("RackLeds", new Vector3(x, 1.2f, z - 0.31f), new Vector3(0.6f, 0.06f, 0.02f), led, false);
                }
            }

            // El núcleo de datos: el objetivo del Recinto (GDD 10)
            Box("CorePedestal", new Vector3(8.4f, 0.5f, 2.6f), new Vector3(0.8f, 1f, 0.8f), frame, true);
            Box("DataCore", new Vector3(8.4f, 1.3f, 2.6f), new Vector3(0.5f, 0.5f, 0.5f),
                FlatMaterials.GetEmissive("Tower_Core", CORE, 2.2f), false);
            AddLight("CoreLight", new Vector3(8.4f, 2.2f, 2.6f), CORE, CORE_LIGHT_INTENSITY, CORE_LIGHT_RANGE);
        }

        private static void BuildLights()
        {
            AddLight("LobbyLightSouth", new Vector3(0f, 7f, -5f), INTERIOR_LIGHT, LOBBY_LIGHT_INTENSITY, LOBBY_LIGHT_RANGE);
            AddLight("LobbyLightCenter", new Vector3(-2f, 7f, 2f), INTERIOR_LIGHT, LOBBY_LIGHT_INTENSITY, LOBBY_LIGHT_RANGE);
            AddLight("UnderWalkway", new Vector3(-5f, 3.3f, 8f), INTERIOR_LIGHT, LOBBY_LIGHT_INTENSITY * 0.4f, LOBBY_LIGHT_RANGE * 0.6f);
        }

        private static void Box(string name, Vector3 localPosition, Vector3 size, Material material, bool keepCollider)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(_root, false);
            box.transform.localPosition = localPosition;
            box.transform.localScale = size;
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
            if (!keepCollider)
            {
                BootstrapSceneBuilder.RemoveCollider(box);
            }
        }

        private static void AddLight(string name, Vector3 localPosition, Color color, float intensity, float range)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(_root, false);
            go.transform.localPosition = localPosition;
            Light light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
        }
    }
}
