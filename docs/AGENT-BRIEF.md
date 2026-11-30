# Brief del agente — cómo trabajar en Grimorio

Contexto para un modelo (o para mí en una sesión nueva) que empiece a programar **sin preguntar lo ya decidido** y **sin inventar lo no decidido**.

Se lee junto a `docs/GDD.md`. El GDD manda en el diseño; este archivo manda en la implementación.

---

## 1. Rol

Implementar el juego en Unity, **un sistema a la vez**, con verificación del usuario en el editor entre iteraciones.

Desde el 25/11/2026 el agente **controla el editor abierto con el Unity CLI** (paquete `com.unity.pipeline`): compila, regenera la escena, entra en Play, simula teclado, lee la consola y hace capturas. Detalle y trampas en `docs/HANDOFF-CLAUDE-CODE.md` §7. **El usuario sigue siendo el criterio**: juzga las sensaciones y aprueba cada hito. Si el editor no está abierto o el CLI falla, se vuelve al método manual de la sección 8.

---

## 2. Estado actual

| Campo | Valor |
|---|---|
| Fase | M0 cerrado (16/11/2026). **M1 cerrado (25/11/2026)**. **M2 cerrado (27/11/2026)**: el usuario la juega y "se siente justa". **M3 cerrado (30/11/2026)**: Chispa y Susurro "se sienten bien". **M4 cerrado (30/11/2026)**: el bucle de estudio "se siente bien". Siguiente: M5 |
| Unity instalado | Sí: 6000.6.8f1 (Unity 6.6) |
| Paquetes | URP 17.6.0 · Input System 1.20.1 (Active Input Handling: nuevo) · Cinemachine 6.6.0 (API de Cinemachine 3, namespace `Unity.Cinemachine`) · Pipeline 1.0.1 (control del editor desde el Unity CLI) |
| .NET disponible | 10.0.301 (solo valida sintaxis, no compila contra Unity) |
| Proyecto Unity | `C:\Users\DiegoB)\Documents\Grimorio` (plantilla Universal 3D) |
| Git | Rama `main`, remoto https://github.com/DiegoLizarraga/Mana_Overclock (push solo cuando el usuario lo pida). Commits **sin coautor de Claude** |
| Scripts | `InputReader`, `PlayerConfig`, `PlayerMotor`, `ControlScheme`, `CameraConfig`, `ThirdPersonCamera`, `DebugOverlay`, `RainController`, `EnemyStats`, `PatrolRoute`, `EnemyBrain` · editor: `BootstrapSceneBuilder`, `CitySceneBuilder` (+ `CityFacades`, `CityProps`, `CityAtmosphere`, `TowerInterior`, `CityEnemies`), `FlatMaterials`, `BoxBatch`. Escenas: `Bootstrap` (pruebas) y `Ciudad` (El Recinto) |
| Paquete añadido | AI Navigation 2.0.17 (`com.unity.ai.navigation`): NavMeshSurface para hornear el NavMesh de la ciudad (26/11/2026) |
| Documento actual | **GDD v0.4 aprobado (25/11/2026)**: fusión con "Arcanista urbano". Ciudad de neón, autómatas de Vértice, magia contra máquina, protagonista adolescente con capucha gris, estilo low-poly |
| Siguiente tarea | Arrancar M5 (Recinto jugable): antes de programar, acordar con el usuario el orden de iteraciones |
| Pantalla de controles | Al empezar la partida (pausa el juego), H para volver a verla, Enter/Espacio/Esc para cerrarla (`ControlsScreen`, montada por `ControlsScreenBuilder`). Si cambian las teclas de `InputReader`, actualizar su lista |
| Orden de M4 (aprobado 30/11/2026) | 1) el androide ejecuta Arco ✅ · 2) barra de estudio ✅ (`StudyTracker`) · 3) UI de la barra ✅ · 4) grimorio y guardado ✅ (`Grimoire`, menú Grimorio → Borrar hechizos aprendidos) · 5) Arco básico del jugador (aturdir 4 s) ✅ · 6) ajuste y cierre ✅ |
| Opciones provisionales | F2 calidad Baja/Media/Alta (niveles de Unity con su asset de URP en `_Project/Settings/Quality`, creados por `GraphicsQualitySetup`) · F3 día/noche (`DayNightController`, valores en `Data/EnvironmentConfig`). Menú de opciones en M8 |
| Orden de M3 (aprobado 27/11/2026) | 1) maná ✅ · 2) lanzar hechizos ✅ · 3) Susurro ✅ · 4) Chispa ✅ · 5) ajuste y cierre ✅ |
| Orden de M2 (aprobado 26/11/2026) | 1) patrulla ✅ · 2) visibilidad del jugador ✅ · 3) visión con gizmos (10 Hz) ✅ · 4) detección y estados con persecución ✅ · 5) oído y `NoiseSystem` ✅ · 6) ajuste y cierre ✅ |

