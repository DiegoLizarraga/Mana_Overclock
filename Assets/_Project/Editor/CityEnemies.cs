using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

namespace Grimorio.EditorTools
{
    // M2: NavMesh de la ciudad y autómatas con su ruta de patrulla.
    // El NavMesh se hornea con los colliders de la ciudad (aceras, calles, interiores de la torre)
    // y se guarda como asset junto a la escena.
    public static class CityEnemies
    {
        private const string NAVMESH_FOLDER = "Assets/_Project/Scenes/Ciudad";
        private const string NAVMESH_PATH = NAVMESH_FOLDER + "/NavMesh-Ciudad.asset";
        private const string SECURITY_STATS_PATH = "Assets/_Project/Data/EnemyStats_Security.asset";
        private const int IGNORE_RAYCAST_LAYER = 2;   // capa integrada de Unity

        // Arco (GDD 7): valores iniciales del asset; después se ajustan en el propio asset
        private const string ARC_SPELL_PATH = "Assets/_Project/Data/Spell_Arco.asset";
        private const float ARC_COST = 14f;
        private const float ARC_RANGE = 12f;
        private const float ARC_NOISE_RADIUS = 6f;

        // Aviso de hechizo aprendido (píxeles a 1080p)
        private const float TOAST_WIDTH = 1000f;
        private const float TOAST_HEIGHT = 80f;
        private const int TOAST_FONT_SIZE = 56;
        private static readonly Color TOAST_COLOR = new Color(0.82f, 0.65f, 1f);

        // Cuerpo del Androide de seguridad provisional (cubos, GDD 13: "cápsulas con un visor")
        private const float ANDROID_HEIGHT = 1.9f;
        private const float ANDROID_RADIUS = 0.35f;
        private static readonly Color ANDROID_SHELL = new Color(0.82f, 0.84f, 0.88f);
        private static readonly Color ANDROID_JOINTS = new Color(0.18f, 0.19f, 0.22f);
        private static readonly Color ANDROID_VISOR = new Color(0.25f, 0.9f, 1f);
        private const float ANDROID_VISOR_EMISSION = 2f;
        private static readonly Vector3 BATON_POSITION = new Vector3(0.33f, 0.86f, 0.22f);
        private static readonly Vector3 BATON_SIZE = new Vector3(0.05f, 0.05f, 0.42f);
        private const float BATON_EMISSION = 1.5f;

        // Primera ruta: rodea la manzana del parque junto al cruce de inicio, por dentro del bordillo
        private static readonly Vector3[] PARK_ROUTE =
        {
            new Vector3(-7f, 0.15f, -7f),
            new Vector3(-33f, 0.15f, -7f),
            new Vector3(-33f, 0.15f, -33f),
            new Vector3(-7f, 0.15f, -33f),
        };

        public static void Build(Transform city)
        {
            BakeNavMesh(city);

            EnemyStats stats = BootstrapSceneBuilder.GetOrCreateAsset<EnemyStats>(SECURITY_STATS_PATH);
            PatrolRoute route = CreateRoute("PatrolRoute_Park", PARK_ROUTE);
            CreateSecurityAndroid("Android_Security", route, stats);
        }

        private static void BakeNavMesh(Transform city)
        {
            NavMeshSurface surface = city.gameObject.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.layerMask = 1;   // capa Default
            surface.BuildNavMesh();

            // Guarda el NavMesh horneado como asset para que la escena lo conserve
            BootstrapSceneBuilder.EnsureFolder("Assets/_Project/Scenes", "Ciudad");
            if (AssetDatabase.LoadAssetAtPath<NavMeshData>(NAVMESH_PATH) != null)
            {
                AssetDatabase.DeleteAsset(NAVMESH_PATH);
            }
            AssetDatabase.CreateAsset(surface.navMeshData, NAVMESH_PATH);
        }

        private static PatrolRoute CreateRoute(string name, Vector3[] points)
        {
            GameObject routeObject = new GameObject(name);
            PatrolRoute route = routeObject.AddComponent<PatrolRoute>();
            for (int i = 0; i < points.Length; i++)
            {
                GameObject point = new GameObject($"Point_{i}");
                point.transform.SetParent(routeObject.transform);
                point.transform.position = points[i];
            }
            return route;
        }

