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
        private const string CONFIG_PATH = DATA_FOLDER + "/PlayerConfig.asset";
        private const string CAMERA_CONFIG_PATH = DATA_FOLDER + "/CameraConfig.asset";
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
        private static readonly Vector3 NOSE_POSITION = new Vector3(0f, 0.3f, 0.6f);
        private static readonly Vector3 NOSE_SCALE = new Vector3(0.3f, 0.15f, 0.3f);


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
        private static T GetOrCreateAsset<T>(string path) where T : ScriptableObject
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

        private static PlayerMotor CreatePlayer(PlayerConfig config)
        {
            GameObject player = new GameObject("Player");
            player.transform.position = new Vector3(0f, PLAYER_SPAWN_Y, 0f);

            float height = config.StandingHeight;

            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = height;
            controller.radius = PLAYER_RADIUS;
            controller.center = new Vector3(0f, height / 2f, 0f);

            // Cuerpo visible: la cápsula primitiva mide 2 m de alto y 1 m de ancho
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.SetParent(player.transform, false);
            body.transform.localPosition = new Vector3(0f, height / 2f, 0f);
            body.transform.localScale = new Vector3(PLAYER_RADIUS * 2f, height / 2f, PLAYER_RADIUS * 2f);
            RemoveCollider(body);

            InputReader input = player.AddComponent<InputReader>();
            PlayerMotor motor = player.AddComponent<PlayerMotor>();
            SetReference(motor, "_config", config);
            SetReference(motor, "_input", input);
            SetReference(motor, "_body", body.transform);

            // Nariz para ver hacia dónde mira el personaje
            GameObject nose = GameObject.CreatePrimitive(PrimitiveType.Cube);
            nose.name = "Nose";
            nose.transform.SetParent(body.transform, false);
            nose.transform.localPosition = NOSE_POSITION;
            nose.transform.localScale = NOSE_SCALE;
            RemoveCollider(nose);

            return motor;
        }

        private static void SetupCamera(PlayerMotor motor, CameraConfig cameraConfig)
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
            playerCamera.AddComponent<CinemachineDecollider>();

            ThirdPersonCamera thirdPerson = playerCamera.AddComponent<ThirdPersonCamera>();
            SetReference(thirdPerson, "_config", cameraConfig);
            SetReference(thirdPerson, "_input", motor.GetComponent<InputReader>());
            SetReference(thirdPerson, "_target", cameraTarget.transform);
        }

        private static void CreateDebugOverlay(PlayerMotor motor)
        {
            GameObject overlayObject = new GameObject("DebugOverlay");
            DebugOverlay overlay = overlayObject.AddComponent<DebugOverlay>();
            SetReference(overlay, "_motor", motor);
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

        private static void RemoveCollider(GameObject go)
        {
            Collider collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                Object.DestroyImmediate(collider);
            }
        }

        private static void EnsureFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder($"{parent}/{name}"))
            {
                AssetDatabase.CreateFolder(parent, name);
            }
        }
    }
}
