# Brief del agente — cómo trabajar en Brasa

Este archivo es el contexto que un modelo (o yo, en una sesión nueva) necesita para empezar a programar **sin preguntar lo que ya está decidido** y **sin inventar lo que no está decidido**.

Se lee junto con `docs/GDD.md`. El GDD manda en el diseño; este archivo manda en la implementación.

---

## 1. Rol

Implementar el juego en Unity, **un sistema a la vez**, con verificación del usuario en el editor entre iteraciones.

El agente no puede abrir Unity ni ejecutar la escena. El usuario es los ojos, las manos y el *playtest*. Esa restricción define todo el método de trabajo de la sección 8.

---

## 2. Estado actual

| Campo | Valor |
|---|---|
| Fase | Preproducción (M0) |
| Unity instalado | **No** (verificado: no hay Unity Hub ni Editor en el equipo) |
| .NET disponible | 10.0.301 (solo sirve para validar sintaxis de C#, no para compilar contra Unity) |
| Proyecto Unity | No creado |
| Scripts | Ninguno |
| Siguiente tarea | Crear el proyecto Unity y arrancar M1 (movimiento + cámara) |

**Actualizar esta tabla al cerrar cada hito.**

---

## 3. Stack

| Elemento | Decisión | Motivo |
|---|---|---|
| Editor | Unity 6 LTS (6000.x) | Versión LTS con soporte largo |
| Plantilla | 3D (URP) | Rendimiento y post-proceso gratis |
| Lenguaje | C# | |
| Física del jugador | `CharacterController` | Comportamiento predecible, sin peleas con Rigidbody |
| Física de enemigos | `NavMeshAgent` + `CharacterController` | Navegación integrada |
| Cámara | Cinemachine 3 (incluido en Unity 6) | Ahorra el peor código del proyecto |
| Input | Input System nuevo, envuelto en `InputReader` | Permite cambiar de sistema sin tocar la lógica |
| Datos | ScriptableObjects | Números fuera del código |
| UI | UI Toolkit o uGUI + TextMeshPro | uGUI si hay dudas: más ejemplos |
| Control de versiones | Git + `.gitignore` de Unity | Obligatorio desde el día 1 |

**Prohibido:** assets de pago, paquetes sin justificar, dependencias que el usuario no pueda instalar en 2 minutos.

---

## 4. Estructura de carpetas

```
Assets/
  _Project/                 # todo lo nuestro, separado de paquetes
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
      FX/
    Scenes/
      Bootstrap.unity
      Arena_01.unity
      Arena_02.unity
      Arena_03.unity
      Arena_04.unity
    Scripts/
      Core/                 # GameManager, GameState, eventos globales
      Input/                # InputReader
      Player/               # PlayerMotor, PlayerCombat, PlayerHealth, PlayerStamina
      Camera/               # ThirdPersonCamera, LockOn
      Combat/               # Hitbox, Damageable, DamageInfo, Poise, HitStop
      Enemies/              # EnemyBrain, EnemyStats, EnemyAttack
      Progression/          # BrasaWallet, UpgradeSystem, SaveSystem
      UI/                   # HUD, Menus, UpgradeShopUI
      Data/                 # ScriptableObjects
      Utils/                # Extensiones, helpers
    Data/                   # Los .asset (instancias de ScriptableObjects)
    UI/
```

Convención: **todo lo creado por el proyecto vive dentro de `_Project/`**. El guion bajo lo deja arriba en el explorador y evita mezclarlo con paquetes importados.

---

## 5. Arquitectura

### Clases y responsabilidades

| Clase | Responsabilidad | No debe hacer |
|---|---|---|
| `GameManager` | Estado global (menú, juego, pausa, derrota) | Combate, movimiento |
| `InputReader` | Traducir input a eventos C# | Decidir qué hacer con el input |
| `PlayerMotor` | Mover, girar, aplicar gravedad | Atacar, decidir animaciones |
| `PlayerStamina` | Gastar y regenerar stamina | UI |
| `PlayerHealth` | Vida, daño, invulnerabilidad, muerte | Efectos visuales |
| `PlayerCombat` | Combo, ventanas de daño, parry, bloqueo | Mover al jugador |
| `ThirdPersonCamera` | Orbita, colisión, sacudida | Leer input directamente |
| `LockOnController` | Adquirir, retener y soltar objetivo | Mover la cámara |
| `Hitbox` | Detectar objetivos durante una ventana activa | Aplicar daño (delega en `Damageable`) |
| `Damageable` | Recibir `DamageInfo` y aplicar vida/poise | Saber quién golpeó |
| `HitStop` | Congelar `Time.timeScale` brevemente | Nada más |
| `EnemyBrain` | Máquina de estados: Idle, Chase, Attack, Stagger, Dead | Movimiento directo |
| `ArenaManager` | Oleadas, conteo, victoria | Progresión |
| `UpgradeSystem` | Comprar y aplicar mejoras | UI |
| `SaveSystem` | Serializar y cargar estado | Reglas de juego |

**Regla:** una clase, una responsabilidad. Si una clase tiene "y" en la descripción, se parte.

### Datos (ScriptableObjects)

| Asset | Contiene |
|---|---|
| `PlayerConfig` | Velocidades, stamina, vida, tiempos de esquiva |
| `AttackData` | Daño, alcance, duración, ventana de daño, coste, hitstop |
| `EnemyStats` | Vida, daño, velocidad, tiempos de telegrafía, brasa que suelta |
| `WaveData` | Lista de enemigos y orden de aparición |
| `ArenaData` | Oleadas, escena, recompensa |
| `UpgradeData` | Nombre, coste, efecto, nivel máximo |

Ningún número de diseño se escribe directamente en un script.

### Comunicación

- Eventos C# (`Action`) para lo local y lo global: `OnDamaged`, `OnDied`, `OnWaveCleared`.
- Sin `FindObjectOfType` en `Update`.
- Sin `SendMessage`.
- Un solo singleton tolerado: `GameManager`. Si aparece un segundo, se revisa la arquitectura.

---

## 6. Convenciones de código

| Elemento | Convención | Ejemplo |
|---|---|---|
| Clases y métodos | PascalCase | `PlayerCombat.ApplyDamage()` |
| Campos privados | `_camelCase` | `_currentStamina` |
| Propiedades públicas | PascalCase | `public float CurrentStamina` |
| Constantes | `UPPER_SNAKE` | `MAX_COMBO_STEPS` |
| ScriptableObjects | sufijo `Data` o `Config` | `HuecoStats` |
| Eventos | prefijo `On` | `OnParrySuccess` |
| Comentarios | español | `// Ventana activa del golpe` |
| Identificadores | inglés | |
| Carpetas | PascalCase | `Player/` |

- Un archivo por clase, con el mismo nombre que la clase.
- `[SerializeField] private` en lugar de `public` para exponer en el inspector.
- Nada de `Update()` si se puede usar un evento.
- Nada de números mágicos: constantes o datos.

---

## 7. Reglas duras

1. **Nunca editar archivos `.meta` a mano.** Rompe las referencias del proyecto.
2. **Nunca editar `.unity`, `.prefab` o `.asset` como texto YAML.** Siempre se crean desde el editor o por código. Si hace falta un prefab, se da la receta paso a paso.
3. **Nada de assets de pago.**
4. **Un sistema por iteración.** No se entrega movimiento + combate + HUD en el mismo mensaje.
5. **No se avanza de hito sin criterio de aceptación cumplido.**
6. **No se añade contenido** (enemigos, arenas, mecánicas) antes de cerrar el hito de pulido del sistema actual.
7. **Si algo no está en el GDD, se pregunta o se anota en `docs/GDD.md`** antes de implementarlo.
8. **Cada cambio de números se hace en el ScriptableObject**, no en el script.
9. **El usuario tiene la última palabra** sobre sensaciones ("se siente pesado", "va demasiado rápido"); los números de la tabla son punto de partida, no ley.

---

## 8. Bucle de trabajo

```
1. Acordar el sistema y su criterio de aceptación.
2. El agente escribe los scripts y explica qué componente va en qué GameObject.
3. El usuario monta la escena siguiendo los pasos.
4. El usuario pulsa Play y reporta: error de consola (texto literal) o sensación ("se va de lado").
5. El agente corrige un solo problema.
6. Repetir hasta cumplir el criterio.
7. Actualizar el estado en este archivo y pasar al siguiente hito.
```

### Qué pedirle al usuario cuando algo falla

- El **texto completo** del error de consola, con el número de línea.
- Qué esperaba que pasara y qué pasó.
- Si es sensación: velocidad, dirección, momento del fallo.
- Un clip de 5–10 s si es visual.

### Qué no hacer

- No pedirle que "pruebe a ver si funciona" sin decirle qué mirar.
- No dar diez pasos de configuración de golpe sin puntos de control.
- No asumir que un script compila: pedir confirmación de que no hay errores en rojo.

---

## 9. Definición de "terminado" por sistema

Un sistema está terminado cuando:

- Compila sin errores ni warnings nuevos.
- Se puede probar en Play sin tocar el inspector.
- Los números vienen de datos, no del código.
- Tiene un comportamiento claro en el caso límite (morir, quedarse sin stamina, salir de rango).
- El usuario lo ha probado y ha dicho que se siente aceptable.

---

## 10. Resumen para una sesión nueva

Si retomas el proyecto sin contexto, lee esto:

> Es **Brasa**: acción 3D en tercera persona, arenas, combate cuerpo a cuerpo con esquiva, parry y poise. Unity 6 LTS + URP. Jugador con `CharacterController`, cámara con Cinemachine, enemigos con `NavMeshAgent`. Todos los números viven en ScriptableObjects. Se construye por hitos (M1 movimiento → M7 pulido) y no se avanza sin criterio de aceptación. El agente no puede abrir Unity: el usuario prueba y reporta. Los detalles de diseño están en `docs/GDD.md`.

---

## 11. Siguiente tarea concreta

**M1 — Movimiento y cámara.**

Entregables:

1. `InputReader` con las acciones de mover, cámara, esquivar y correr.
2. `PlayerMotor` con `CharacterController`: caminar, correr, gravedad, giro.
3. `PlayerStamina` con gasto al esquivar y regeneración con retardo.
4. `ThirdPersonCamera` orbital con colisión contra paredes.
5. Escena `Bootstrap` con suelo, cuatro cubos de referencia y el jugador como cápsula.
6. Instrucciones numeradas para montar la escena en Unity.

Criterio de aceptación: *"puedo moverme por el escenario, la cámara orbita con el ratón sin atravesar el suelo, y la esquiva se siente inmediata"*.