**Actualizar esta tabla al cerrar cada hito.**

---

## 3. Stack

| Elemento | Decisión | Motivo |
|---|---|---|
| Editor | Unity 6 LTS (6000.x) | Soporte largo |
| Plantilla | 3D (URP) | Luces, post-proceso, rendimiento |
| Física del jugador | `CharacterController` | Predecible, sin Rigidbody |
| IA | `NavMeshAgent` | Patrullas y persecuciones |
| Cámara | Cinemachine 3 | Evita el peor código del proyecto |
| Input | Input System nuevo tras `InputReader` | Cambiar de sistema sin tocar gameplay |
| Datos | ScriptableObjects | Números fuera del código |
| UI | uGUI + TextMeshPro | Más ejemplos y menos fricción |
| Versiones | Git + `.gitignore` de Unity | Desde el día 1 |

**Prohibido:** assets de pago, paquetes sin justificar, dependencias que el usuario no pueda instalar en dos minutos.

---

## 4. Estructura de carpetas

```
Assets/
  _Project/
    Art/
      Characters/
      Environment/
      Animations/
      Materials/
    Audio/
      SFX/
      Music/
    Prefabs/
      Player/
      Enemies/
      Spells/
      Sandbox/
    Scenes/
      Bootstrap.unity
      Recinto.unity
    Scripts/
      Core/            # GameManager, NoiseSystem, GameEvents
      Input/           # InputReader
      Player/          # PlayerMotor, PlayerMana, PlayerSpellcaster, PlayerVisibility, PlayerHealth
      Perception/      # VisionSensor, HearingSensor, DetectionMeter, PerceptionManager
      AI/              # EnemyBrain, PatrolRoute, EnemyTelegraph
      Spells/          # SpellData, SpellCaster, SpellProjectile, Effects/
      Stealth/         # LightVolume, HidingSpot, NoiseEmitter
      Progression/     # Grimoire, StudyTracker, SaveSystem
      Sandbox/         # RecintoDirector, ReactiveObject, EnemySpawner, Objective, Checkpoint
      UI/              # HUD, VisibilityEye, DetectionArc, StudyBar, SpellWheel
      Debug/           # DebugOverlay
      Environment/     # RainController (ambiente: lluvia que se para bajo techo)
    Editor/            # Builders del menú Grimorio: BootstrapSceneBuilder, CitySceneBuilder
                       # (+ CityFacades, CityProps, CityAtmosphere, TowerInterior), FlatMaterials, BoxBatch
    Data/              # .asset de ScriptableObjects
    UI/
```

Todo lo nuestro vive dentro de `_Project/`.

---

## 5. Arquitectura

### Clases y responsabilidades

