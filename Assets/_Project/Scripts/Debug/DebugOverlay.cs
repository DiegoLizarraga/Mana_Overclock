using UnityEngine;
using UnityEngine.InputSystem;

namespace Grimorio
{
    // Muestra el estado interno del jugador en pantalla. F1 lo enciende y lo apaga.
    // Solo funciona en el editor y en builds de desarrollo: en la build final se desactiva.
    // Lee F1 directamente del teclado a propósito: es una herramienta de depuración, no gameplay,
    // y así InputReader solo contiene acciones de juego.
    public class DebugOverlay : MonoBehaviour
    {
        // Maquetación del panel (no son números de diseño del juego)
        private const int FONT_SIZE = 18;
        private const float MARGIN = 10f;
        private const float PANEL_WIDTH = 600f;
        private const float PANEL_HEIGHT = 150f;
        private const float EXTRA_LINE_HEIGHT = 30f;
        // Ruidos y oídos de hace menos de esto se muestran como "recientes"
        private const float RECENT_SECONDS = 1f;

        // Por debajo de esta velocidad (m/s) se muestra "quieto"
        private const float MOVING_THRESHOLD = 0.05f;

        [SerializeField] private PlayerMotor _motor;
        [Tooltip("Opcional: si se asigna, muestra visibilidad y luz recibida")]
        [SerializeField] private PlayerVisibility _visibility;
        [Tooltip("Opcional: si se asigna, muestra qué autómatas te ven")]
        [SerializeField] private PerceptionManager _perception;
        [SerializeField] private bool _visibleOnStart = true;

        private bool _visible;
        private GUIStyle _labelStyle;

        // Lo oculta otra pantalla que va encima (la de controles) sin cambiar si está activado con F1
        public bool Suppressed { get; set; }
        private GraphicsQuality _quality;
        private DayNightController _dayNight;

