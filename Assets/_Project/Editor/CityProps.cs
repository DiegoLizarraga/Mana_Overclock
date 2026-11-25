using UnityEngine;

namespace Grimorio.EditorTools
{
    // Pasada 3 de la ciudad: farolas con luz real en los cruces, pasos de cebra, letreros de neón,
    // bancos y papeleras. Las farolas solo van en los cruces a propósito: entre una y otra quedan
    // tramos en penumbra, y esa alternancia de luz y sombra es la base del sigilo (GDD 6.2).
    public static class CityProps
    {
        // Farolas
        private const float LAMP_CORNER_INSET = 0.8f;    // distancia desde el borde de la acera
        private const float LAMP_HEIGHT = 5.5f;
        private const float LAMP_ARM_LENGTH = 1.6f;
        private const float LAMP_LIGHT_RANGE = 14f;
        // El proyecto usa intensidad lineal (cae con el cuadrado de la distancia): a 5.3 m de altura,
        // 30 deja el suelo bajo la farola bien iluminado y a ~10 m ya en penumbra
        private const float LAMP_LIGHT_INTENSITY = 30f;
        private static readonly Color LAMP_POLE = new Color(0.22f, 0.23f, 0.25f);
        private static readonly Color LAMP_LIGHT = new Color(1f, 0.82f, 0.58f);
        private const float LAMP_HEAD_EMISSION = 3f;

        // Pasos de cebra
        private const float CROSSWALK_OFFSET = 1.5f;     // desde el borde del cruce
        private const float CROSSWALK_STRIPE_LENGTH = 2.6f;
        private const float CROSSWALK_STRIPE_WIDTH = 0.5f;
        private const float CROSSWALK_STRIPE_GAP = 0.5f;
        private static readonly Color CROSSWALK = new Color(0.92f, 0.92f, 0.9f);

        // Neones
        private const float NEON_CHANCE = 0.4f;
        private const float NEON_HEIGHT = 3.6f;
        private const float NEON_MAX_WIDTH = 5f;
        private const float NEON_EMISSION = 2.2f;
        private static readonly Color[] NEON_COLORS =
        {
            new Color(1f, 0.2f, 0.6f),   // rosa
            new Color(0.2f, 0.9f, 1f),   // cian
            new Color(0.65f, 0.3f, 1f),  // violeta
            new Color(0.3f, 1f, 0.5f),   // verde
        };

        // Mobiliario
        private const int BENCHES_PER_PARK = 3;
        private static readonly Color WOOD = new Color(0.55f, 0.36f, 0.22f);
        private static readonly Color BIN = new Color(0.2f, 0.35f, 0.25f);

        // Una farola por cruce, en la esquina de la manzana que queda hacia el centro de la ciudad,
        // con una papelera al lado
        public static void AddStreetLights(Transform city, Vector3[] intersections, float streetWidth, float sidewalkHeight)
        {
            Transform lights = new GameObject("StreetLights").transform;
            lights.SetParent(city);

            Material pole = FlatMaterials.Get("City_LampPole", LAMP_POLE);
            Material head = FlatMaterials.GetEmissive("City_LampHead", LAMP_LIGHT, LAMP_HEAD_EMISSION);
            Material bin = FlatMaterials.Get("City_Bin", BIN);

            foreach (Vector3 crossing in intersections)
            {
                float dx = crossing.x <= 0.01f ? 1f : -1f;
                float dz = crossing.z <= 0.01f ? 1f : -1f;
                float inset = streetWidth / 2f + LAMP_CORNER_INSET;
                Vector3 basePosition = new Vector3(crossing.x + dx * inset, sidewalkHeight, crossing.z + dz * inset);

                Transform lamp = new GameObject("StreetLight").transform;
                lamp.SetParent(lights);
                lamp.position = basePosition;

                CitySceneBuilder.CreateBox("Pole", lamp, basePosition + Vector3.up * (LAMP_HEIGHT / 2f),
                    new Vector3(0.18f, LAMP_HEIGHT, 0.18f), pole);

                // El brazo sale hacia el cruce
                Vector3 armDirection = new Vector3(-dx, 0f, -dz).normalized;
                Vector3 armCenter = basePosition + Vector3.up * LAMP_HEIGHT + armDirection * (LAMP_ARM_LENGTH / 2f);
                GameObject arm = CitySceneBuilder.CreateBox("Arm", lamp, armCenter, new Vector3(0.12f, 0.12f, LAMP_ARM_LENGTH), pole);
                arm.transform.rotation = Quaternion.LookRotation(armDirection);
                BootstrapSceneBuilder.RemoveCollider(arm);

                Vector3 headPosition = basePosition + Vector3.up * (LAMP_HEIGHT - 0.1f) + armDirection * LAMP_ARM_LENGTH;
                GameObject headBox = CitySceneBuilder.CreateBox("Head", lamp, headPosition, new Vector3(0.5f, 0.15f, 0.5f), head);
                BootstrapSceneBuilder.RemoveCollider(headBox);

                GameObject lightObject = new GameObject("Light");
                lightObject.transform.SetParent(lamp);
                lightObject.transform.position = headPosition + Vector3.down * 0.2f;
                Light light = lightObject.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = LAMP_LIGHT_RANGE;
                light.intensity = LAMP_LIGHT_INTENSITY;
                light.color = LAMP_LIGHT;
                light.shadows = LightShadows.None;

                // Papelera junto a la farola, sobre la acera
                Vector3 binPosition = basePosition + new Vector3(dx * 1.2f, 0.45f, 0f);
                CitySceneBuilder.CreateBox("Bin", lamp, binPosition, new Vector3(0.5f, 0.9f, 0.5f), bin);
            }
        }