        private static void CreateSecurityAndroid(string name, PatrolRoute route, EnemyStats stats)
        {
            GameObject android = new GameObject(name);
            android.transform.position = route.GetPoint(0);
            // Capa Ignore Raycast: la cámara no lo trata como pared (si se pone entre cámara y jugador
            // la metía dentro de él) y no tapa la luz ni la vista de otros. Sigue chocando con el jugador.
            android.layer = IGNORE_RAYCAST_LAYER;

            NavMeshAgent agent = android.AddComponent<NavMeshAgent>();
            agent.radius = ANDROID_RADIUS;
            agent.height = ANDROID_HEIGHT;
            agent.baseOffset = 0f;

            CapsuleCollider body = android.AddComponent<CapsuleCollider>();
            body.height = ANDROID_HEIGHT;
            body.radius = ANDROID_RADIUS;
            body.center = new Vector3(0f, ANDROID_HEIGHT / 2f, 0f);

            EnemyBrain brain = android.AddComponent<EnemyBrain>();
            SetReference(brain, "_stats", stats);
            SetReference(brain, "_route", route);

            // M2 iteración 3: ojos y su cono visible en el suelo
            VisionSensor vision = android.AddComponent<VisionSensor>();
            SetReference(vision, "_stats", stats);

            GameObject cone = new GameObject("VisionCone");
            cone.transform.SetParent(android.transform, false);
            cone.AddComponent<MeshFilter>();
            MeshRenderer coneRenderer = cone.AddComponent<MeshRenderer>();
            coneRenderer.sharedMaterial = FlatMaterials.GetVertexColor("Debug_VisionCone");
            coneRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            VisionConeView view = cone.AddComponent<VisionConeView>();
            SetReference(view, "_sensor", vision);

            // M2 iteración 4: medidor de detección y estados
            DetectionMeter meter = android.AddComponent<DetectionMeter>();
            SetReference(meter, "_stats", stats);
            SetReference(brain, "_vision", vision);
            SetReference(brain, "_meter", meter);
            CreateDetectionArc(android.transform, meter, brain);

            // M2 iteración 5: oídos
            HearingSensor hearing = android.AddComponent<HearingSensor>();
            SetReference(hearing, "_stats", stats);
            SetReference(brain, "_hearing", hearing);

            BuildAndroidBody(android.transform);

            // M4 iteración 1: ejecuta Arco con una porra eléctrica en la mano derecha
            Light batonLight = BuildBaton(android.transform, stats);
            EnemyArcStrike arc = android.AddComponent<EnemyArcStrike>();
            SetReference(arc, "_stats", stats);
            SetReference(arc, "_batonLight", batonLight);
            SetReference(brain, "_arc", arc);

            // M4 iteración 2: se puede estudiar mientras ejecuta Arco (GDD 7.1)
            StudySubject subject = android.AddComponent<StudySubject>();
            SetReference(subject, "_spell", BootstrapSceneBuilder.GetOrCreateSpell(ARC_SPELL_PATH, "Arco", SpellEffect.Arc,
                ARC_COST, ARC_RANGE, ARC_NOISE_RADIUS));
            SetReference(subject, "_performer", arc);
            CreateStudyBar(android.transform, subject);
        }

        // M4 iteración 3: barra de estudio encima de la de detección. El StudyTracker del jugador
        // se le asigna en CreatePerception, que se llama después de crear al jugador.
        private static void CreateStudyBar(Transform android, StudySubject subject)
        {
            Material material = FlatMaterials.GetVertexColor("UI_DetectionBar");

            GameObject barObject = new GameObject("StudyBar");
            barObject.transform.SetParent(android, false);
            barObject.transform.localPosition = new Vector3(0f, ANDROID_HEIGHT + 0.65f, 0f);

            MeshRenderer background = Quad(barObject.transform, "Background", new Vector3(0.86f, 0.12f, 1f), material);
            MeshRenderer fill = Quad(barObject.transform, "Fill", new Vector3(0.8f, 0.06f, 1f), material);
            fill.transform.localPosition = new Vector3(0f, 0f, -0.01f);

            StudyBar bar = barObject.AddComponent<StudyBar>();
            SetReference(bar, "_subject", subject);
            SetReference(bar, "_background", background);
            SetReference(bar, "_fill", fill);
        }