        private void Awake()
        {
            // isDebugBuild es true en el editor y en builds de desarrollo, false en la build final
            if (!Debug.isDebugBuild)
            {
                enabled = false;
                return;
            }

            _visible = _visibleOnStart;
            // Opcionales: solo existen en la escena Ciudad
            _quality = FindAnyObjectByType<GraphicsQuality>();
            _dayNight = FindAnyObjectByType<DayNightController>();

            if (_motor == null)
            {
                Debug.LogError($"{nameof(DebugOverlay)}: falta asignar el PlayerMotor en el inspector.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f1Key.wasPressedThisFrame)
            {
                _visible = !_visible;
            }
        }

        private void OnGUI()
        {
            if (!_visible || Suppressed)
            {
                return;
            }

            // GUI.skin solo existe dentro de OnGUI, por eso el estilo se crea aquí
            if (_labelStyle == null)
            {
                _labelStyle = new GUIStyle(GUI.skin.label) { fontSize = FONT_SIZE };
            }

            int sensorLines = _perception != null ? _perception.Sensors.Count : 0;
            PlayerMana mana = _motor.GetComponent<PlayerMana>();
            PlayerSpellcaster spells = _motor.GetComponent<PlayerSpellcaster>();
            StudyTracker study = _motor.GetComponent<StudyTracker>();
            float height = PANEL_HEIGHT + (_visibility != null ? EXTRA_LINE_HEIGHT * 3f : 0f)
                           + (mana != null ? EXTRA_LINE_HEIGHT : 0f)
                           + (spells != null && spells.SelectedSpell != null ? EXTRA_LINE_HEIGHT : 0f)
                           + (_quality != null || _dayNight != null ? EXTRA_LINE_HEIGHT : 0f)
                           + (study != null ? EXTRA_LINE_HEIGHT : 0f)
                           + sensorLines * EXTRA_LINE_HEIGHT;
            Rect panel = new Rect(MARGIN, MARGIN, PANEL_WIDTH, height);
            GUI.Box(panel, GUIContent.none);

            GUILayout.BeginArea(new Rect(panel.x + MARGIN, panel.y + MARGIN / 2f,
                panel.width - MARGIN * 2f, panel.height - MARGIN));
            GUILayout.Label("DEBUG (F1)", _labelStyle);
            GUILayout.Label($"Velocidad: {_motor.HorizontalSpeed:0.00} m/s", _labelStyle);
            GUILayout.Label($"Movimiento: {GetMovementLabel()}", _labelStyle);
            GUILayout.Label($"Postura: {(_motor.IsCrouching ? "agachado" : "de pie")}", _labelStyle);
            GUILayout.Label($"En el suelo: {(_motor.IsGrounded ? "sí" : "no")}", _labelStyle);
            if (_visibility != null)
            {
                GUILayout.Label($"Visibilidad: {_visibility.Visibility:0} / 100", _labelStyle);
                GUILayout.Label($"Luz: {_visibility.LightLevel:0.00} ({GetBandLabel(_visibility.Band)})", _labelStyle);
                PlayerFootsteps steps = _motor.GetComponent<PlayerFootsteps>();
                string stepNoise = steps != null && Time.time - steps.LastStepTime < RECENT_SECONDS
                    ? $"{steps.LastStepRadius:0.0} m" : "silencio";
                GUILayout.Label($"Ruido de pasos: {stepNoise}", _labelStyle);
            }
            if (mana != null)
            {
                string regen = mana.IsRegenerating ? (GameEvents.AnyAlert ? "recupera lento (alerta)" : "recupera")
                    : mana.Current >= mana.Max ? "lleno" : "esperando";
                GUILayout.Label($"Maná: {mana.Current:0} / {mana.Max:0} ({regen})", _labelStyle);
            }
            if (spells != null && spells.SelectedSpell != null)
            {
                SpellData spell = spells.SelectedSpell;
                GUILayout.Label($"Hechizo [{spells.SelectedSlot + 1}]: {spell.DisplayName} ({spell.Cost:0} maná, {spell.Range:0} m) · lanzados: {spells.CastCount}", _labelStyle);
            }
            if (_quality != null || _dayNight != null)
            {
                string quality = _quality != null ? _quality.LevelName : "-";
                string time = _dayNight != null ? (_dayNight.IsDay ? "día" : "noche") : "-";
                GUILayout.Label($"Calidad: {quality} (F2) · Hora: {time} (F3)", _labelStyle);
            }
            if (study != null)
            {
                string subject = study.CurrentSubject != null
                    ? $"{study.CurrentSubject.Spell.DisplayName} {study.CurrentSeconds:0.0} s · {GetStudyLabel(study.CurrentStatus)}"
                    : "nada nuevo que aprender";
                GUILayout.Label($"Estudio: {subject}", _labelStyle);
            }
            if (_perception != null)
            {
                foreach (VisionSensor sensor in _perception.Sensors)
                {
                    string sees = sensor.CanSeePlayer ? "TE VE" : "no te ve";
                    EnemyBrain brain = sensor.GetComponent<EnemyBrain>();
                    DetectionMeter meter = sensor.GetComponent<DetectionMeter>();
                    string state = brain == null ? "-"
                        : brain.IsStunned ? $"ATURDIDO {brain.StunRemaining:0.0} s ({GetStateLabel(brain.CurrentState)})"
                        : GetStateLabel(brain.CurrentState);
                    string detection = meter != null ? $"{meter.Value:0}" : "-";
                    HearingSensor hearing = sensor.GetComponent<HearingSensor>();
                    string heard = hearing != null && hearing.LastHeardTime >= 0f && Time.time - hearing.LastHeardTime < RECENT_SECONDS
                        ? " · TE OYE" : "";
                    EnemyArcStrike arc = brain != null ? brain.Arc : null;
                    string arcLabel = arc == null || !arc.IsEnergized ? ""
                        : arc.IsStriking ? " · ARCO: ¡descarga!" : " · ARCO cargado";
                    GUILayout.Label($"{sensor.name}: {state} · {detection}/100 · {sees}{heard}{arcLabel} ({sensor.DistanceToPlayer:0}/{sensor.CurrentRange:0} m)", _labelStyle);
                }
            }
            GUILayout.EndArea();
        }

        private static string GetStateLabel(EnemyBrain.State state)
        {
            return state switch
            {
                EnemyBrain.State.Suspicious => "SOSPECHA",
                EnemyBrain.State.Alert => "ALERTA",
                EnemyBrain.State.Search => "BÚSQUEDA",
                _ => "patrulla",
            };
        }

        private static string GetStudyLabel(StudyTracker.Status status)
        {
            return status switch
            {
                StudyTracker.Status.Studying => "ESTUDIANDO",
                StudyTracker.Status.NotPerforming => "no ejecuta el hechizo",
                StudyTracker.Status.TooFar => "demasiado lejos",
                StudyTracker.Status.OffScreen => "fuera de pantalla o tapado",
                StudyTracker.Status.Seen => "te ven",
                _ => "-",
            };
        }

        private static string GetBandLabel(LightBand band)
        {
            return band switch
            {
                LightBand.Lit => "iluminado",
                LightBand.Dim => "penumbra",
                _ => "oscuridad",
            };
        }

        private string GetMovementLabel()
        {
            if (_motor.IsRunning)
            {
                return "corriendo";
            }

            return _motor.HorizontalSpeed > MOVING_THRESHOLD ? "andando" : "quieto";
        }
    }
}