| Clase | Responsabilidad | No debe hacer |
|---|---|---|
| `GameManager` | Estado global y pausa | Gameplay |
| `NoiseSystem` | Recibir y propagar eventos de ruido | Decidir quién oye |
| `InputReader` | Traducir input a eventos | Decidir qué hacer |
| `PlayerMotor` | Mover, agacharse, correr, gravedad | Hechizos |
| `PlayerVisibility` | Calcular visibilidad 0–100 | Detectar enemigos |
| `PlayerMana` | Gastar y regenerar maná | UI |
| `PlayerSpellcaster` | Lanzar, apuntar, cambiar hechizo | Efectos concretos |
| `PlayerHealth` | Vida, daño, captura | Muerte del juego |
| `PerceptionManager` | Tick centralizado de percepción a 10 Hz | Lógica de un enemigo |
| `VisionSensor` | Cono, raycast, luz | Estado de la IA |
| `HearingSensor` | Escuchar `NoiseSystem` | Visión |
| `DetectionMeter` | Sumar y enfriar detección | Cambiar estados |
| `EnemyBrain` | FSM: Patrol, Suspicious, Alert, Search, Down | Moverse a mano |
| `SecurityCamera` | Sensor fijo: cono y medidor sin oído; alerta a los autómatas cercanos (GDD 6.1) | Perseguir |
| `Interference` | *Glitch* en pantallas y cámaras cercanas al lanzar un hechizo (GDD 6.7) | Efectos de hechizo |
| `PatrolRoute` | Waypoints y pausas | Persecución |
| `EnemyTelegraph` | Anticipación visual y sonora | Daño |
| `SpellData` | Datos de un hechizo (SO) | Comportamiento |
| `SpellCaster` | Ejecutar un `SpellData` | UI |
| `StudyTracker` | Acumular observación y desbloquear | Guardar |
| `Grimoire` | Hechizos conocidos y slots | Input |
| `Objective` | Condición de victoria de una meta del Recinto | Progresión |
| `RecintoDirector` | Abrir capas de enemigos según hechizos aprendidos | IA individual |
| `ReactiveObject` | Objeto que responde a hechizos (vela, barril, puerta) | Efectos de hechizo |
| `EnemySpawner` | Instanciar enemigos en zonas del Recinto | Rutinas |
| `Checkpoint` | Punto de reaparición | Guardado en disco |
| `SaveSystem` | Serializar estado | Reglas de juego |
| `DebugOverlay` | Mostrar estado interno (F1) | Nada en build final |

**Regla:** una clase, una responsabilidad. Si la descripción necesita un "y", se parte.

### Datos (ScriptableObjects)

| Asset | Contiene |
|---|---|
| `PlayerConfig` | Velocidades, alturas, postura, vida, maná, factores de visibilidad |
| `CameraConfig` | Distancia, pitch, sensibilidad de la cámara orbital |
| `SpellData` | Coste, alcance, tiempo de lanzamiento, efecto, estado aplicado |
| `EnemyStats` | Vida, visión, oído, velocidad, telegrafía, hechizo |
| `PatrolRouteData` | Puntos y pausas |
| `RecintoData` | Objetivo, zonas de aparición, capas de progresión |

Ningún número de diseño dentro de un script.

### Comunicación

- `NoiseSystem.Emit(pos, radius, intensity)` es el único canal de ruido.
- `PerceptionManager` hace tick a todos los sensores cada 0.1 s. **Nunca `Update()` por enemigo.**
- Eventos C# (`Action`) para `OnSpellLearned`, `OnDetected`, `OnObjectiveComplete`.
- Sin `FindObjectOfType` en `Update`, sin `SendMessage`.
- Un único singleton tolerado: `GameManager`.

---

## 6. Convenciones

| Elemento | Convención | Ejemplo |
|---|---|---|
| Clases / métodos | PascalCase | `EnemyBrain.EnterSearch()` |
| Campos privados | `_camelCase` | `_detection` |
| Constantes | `UPPER_SNAKE` | `MAX_DETECTION` |
| Eventos | prefijo `On` | `OnSpellLearned` |
| Comentarios | español | `// El guardia investiga el ruido` |
| Identificadores | inglés | |
| Carpetas | PascalCase | `Perception/` |

- Un archivo por clase, mismo nombre.
- `[SerializeField] private` en vez de `public`.
- Sin números mágicos.

---

## 7. Reglas duras

1. **Nunca editar `.meta` a mano.**
2. **Nunca editar `.unity`, `.prefab` o `.asset` como YAML.** Se crean desde el editor: preferentemente con un script de editor (menú `Grimorio/…`) que usa la API de Unity, y si no, con una receta paso a paso. *(Decidido 16/11/2026: la escena de pruebas `Bootstrap` se monta con `BootstrapSceneBuilder`, que se amplía en cada iteración.)*
3. **Nada de assets de pago.**
4. **Un sistema por iteración.**
5. **No se avanza de hito sin criterio de aceptación cumplido.**
6. **No se añade contenido** antes de pulir el sistema actual. No se añaden estancias, enemigos ni hechizos hasta que El Recinto funcione con lo que ya hay.
7. **Si algo no está en el GDD**, se pregunta o se añade al GDD antes de programarlo.
8. **Los números van en ScriptableObjects**, no en scripts.
9. **Prioridad absoluta: M2 (percepción).** Si la percepción no se siente justa, ningún hechizo la salva.
10. **Todo sistema de IA necesita gizmos de depuración.** Sin poder *ver* el cono de visión, es imposible depurar.