        // Porra al frente de la mano derecha, con su luz en la punta (cuenta en tu visibilidad)
        private static Light BuildBaton(Transform android, EnemyStats stats)
        {
            Material baton = FlatMaterials.GetEmissive("Enemy_Baton", stats.ArcColor, BATON_EMISSION);
            Part(android, "Baton", BATON_POSITION, BATON_SIZE, baton);

            GameObject lightObject = new GameObject("BatonLight");
            lightObject.transform.SetParent(android, false);
            lightObject.transform.localPosition = BATON_POSITION + new Vector3(0f, 0f, BATON_SIZE.z / 2f);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = stats.ArcColor;
            light.range = stats.BatonLightRange;
            light.shadows = LightShadows.None;
            light.enabled = false;
            lightObject.AddComponent<DynamicLight>();
            return light;
        }

        // Barra de detección sobre la cabeza (fondo oscuro y relleno de color)
        private static void CreateDetectionArc(Transform android, DetectionMeter meter, EnemyBrain brain)
        {
            Material material = FlatMaterials.GetVertexColor("UI_DetectionBar");

            GameObject arcObject = new GameObject("DetectionArc");
            arcObject.transform.SetParent(android, false);
            arcObject.transform.localPosition = new Vector3(0f, ANDROID_HEIGHT + 0.35f, 0f);

            MeshRenderer background = Quad(arcObject.transform, "Background", new Vector3(0.86f, 0.14f, 1f), material);
            MeshRenderer fill = Quad(arcObject.transform, "Fill", new Vector3(0.8f, 0.08f, 1f), material);
            fill.transform.localPosition = new Vector3(0f, 0f, -0.01f);

            DetectionArc arc = arcObject.AddComponent<DetectionArc>();
            SetReference(arc, "_meter", meter);
            SetReference(arc, "_brain", brain);
            SetReference(arc, "_background", background);
            SetReference(arc, "_fill", fill);
        }

        private static MeshRenderer Quad(Transform parent, string name, Vector3 size, Material material)
        {
            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            quad.transform.SetParent(parent, false);
            quad.transform.localScale = size;
            BootstrapSceneBuilder.RemoveCollider(quad);
            MeshRenderer renderer = quad.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return renderer;
        }

        // Gestor de percepción (10 Hz) enlazado con el jugador y con el panel F1.
        // Se llama después de crear al jugador.
        public static void CreatePerception(PlayerMotor player)
        {
            GameObject managerObject = new GameObject("PerceptionManager");
            PerceptionManager manager = managerObject.AddComponent<PerceptionManager>();
            SetReference(manager, "_player", player.GetComponent<PlayerVisibility>());

            // M4 iteración 2: la barra de estudio necesita saber si algún autómata te ve
            StudyTracker study = player.gameObject.AddComponent<StudyTracker>();
            SetReference(study, "_config", AssetDatabase.LoadAssetAtPath<PlayerConfig>(BootstrapSceneBuilder.CONFIG_PATH));
            SetReference(study, "_perception", manager);
            foreach (StudyBar bar in Object.FindObjectsByType<StudyBar>())
            {
                SetReference(bar, "_tracker", study);
            }

            // M4 iteración 4: grimorio con guardado y aviso al aprender
            CreateGrimoire(player, study);

            DebugOverlay overlay = Object.FindAnyObjectByType<DebugOverlay>();
            if (overlay != null)
            {
                SetReference(overlay, "_perception", manager);
            }

            // Círculos con el radio de cada ruido (depuración, F1)
            GameObject rings = new GameObject("NoiseRings");
            NoiseRingView ringView = rings.AddComponent<NoiseRingView>();
            SetReference(ringView, "_lineMaterial", FlatMaterials.GetVertexColor("Debug_NoiseRing"));
        }