        // Pasos de cebra en los cuatro accesos de cada cruce
        public static void AddCrosswalks(Transform city, Vector3[] intersections, float streetWidth, float cityHalfSize)
        {
            BoxBatch stripes = new BoxBatch();
            float distance = streetWidth / 2f + CROSSWALK_OFFSET;
            float usable = streetWidth - 1f;
            int count = Mathf.FloorToInt(usable / (CROSSWALK_STRIPE_WIDTH + CROSSWALK_STRIPE_GAP));
            float start = -(count - 1) * (CROSSWALK_STRIPE_WIDTH + CROSSWALK_STRIPE_GAP) / 2f;

            foreach (Vector3 crossing in intersections)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    // Accesos norte/sur: rayas a lo largo de Z repartidas en X
                    float z = crossing.z + side * distance;
                    if (Mathf.Abs(z) < cityHalfSize)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            float x = crossing.x + start + i * (CROSSWALK_STRIPE_WIDTH + CROSSWALK_STRIPE_GAP);
                            stripes.Add(new Vector3(x, 0.006f, z), new Vector3(CROSSWALK_STRIPE_WIDTH, 0.012f, CROSSWALK_STRIPE_LENGTH));
                        }
                    }

                    // Accesos este/oeste: rayas a lo largo de X repartidas en Z
                    float xAccess = crossing.x + side * distance;
                    if (Mathf.Abs(xAccess) < cityHalfSize)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            float zStripe = crossing.z + start + i * (CROSSWALK_STRIPE_WIDTH + CROSSWALK_STRIPE_GAP);
                            stripes.Add(new Vector3(xAccess, 0.006f, zStripe), new Vector3(CROSSWALK_STRIPE_LENGTH, 0.012f, CROSSWALK_STRIPE_WIDTH));
                        }
                    }
                }
            }

            stripes.Build("Crosswalks", city, FlatMaterials.Get("City_Crosswalk", CROSSWALK));
        }

        // Letrero de neón sobre la puerta de algunos edificios. El edificio tiene el origen en su base.
        public static void AddNeonSign(Transform building, float width, float depth, float doorSide, System.Random random)
        {
            if (random.NextDouble() > NEON_CHANCE)
            {
                return;
            }

            int colorIndex = random.Next(NEON_COLORS.Length);
            Material neon = FlatMaterials.GetEmissive($"City_Neon_{colorIndex}", NEON_COLORS[colorIndex], NEON_EMISSION);
            float signWidth = Mathf.Min(width * 0.6f, NEON_MAX_WIDTH);

            GameObject sign = CitySceneBuilder.CreateBox("NeonSign", building,
                building.position + new Vector3(0f, NEON_HEIGHT, (depth / 2f + 0.12f) * doorSide),
                new Vector3(signWidth, 0.7f, 0.15f), neon);
            BootstrapSceneBuilder.RemoveCollider(sign);
        }

        // Bancos de madera repartidos por un parque
        public static void AddParkBenches(Transform block, Vector3 center, float lot, float groundHeight, System.Random random)
        {
            Material wood = FlatMaterials.Get("City_Wood", WOOD);
            Material metal = FlatMaterials.Get("City_LampPole", LAMP_POLE);

            for (int i = 0; i < BENCHES_PER_PARK; i++)
            {
                float x = (float)(random.NextDouble() - 0.5) * (lot - 6f);
                float z = (float)(random.NextDouble() - 0.5) * (lot - 6f);
                float angle = random.Next(4) * 90f;

                Transform bench = new GameObject("Bench").transform;
                bench.SetParent(block);
                bench.position = center + new Vector3(x, groundHeight, z);
                bench.rotation = Quaternion.Euler(0f, angle, 0f);

                // Piezas en local del banco (el builder coloca en mundo, así que se rota a mano)
                AddLocalBox(bench, "Seat", new Vector3(0f, 0.45f, 0f), new Vector3(1.8f, 0.1f, 0.5f), wood, true);
                AddLocalBox(bench, "Back", new Vector3(0f, 0.75f, -0.22f), new Vector3(1.8f, 0.45f, 0.08f), wood, false);
                AddLocalBox(bench, "LegL", new Vector3(-0.75f, 0.2f, 0f), new Vector3(0.08f, 0.4f, 0.45f), metal, false);
                AddLocalBox(bench, "LegR", new Vector3(0.75f, 0.2f, 0f), new Vector3(0.08f, 0.4f, 0.45f), metal, false);
            }
        }

        private static void AddLocalBox(Transform parent, string name, Vector3 localPosition, Vector3 size, Material material, bool keepCollider)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = localPosition;
            box.transform.localScale = size;
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
            if (!keepCollider)
            {
                BootstrapSceneBuilder.RemoveCollider(box);
            }
        }
    }
}
