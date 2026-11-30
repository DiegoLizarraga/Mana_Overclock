using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Grimorio.EditorTools
{
    // Pantalla de controles que se ve al empezar (H para volver a verla).
    // Dos columnas alineadas: teclas a la derecha y acciones a la izquierda.
    // Si cambian las teclas de InputReader, hay que cambiar esta lista.
    public static class ControlsScreenBuilder
    {
        private static readonly string[,] CONTROLS =
        {
            { "W / S", "Avanzar / retroceder" },
            { "A / D", "Girar" },
            { "Ratón", "Mirar arriba y abajo (apuntar)" },
            { "Shift", "Correr (hace ruido)" },
            { "Ctrl o C", "Agacharse / levantarse (más sigilo)" },
            { "1  2  3", "Elegir hechizo" },
            { "Clic izquierdo", "Lanzar el hechizo elegido" },
            { "H", "Ver estos controles" },
            { "F2 / F3", "Calidad gráfica / día y noche" },
        };

        private const string TITLE = "GRIMORIO";
        private const string TIPS =
            "Muévete en la oscuridad: la luz y correr te delatan.\n" +
            "Provoca a los autómatas y, escondido, míralos usar su magia para aprenderla.";
        private const string FOOTER = "Pulsa  Enter  o  Espacio  para empezar";

        // Estilo (píxeles a 1080p)
        // Opaco: con transparencia el fondo apenas oscurecía la ciudad y el texto costaba leerlo
        private static readonly Color BACKGROUND = new Color(0.04f, 0.04f, 0.08f, 1f);
        private static readonly Color ACCENT = new Color(0.78f, 0.62f, 1f);
        private static readonly Color TEXT = new Color(0.92f, 0.92f, 0.96f);
        private static readonly Color MUTED = new Color(0.65f, 0.66f, 0.75f);
        private const int TITLE_SIZE = 90;
        private const int TIPS_SIZE = 30;
        private const int ROW_SIZE = 32;
        private const int FOOTER_SIZE = 32;
        private const float COLUMN_GAP = 40f;
        private const float COLUMN_WIDTH = 620f;
        private const float LINE_SPACING = 1.15f;

        public static void Build(Transform canvas, PlayerSpellcaster spellcaster)
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            GameObject root = new GameObject("ControlsScreen");
            root.transform.SetParent(canvas, false);
            Stretch(root.AddComponent<RectTransform>());

            GameObject panel = new GameObject("Panel");
            panel.transform.SetParent(root.transform, false);
            Stretch(panel.AddComponent<RectTransform>());
            Image background = panel.AddComponent<Image>();
            background.color = BACKGROUND;
            background.raycastTarget = false;

            Label(panel.transform, "Title", TITLE, font, TITLE_SIZE, ACCENT, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.88f), new Vector2(1200f, 130f), FontStyle.Bold);
            Label(panel.transform, "Tips", TIPS, font, TIPS_SIZE, MUTED, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.765f), new Vector2(1500f, 110f), FontStyle.Italic);

            int rows = CONTROLS.GetLength(0);
            string keys = string.Empty;
            string actions = string.Empty;
            for (int i = 0; i < rows; i++)
            {
                string separator = i < rows - 1 ? "\n" : string.Empty;
                keys += CONTROLS[i, 0] + separator;
                actions += CONTROLS[i, 1] + separator;
            }

            float height = rows * ROW_SIZE * LINE_SPACING + ROW_SIZE;
            Text keyColumn = Label(panel.transform, "Keys", keys, font, ROW_SIZE, ACCENT, TextAnchor.MiddleRight,
                new Vector2(0.5f, 0.43f), new Vector2(COLUMN_WIDTH, height), FontStyle.Bold);
            keyColumn.rectTransform.anchoredPosition = new Vector2(-COLUMN_WIDTH / 2f - COLUMN_GAP / 2f, 0f);
            keyColumn.lineSpacing = LINE_SPACING;

            Text actionColumn = Label(panel.transform, "Actions", actions, font, ROW_SIZE, TEXT, TextAnchor.MiddleLeft,
                new Vector2(0.5f, 0.43f), new Vector2(COLUMN_WIDTH, height), FontStyle.Normal);
            actionColumn.rectTransform.anchoredPosition = new Vector2(COLUMN_WIDTH / 2f + COLUMN_GAP / 2f, 0f);
            actionColumn.lineSpacing = LINE_SPACING;

            Label(panel.transform, "Footer", FOOTER, font, FOOTER_SIZE, ACCENT, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.07f), new Vector2(1200f, 60f), FontStyle.Bold);

            ControlsScreen screen = root.AddComponent<ControlsScreen>();
            SerializedObject serialized = new SerializedObject(screen);
            serialized.FindProperty("_input").objectReferenceValue = spellcaster.GetComponent<InputReader>();
            serialized.FindProperty("_panel").objectReferenceValue = panel;
            SerializedProperty blocked = serialized.FindProperty("_blockedWhileOpen");
            blocked.arraySize = 2;
            blocked.GetArrayElementAtIndex(0).objectReferenceValue = spellcaster.GetComponent<PlayerMotor>();
            blocked.GetArrayElementAtIndex(1).objectReferenceValue = spellcaster;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Text Label(Transform parent, string name, string content, Font font, int size, Color color,
            TextAnchor alignment, Vector2 anchor, Vector2 sizeDelta, FontStyle style)
        {
            GameObject labelObject = new GameObject(name);
            labelObject.transform.SetParent(parent, false);
            RectTransform rect = labelObject.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = sizeDelta;

            Text text = labelObject.AddComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.fontStyle = style;
            text.color = color;
            text.alignment = alignment;
            text.text = content;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