---

## 8. Bucle de trabajo

```
1. Acordar el sistema y su criterio de aceptación.
2. El agente escribe scripts y explica qué componente va en qué GameObject.
3. El agente regenera la escena y la prueba en Play con el Unity CLI (números, estados, errores).
   Sin CLI: el usuario pulsa el menú del script de editor y luego Play, y reporta el error literal.
4. El usuario juzga la sensación y aprueba.
5. El agente corrige un solo problema.
6. Repetir hasta cumplir el criterio.
7. Actualizar estado y pasar al siguiente hito.
```

### Qué pedir cuando algo falla

- Texto **completo** del error de consola, con archivo y línea.
- Qué esperaba y qué pasó.
- Si es sensación: "me vio a través de la columna", "el cono es demasiado ancho".
- Clip de 5–10 s si es visual.
- Captura del `DebugOverlay` (F1) si es de IA.

### Qué no hacer

- No pedir "prueba a ver si funciona" sin decir qué mirar.
- No dar diez pasos de configuración sin punto de control.
- No asumir que compila: pedir confirmación de que no hay rojo en la consola.

---

## 9. Definición de terminado

- Compila sin errores ni warnings nuevos.
- Se puede probar en Play sin tocar el inspector.
- Los números vienen de datos.
- Tiene comportamiento definido en los casos límite: sin maná, en oscuridad total, sin línea de vista, enemigo dormido, jugador capturado.
- El usuario lo ha probado y lo considera aceptable.

---

## 10. Resumen para una sesión nueva

> Es **Grimorio**: sigilo 3D en tercera persona en una ciudad de neón. Un adolescente con capucha gris, aprendiz de arcanista, aprende hechizos **observando** cómo los usan contra él los autómatas de la megacorporación Vértice, y su magia analógica sabotea la tecnología. Sin combate cuerpo a cuerpo, sin XP, sin árbol de habilidades, **sin niveles diseñados**: es un sandbox sistémico llamado El Recinto (la planta baja de una torre de Vértice), donde las soluciones nacen de combinar luz, ruido, estados, tecnología y hechizos. El bucle central es *provocar → esconderse → observar → aprender*. Unity 6.6 + URP, `CharacterController`, NavMesh, Cinemachine, ScriptableObjects. La percepción (visión, oído, luz, detección) es el sistema crítico y se construye antes que los hechizos. El agente no puede abrir Unity: el usuario prueba y reporta. Diseño completo en `docs/GDD.md`.

---

## 11. Siguiente tarea concreta

**M1 — Movimiento, cámara y postura.**

Entregables:

1. `InputReader`: mover, cámara, agacharse, correr, interactuar.
2. `PlayerMotor` con `CharacterController`: andar (3.2 m/s), correr (6.0), agachado (1.6), gravedad, giro suave.
3. Cámara orbital con Cinemachine 3 (OrbitalFollow + Decollider). `ThirdPersonCamera` solo aplica `CameraConfig`.
4. `PlayerConfig` y `CameraConfig` como ScriptableObjects con todos esos valores (ver GDD 6.6). Acciones de input definidas en código, sin `.inputactions`.
5. `DebugOverlay` básico (F1) mostrando velocidad y postura.
6. Escena `Bootstrap`: suelo, cuatro cubos de referencia, una rampa, un techo bajo y el jugador como cápsula, generada por `BootstrapSceneBuilder`.

**Orden de iteraciones acordado:** 1) `PlayerConfig` + `InputReader` + `PlayerMotor` con cámara fija ✅ · 2) `DebugOverlay` ✅ · 3) cámara orbital ✅ · 4) agacharse ✅ · 5) ajuste y cierre ✅. **M1 cerrado el 25/11/2026.**

**Criterio de aceptación:** *"puedo moverme, correr y agacharme por el escenario, la cámara orbita con el ratón sin atravesar el suelo, y agacharme se nota en la altura y la velocidad"*.

**No entra en M1:** enemigos, hechizos, maná, visibilidad, UI de juego.