        private static void CreateGrimoire(PlayerMotor player, StudyTracker study)
        {
            Grimoire grimoire = player.gameObject.AddComponent<Grimoire>();
            SetReference(grimoire, "_tracker", study);
            SetReference(grimoire, "_spellcaster", player.GetComponent<PlayerSpellcaster>());

            // Los hechizos que enseñan los autómatas de la escena son los que se pueden cargar
            System.Collections.Generic.List<Object> learnable = new System.Collections.Generic.List<Object>();
            foreach (StudySubject subject in Object.FindObjectsByType<StudySubject>())
            {
                SerializedObject serializedSubject = new SerializedObject(subject);
                Object spell = serializedSubject.FindProperty("_spell").objectReferenceValue;
                if (spell != null && !learnable.Contains(spell))
                {
                    learnable.Add(spell);
                }
            }
            SerializedObject serialized = new SerializedObject(grimoire);
            SerializedProperty array = serialized.FindProperty("_learnableSpells");
            array.arraySize = learnable.Count;
            for (int i = 0; i < learnable.Count; i++)
            {
                array.GetArrayElementAtIndex(i).objectReferenceValue = learnable[i];
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();

            CreateLearnedToast(grimoire);
        }

        // Texto centrado en la parte alta de la pantalla, dentro del HUD de la mira
        private static void CreateLearnedToast(Grimoire grimoire)
        {
            GameObject hud = GameObject.Find("HUD");
            if (hud == null)
            {
                Debug.LogWarning("Grimorio: no hay HUD; el aviso de hechizo aprendido no se crea.");
                return;
            }

            GameObject toastObject = new GameObject("SpellLearnedToast");
            toastObject.transform.SetParent(hud.transform, false);
            RectTransform rect = toastObject.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.78f);
            rect.sizeDelta = new Vector2(TOAST_WIDTH, TOAST_HEIGHT);

            UnityEngine.UI.Text text = toastObject.AddComponent<UnityEngine.UI.Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = TOAST_FONT_SIZE;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = TOAST_COLOR;
            text.raycastTarget = false;
            UnityEngine.UI.Outline outline = toastObject.AddComponent<UnityEngine.UI.Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.8f);
            outline.effectDistance = new Vector2(2f, -2f);

            SpellLearnedToast toast = toastObject.AddComponent<SpellLearnedToast>();
            SetReference(toast, "_grimoire", grimoire);
            SetReference(toast, "_text", text);
        }

        // Cuerpo blanco de robot asistente con articulaciones oscuras y visor cian al frente (+Z)
        private static void BuildAndroidBody(Transform android)
        {
            Material shell = FlatMaterials.Get("Enemy_Shell", ANDROID_SHELL);
            Material joints = FlatMaterials.Get("Enemy_Joints", ANDROID_JOINTS);
            Material visor = FlatMaterials.GetEmissive("Enemy_Visor", ANDROID_VISOR, ANDROID_VISOR_EMISSION);

            Part(android, "LegL", new Vector3(-0.11f, 0.42f, 0f), new Vector3(0.15f, 0.84f, 0.18f), joints);
            Part(android, "LegR", new Vector3(0.11f, 0.42f, 0f), new Vector3(0.15f, 0.84f, 0.18f), joints);
            Part(android, "Torso", new Vector3(0f, 1.15f, 0f), new Vector3(0.5f, 0.62f, 0.3f), shell);
            Part(android, "ArmL", new Vector3(-0.33f, 1.12f, 0f), new Vector3(0.12f, 0.6f, 0.14f), joints);
            Part(android, "ArmR", new Vector3(0.33f, 1.12f, 0f), new Vector3(0.12f, 0.6f, 0.14f), joints);
            Part(android, "Head", new Vector3(0f, 1.66f, 0f), new Vector3(0.3f, 0.3f, 0.3f), shell);
            Part(android, "Visor", new Vector3(0f, 1.68f, 0.155f), new Vector3(0.24f, 0.08f, 0.02f), visor);
        }

        private static void Part(Transform parent, string name, Vector3 localPosition, Vector3 size, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = size;
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
            BootstrapSceneBuilder.RemoveCollider(part);
        }

        private static void SetReference(Object target, string field, Object value)
        {
            SerializedObject serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
