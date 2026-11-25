using UnityEngine;

namespace Grimorio.EditorTools
{
    // Pasada 2 de la ciudad: ventanas por planta, cornisas entre plantas y bandas de la torre.
    // Las ventanas se reparten en dos mallas: apagadas (cristal oscuro) y encendidas (cálidas,
    // emisivas). De noche las encendidas son la luz que se ve en las fachadas.
    public static class CityFacades
    {
        private const float FLOOR_HEIGHT = 3f;
        private const float WINDOW_WIDTH = 1.2f;
        private const float WINDOW_HEIGHT = 1.5f;
        private const float WINDOW_SILL = 0.9f;          // altura del alféizar sobre el suelo de la planta
        private const float WINDOW_DEPTH = 0.12f;
        private const float WINDOW_PROTRUSION = 0.03f;   // cuánto sobresale del muro
        private const float MIN_WINDOW_SPACING = 2.6f;
        private const float LIT_WINDOW_CHANCE = 0.35f;
        private const float DOOR_CLEARANCE = 1.6f;       // hueco sin ventanas alrededor de la puerta

        private const float TRIM_HEIGHT = 0.18f;
        private const float TRIM_PROTRUSION = 0.1f;

        private const float TOWER_BAND_SPACING = 4f;
        private const float TOWER_BAND_HEIGHT = 0.35f;

        private static readonly Color WINDOW_DARK = new Color(0.22f, 0.32f, 0.42f);
        private static readonly Color WINDOW_LIT = new Color(1f, 0.82f, 0.5f);
        private const float WINDOW_LIT_INTENSITY = 1.6f;
        private static readonly Color TRIM = new Color(0.88f, 0.84f, 0.74f);

        // Añade ventanas y cornisas a un edificio. El edificio tiene su origen en el centro de la base;
        // doorSide indica en qué cara Z está la puerta (+1 o −1).
        public static void AddBuildingDetails(Transform building, float width, float depth, float height,
            float doorSide, System.Random random)
        {
            BoxBatch dark = new BoxBatch();
            BoxBatch lit = new BoxBatch();
            BoxBatch trim = new BoxBatch();

            int floors = Mathf.Max(1, Mathf.FloorToInt(height / FLOOR_HEIGHT));

            for (int floor = 0; floor < floors; floor++)
            {
                float y = floor * FLOOR_HEIGHT + WINDOW_SILL + WINDOW_HEIGHT / 2f;
                if (y + WINDOW_HEIGHT / 2f > height - 0.3f)
                {
                    break;
                }

                // Caras ±Z (ancho) y ±X (fondo)
                AddFaceWindows(dark, lit, random, width, y, depth / 2f, true, 1f, floor == 0 && doorSide > 0f);
                AddFaceWindows(dark, lit, random, width, y, depth / 2f, true, -1f, floor == 0 && doorSide < 0f);
                AddFaceWindows(dark, lit, random, depth, y, width / 2f, false, 1f, false);
                AddFaceWindows(dark, lit, random, depth, y, width / 2f, false, -1f, false);

                // Cornisa a la altura del suelo de la planta siguiente
                if (floor > 0)
                {
                    AddTrimRing(trim, width, depth, floor * FLOOR_HEIGHT);
                }
            }

            dark.Build("Windows", building, FlatMaterials.Get("City_WindowDark", WINDOW_DARK, 0.6f));
            lit.Build("WindowsLit", building, FlatMaterials.GetEmissive("City_WindowLit", WINDOW_LIT, WINDOW_LIT_INTENSITY));
            trim.Build("Trim", building, FlatMaterials.Get("City_Trim", TRIM));
        }

        // Bandas horizontales blancas en el fuste de la torre, para que se lea como un rascacielos
        public static void AddTowerBands(Transform tower, float footprint, float baseHeight, float topHeight)
        {
            BoxBatch bands = new BoxBatch();
            for (float y = baseHeight + TOWER_BAND_SPACING; y < topHeight; y += TOWER_BAND_SPACING)
            {
                AddTrimRing(bands, footprint, footprint, y, TOWER_BAND_HEIGHT);
            }
            bands.Build("Bands", tower, FlatMaterials.Get("City_TowerFrame", new Color(0.9f, 0.92f, 0.94f)));
        }

        // Ventanas de una cara. alongX: la cara es perpendicular a Z (se reparte a lo largo de X).
        private static void AddFaceWindows(BoxBatch dark, BoxBatch lit, System.Random random,
            float faceLength, float y, float halfThickness, bool alongX, float side, bool hasDoor)
        {
            int columns = Mathf.Max(1, Mathf.FloorToInt(faceLength / MIN_WINDOW_SPACING));
            float spacing = faceLength / columns;
            float offset = halfThickness + WINDOW_PROTRUSION;

            for (int c = 0; c < columns; c++)
            {
                float along = -faceLength / 2f + spacing * (c + 0.5f);
                if (hasDoor && Mathf.Abs(along) < DOOR_CLEARANCE)
                {
                    continue;
                }

                Vector3 position = alongX
                    ? new Vector3(along, y, offset * side)
                    : new Vector3(offset * side, y, along);
                Vector3 size = alongX
                    ? new Vector3(WINDOW_WIDTH, WINDOW_HEIGHT, WINDOW_DEPTH)
                    : new Vector3(WINDOW_DEPTH, WINDOW_HEIGHT, WINDOW_WIDTH);

                bool isLit = random.NextDouble() < LIT_WINDOW_CHANCE;
                (isLit ? lit : dark).Add(position, size);
            }
        }

        private static void AddTrimRing(BoxBatch batch, float width, float depth, float y, float height = TRIM_HEIGHT)
        {
            float w = width + TRIM_PROTRUSION * 2f;
            float d = depth + TRIM_PROTRUSION * 2f;
            batch.Add(new Vector3(0f, y, depth / 2f), new Vector3(w, height, TRIM_PROTRUSION * 2f));
            batch.Add(new Vector3(0f, y, -depth / 2f), new Vector3(w, height, TRIM_PROTRUSION * 2f));
            batch.Add(new Vector3(width / 2f, y, 0f), new Vector3(TRIM_PROTRUSION * 2f, height, d));
            batch.Add(new Vector3(-width / 2f, y, 0f), new Vector3(TRIM_PROTRUSION * 2f, height, d));
        }
    }
}
