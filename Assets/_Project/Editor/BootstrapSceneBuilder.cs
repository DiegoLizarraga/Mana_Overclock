using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Grimorio.EditorTools
{
    // Monta la escena de pruebas Bootstrap desde el menú Grimorio → Montar escena Bootstrap.
    // La escena la crea y la guarda Unity con su API: nunca se escribe el .unity como texto.
    // Se puede repetir: si algo sale mal, se vuelve a pulsar el menú y la escena se regenera.
    public static class BootstrapSceneBuilder
    {
        private const string DATA_FOLDER = "Assets/_Project/Data";
        private const string SCENES_FOLDER = "Assets/_Project/Scenes";
        internal const string CONFIG_PATH = DATA_FOLDER + "/PlayerConfig.asset";
        internal const string CAMERA_CONFIG_PATH = DATA_FOLDER + "/CameraConfig.asset";
        private const string SPARK_PATH = DATA_FOLDER + "/Spell_Chispa.asset";
        private const string WHISPER_PATH = DATA_FOLDER + "/Spell_Susurro.asset";
        private const float CROSSHAIR_SIZE = 10f;   // píxeles a 1080p
        private static readonly Color SPARK_COLOR = new Color(1f, 0.78f, 0.35f);
        private const float SPARK_EMISSION = 3f;
        private static readonly Color ARC_COLOR = new Color(0.45f, 0.75f, 1f);
        private const float ARC_EMISSION = 4f;
        private const string SCENE_PATH = SCENES_FOLDER + "/Bootstrap.unity";

        // Geometría de la escena de pruebas (es escenario, no números de diseño del juego)
        private const float FLOOR_SCALE = 5f;              // Plane de 10 m × 5 = 50 m de lado
        private const float CUBE_SIZE = 2f;
        private const float CUBE_OFFSET = 6f;
        private static readonly Vector3 RAMP_POSITION = new Vector3(0f, 1.37f, 10f);
        private static readonly Vector3 RAMP_ROTATION = new Vector3(-20f, 0f, 0f);
        private static readonly Vector3 RAMP_SCALE = new Vector3(3f, 0.3f, 8f);

        // Techo bajo para probar agacharse: la parte de abajo queda a 1.4 m, entre la altura
        // agachado (1.1) y de pie (1.8). Agachado cabes; de pie no.
        private static readonly Vector3 LOW_CEILING_POSITION = new Vector3(-12f, 1.5f, 0f);
        private static readonly Vector3 LOW_CEILING_SCALE = new Vector3(4f, 0.2f, 4f);

        // Cuerpo del jugador. La altura sale de PlayerConfig; el radio es de la cápsula de pruebas.
        private const float PLAYER_RADIUS = 0.3f;
        private const float PLAYER_SPAWN_Y = 0.05f;

        // Personaje provisional (GDD 13): adolescente con sudadera de capucha gris, low-poly de
        // colores planos, hecho con cubos. Las piezas están medidas para una altura de 1.8 m
        // con el origen del cuerpo en su centro; si la altura de PlayerConfig cambia, se escala entero.
        // Son valores de arte provisional, no números de diseño del juego.
        private const float CHARACTER_REFERENCE_HEIGHT = 1.8f;

        private static readonly Color HOODIE_COLOR = new Color(0.52f, 0.53f, 0.55f);
        private static readonly Color HOOD_COLOR = new Color(0.42f, 0.43f, 0.45f);
        private static readonly Color SKIN_COLOR = new Color(0.86f, 0.66f, 0.52f);
        private static readonly Color JEANS_COLOR = new Color(0.16f, 0.19f, 0.28f);
        private static readonly Color SHOES_COLOR = new Color(0.12f, 0.12f, 0.13f);

        private struct BodyPart
        {
            public string Name;
            public Vector3 Position;   // relativa al centro del cuerpo (0.9 m sobre los pies)
            public Vector3 Size;
            public string Material;

            public BodyPart(string name, Vector3 position, Vector3 size, string material)
            {
                Name = name;
                Position = position;
                Size = size;
                Material = material;
            }
        }

        private static readonly BodyPart[] CHARACTER_PARTS =
        {
            new BodyPart("Shoe_L", new Vector3(-0.1f, -0.86f, 0.03f), new Vector3(0.17f, 0.08f, 0.26f), "Shoes"),
            new BodyPart("Shoe_R", new Vector3(0.1f, -0.86f, 0.03f), new Vector3(0.17f, 0.08f, 0.26f), "Shoes"),
            new BodyPart("Leg_L", new Vector3(-0.1f, -0.46f, 0f), new Vector3(0.16f, 0.74f, 0.18f), "Jeans"),
            new BodyPart("Leg_R", new Vector3(0.1f, -0.46f, 0f), new Vector3(0.16f, 0.74f, 0.18f), "Jeans"),
            new BodyPart("Torso", new Vector3(0f, 0.2f, 0f), new Vector3(0.48f, 0.62f, 0.28f), "Hoodie"),
            new BodyPart("Pocket", new Vector3(0f, 0.03f, 0.145f), new Vector3(0.3f, 0.14f, 0.02f), "Hood"),
            new BodyPart("Arm_L", new Vector3(-0.31f, 0.18f, 0f), new Vector3(0.13f, 0.6f, 0.15f), "Hoodie"),
            new BodyPart("Arm_R", new Vector3(0.31f, 0.18f, 0f), new Vector3(0.13f, 0.6f, 0.15f), "Hoodie"),
            new BodyPart("Hand_L", new Vector3(-0.31f, -0.17f, 0f), new Vector3(0.1f, 0.1f, 0.11f), "Skin"),
            new BodyPart("Hand_R", new Vector3(0.31f, -0.17f, 0f), new Vector3(0.1f, 0.1f, 0.11f), "Skin"),
            new BodyPart("Head", new Vector3(0f, 0.67f, 0.01f), new Vector3(0.24f, 0.27f, 0.25f), "Skin"),
            // La capucha envuelve la cabeza por arriba, los lados y detrás; la cara queda al frente
            new BodyPart("Hood", new Vector3(0f, 0.7f, -0.035f), new Vector3(0.31f, 0.34f, 0.28f), "Hood"),
            new BodyPart("HoodBack", new Vector3(0f, 0.5f, -0.13f), new Vector3(0.34f, 0.14f, 0.08f), "Hood"),
        };


        [MenuItem("Grimorio/Montar escena Bootstrap")]
        public static void Build()
        {
            // Si hay una escena abierta con cambios, Unity pregunta si guardarla
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            bool sceneExists = AssetDatabase.LoadAssetAtPath<SceneAsset>(SCENE_PATH) != null;
            if (sceneExists && !EditorUtility.DisplayDialog(
                    "Montar escena Bootstrap",
                    $"Ya existe {SCENE_PATH}. ¿Regenerarla desde cero? Se pierden los cambios hechos a mano en esa escena.",
                    "Regenerar", "Cancelar"))
            {
                return;
            }

            BuildScene();
        }

        // Versión sin diálogos para automatizar desde el Unity CLI (unity command script eval).
        // Regenera la escena siempre y descarta los cambios sin guardar de la escena abierta.
        public static void BuildWithoutPrompts()
        {
            BuildScene();
        }

        private static void BuildScene()
        {
            EnsureFolder("Assets/_Project", "Data");
            EnsureFolder("Assets/_Project", "Scenes");

            // Los configs se cargan DESPUÉS de crear la escena: NewScene descarga los assets sin usar
            // y una referencia obtenida antes quedaría nula.
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            PlayerConfig config = GetOrCreateAsset<PlayerConfig>(CONFIG_PATH);
            CameraConfig cameraConfig = GetOrCreateAsset<CameraConfig>(CAMERA_CONFIG_PATH);

            CreateEnvironment();
            PlayerMotor motor = CreatePlayer(config);
            SetupCamera(motor, cameraConfig);
            CreateDebugOverlay(motor);

            EditorSceneManager.SaveScene(scene, SCENE_PATH);
            Debug.Log($"Grimorio: escena guardada en {SCENE_PATH}.");
        }

        // Carga el asset si existe; si no, lo crea con los valores por defecto del script (los del GDD)
        internal static T GetOrCreateAsset<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            Debug.Log($"Grimorio: creado {path}.");
            return asset;
        }

        private static void CreateEnvironment()
        {
            GameObject environment = new GameObject("Environment");

            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Floor";
            floor.transform.SetParent(environment.transform);
            floor.transform.localScale = Vector3.one * FLOOR_SCALE;

            float cubeY = CUBE_SIZE / 2f;
            Vector3[] cubePositions =
            {
                new Vector3(CUBE_OFFSET, cubeY, CUBE_OFFSET),
                new Vector3(-CUBE_OFFSET, cubeY, CUBE_OFFSET),
                new Vector3(CUBE_OFFSET, cubeY, -CUBE_OFFSET),
                new Vector3(-CUBE_OFFSET, cubeY, -CUBE_OFFSET),
            };

            for (int i = 0; i < cubePositions.Length; i++)
            {
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.name = $"RefCube_{i + 1}";
                cube.transform.SetParent(environment.transform);
                cube.transform.position = cubePositions[i];
                cube.transform.localScale = Vector3.one * CUBE_SIZE;
            }

            GameObject ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ramp.name = "Ramp";
            ramp.transform.SetParent(environment.transform);
            ramp.transform.position = RAMP_POSITION;
            ramp.transform.eulerAngles = RAMP_ROTATION;
            ramp.transform.localScale = RAMP_SCALE;

            GameObject lowCeiling = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lowCeiling.name = "LowCeiling";
            lowCeiling.transform.SetParent(environment.transform);
            lowCeiling.transform.position = LOW_CEILING_POSITION;
            lowCeiling.transform.localScale = LOW_CEILING_SCALE;
        }

        internal static PlayerMotor CreatePlayer(PlayerConfig config)
        {
            GameObject player = new GameObject("Player");
            player.tag = "Player";   // la cámara (Deoccluder) ignora lo que lleve esta etiqueta
            player.transform.position = new Vector3(0f, PLAYER_SPAWN_Y, 0f);

            float height = config.StandingHeight;

            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = height;
            controller.radius = PLAYER_RADIUS;
            controller.center = new Vector3(0f, height / 2f, 0f);

            // Cuerpo visible: PlayerMotor escala este nodo en vertical al agacharse
            Transform body = CreateCharacter(player.transform, height);

            InputReader input = player.AddComponent<InputReader>();
            PlayerMotor motor = player.AddComponent<PlayerMotor>();
            SetReference(motor, "_config", config);
            SetReference(motor, "_input", input);
            SetReference(motor, "_body", body);

            // M2: cuánto te ve el mundo (luz × postura × movimiento)
            PlayerVisibility visibility = player.AddComponent<PlayerVisibility>();
            SetReference(visibility, "_config", config);
            SetReference(visibility, "_motor", motor);

            // M2: los pasos hacen ruido
            PlayerFootsteps footsteps = player.AddComponent<PlayerFootsteps>();
            SetReference(footsteps, "_config", config);
            SetReference(footsteps, "_motor", motor);

            // M3: maná
            PlayerMana mana = player.AddComponent<PlayerMana>();
            SetReference(mana, "_config", config);

            // M3: lanzar hechizos (espacio 1 Chispa, espacio 2 Susurro)
            SpellCaster caster = player.AddComponent<SpellCaster>();
            SetReference(caster, "_config", config);
            SetReference(caster, "_sparkMaterial", FlatMaterials.GetEmissive("Spell_Spark", SPARK_COLOR, SPARK_EMISSION));
            SetReference(caster, "_arcMaterial", FlatMaterials.GetEmissive("Spell_Arc", ARC_COLOR, ARC_EMISSION));
            PlayerSpellcaster spellcaster = player.AddComponent<PlayerSpellcaster>();
            SetReference(spellcaster, "_config", config);
            SetReference(spellcaster, "_input", input);
            SetReference(spellcaster, "_mana", mana);
            SetReference(spellcaster, "_caster", caster);
            SetReferenceArray(spellcaster, "_slots", new Object[]
            {
                GetOrCreateSpell(SPARK_PATH, "Chispa", SpellEffect.Spark, 8f, 15f, 8f),
                GetOrCreateSpell(WHISPER_PATH, "Susurro", SpellEffect.Whisper, 10f, 20f, 10f),
            });

            return motor;
        }

        // Crea el asset del hechizo con los valores del GDD 7 solo la primera vez;
        // después se respetan los ajustes hechos a mano en el asset
        internal static SpellData GetOrCreateSpell(string path, string displayName, SpellEffect effect, float cost, float range,
            float effectNoiseRadius)
        {
            SpellData spell = AssetDatabase.LoadAssetAtPath<SpellData>(path);
            if (spell != null)
            {
                return spell;
            }

            spell = GetOrCreateAsset<SpellData>(path);
            SerializedObject serialized = new SerializedObject(spell);
            serialized.FindProperty("_displayName").stringValue = displayName;
            serialized.FindProperty("_effect").enumValueIndex = (int)effect;
            serialized.FindProperty("_cost").floatValue = cost;
            serialized.FindProperty("_range").floatValue = range;
            serialized.FindProperty("_effectNoiseRadius").floatValue = effectNoiseRadius;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            return spell;
        }

        private static void SetReferenceArray(Object target, string fieldName, Object[] values)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(fieldName);
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // Monta el adolescente provisional con cubos de colores planos.
        // La cara (color piel) mira hacia +Z, que es el "adelante" del jugador.
        private static Transform CreateCharacter(Transform parent, float height)
        {
            GameObject body = new GameObject("Body");
            body.transform.SetParent(parent, false);
            body.transform.localPosition = new Vector3(0f, height / 2f, 0f);
            body.transform.localScale = Vector3.one * (height / CHARACTER_REFERENCE_HEIGHT);

            foreach (BodyPart part in CHARACTER_PARTS)
            {
                GameObject piece = GameObject.CreatePrimitive(PrimitiveType.Cube);
                piece.name = part.Name;
                piece.transform.SetParent(body.transform, false);
                piece.transform.localPosition = part.Position;
                piece.transform.localScale = part.Size;
                piece.GetComponent<MeshRenderer>().sharedMaterial = GetCharacterMaterial(part.Material);
                RemoveCollider(piece);
            }

            return body.transform;
        }

        private static Material GetCharacterMaterial(string name)
        {
            Color color = name switch
            {
                "Hoodie" => HOODIE_COLOR,
                "Hood" => HOOD_COLOR,
                "Skin" => SKIN_COLOR,
                "Jeans" => JEANS_COLOR,
                _ => SHOES_COLOR,
            };

            return FlatMaterials.Get($"Character_{name}", color);
        }

        internal static void SetupCamera(PlayerMotor motor, CameraConfig cameraConfig)
        {
            Camera camera = Object.FindAnyObjectByType<Camera>();
            if (camera == null)
            {
                Debug.LogError("Grimorio: la escena nueva no tiene cámara.");
                return;
            }

            // La cámara real la mueve Cinemachine a través del Brain
            if (camera.GetComponent<CinemachineBrain>() == null)
            {
                camera.gameObject.AddComponent<CinemachineBrain>();
            }

            // Punto de mira: hijo del jugador. ThirdPersonCamera fija su altura desde CameraConfig.
            GameObject cameraTarget = new GameObject("CameraTarget");
            cameraTarget.transform.SetParent(motor.transform, false);
            cameraTarget.transform.localPosition = new Vector3(0f, cameraConfig.TargetHeight, 0f);

            GameObject playerCamera = new GameObject("PlayerCamera");
            CinemachineCamera cinemachineCamera = playerCamera.AddComponent<CinemachineCamera>();
            cinemachineCamera.Target.TrackingTarget = cameraTarget.transform;
            playerCamera.AddComponent<CinemachineOrbitalFollow>();
            playerCamera.AddComponent<CinemachineRotationComposer>();
            playerCamera.AddComponent<CinemachineDeoccluder>();
            playerCamera.AddComponent<CinemachineDecollider>();

            ThirdPersonCamera thirdPerson = playerCamera.AddComponent<ThirdPersonCamera>();
            SetReference(thirdPerson, "_config", cameraConfig);
            SetReference(thirdPerson, "_input", motor.GetComponent<InputReader>());
            SetReference(thirdPerson, "_target", cameraTarget.transform);
        }

        internal static void CreateDebugOverlay(PlayerMotor motor)
        {
            GameObject overlayObject = new GameObject("DebugOverlay");
            DebugOverlay overlay = overlayObject.AddComponent<DebugOverlay>();
            SetReference(overlay, "_motor", motor);
            SetReference(overlay, "_visibility", motor.GetComponent<PlayerVisibility>());

            CreateHud(motor.GetComponent<PlayerSpellcaster>());
        }

        // HUD mínimo de M3: solo la mira en el centro de la pantalla (GDD 7, cómo se lanza)
        private static void CreateHud(PlayerSpellcaster spellcaster)
        {
            if (spellcaster == null)
            {
                return;
            }

            GameObject canvasObject = new GameObject("HUD");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            UnityEngine.UI.CanvasScaler scaler = canvasObject.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            GameObject crosshairObject = new GameObject("Crosshair");
            crosshairObject.transform.SetParent(canvasObject.transform, false);
            RectTransform rect = crosshairObject.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(CROSSHAIR_SIZE, CROSSHAIR_SIZE);
            UnityEngine.UI.Image image = crosshairObject.AddComponent<UnityEngine.UI.Image>();
            image.raycastTarget = false;

            Crosshair crosshair = crosshairObject.AddComponent<Crosshair>();
            SetReference(crosshair, "_spellcaster", spellcaster);
            SetReference(crosshair, "_image", image);

            ControlsScreenBuilder.Build(canvasObject.transform, spellcaster);
        }

        // Asigna un campo [SerializeField] private como lo haría el inspector
        private static void SetReference(Object target, string fieldName, Object value)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(fieldName);
            if (property == null)
            {
                Debug.LogError($"Grimorio: {target.GetType().Name} no tiene el campo '{fieldName}'.");
                return;
            }

            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void RemoveCollider(GameObject go)
        {
            Collider collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                Object.DestroyImmediate(collider);
            }
        }

        internal static void EnsureFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder($"{parent}/{name}"))
            {
                AssetDatabase.CreateFolder(parent, name);
            }
        }
    }
}
