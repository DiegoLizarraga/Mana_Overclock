# Handoff — Grimorio para Claude Code

Documento autocontenido para que otra herramienta (Claude Code, un modelo nuevo, o yo en otra sesión) entienda el proyecto **sin leer toda la conversación previa**.

**Fecha:** 16 de noviembre de 2026
**Estado del proyecto:** M0 cerrado. Proyecto de Unity creado en `Documents\Grimorio`, sin código todavía. En curso: M1. Estado detallado en `docs/AGENT-BRIEF.md` §2.
**Documentos fuente:** `docs/GDD.md` (diseño completo, v0.3.1) y `docs/AGENT-BRIEF.md` (implementación).

---

## 1. Resumen en una frase

Juego de **sigilo 3D en tercera persona** donde un aprendiz de mago aprende hechizos **observando** a los enemigos usarlos contra él, en un **sandbox sistémico** (no hay niveles diseñados).

---

## 2. Historia de la idea (importante para no confundirse)

La conversación pasó por tres etapas. **Solo la tercera está vigente.**

| Etapa | Idea | Estado |
|---|---|---|
| 1 | Ayuda general: "¿qué tan difícil es hacer un juego?" | Conversación |
| 2 | **Brasa**: acción 3D, arenas, combate cuerpo a cuerpo | **Descartado.** Archivado en `docs/archive/` |
| 3 | **Grimorio**: sigilo, magia, aprender observando | **Vigente** |

Si encuentras archivos con "Brasa", "poise", "parry", "oleadas" o "stamina de combate": son de la etapa descartada. **No los uses como base.**

### Decisiones del usuario que definieron el proyecto

- Quiere 3D con **personaje animado, cámara y combate** (luego sustituido por magia).
- **No** quiere un juego típico de atacar: quiere **sigilo, ataques a distancia y esconderse**.
- Quiere **soluciones creativas**: dormir al enemigo, distraerlo, actuar mientras está ocupado.
- **No** quiere niveles con soluciones diseñadas. Quiere un **sandbox**.
- Todavía no tiene Unity instalado.

---

## 3. El juego

### Pitch

> Eres un aprendiz sin grimorio. En el Sanctum los magos no enseñan: guardan. Pero un hechizo no se puede esconder mientras se lanza. Así que haces lo único que puedes: **provocas, te escondes y miras**. Cada poder de tu grimorio te lo dio alguien intentando atraparte.

### Pilares

1. **Aprender mirando.** El conocimiento es el botín. Observar es la mecánica central.
2. **Un hechizo, muchos usos.** Cada hechizo interactúa con al menos tres sistemas.
3. **La violencia es la salida cara.** Puedes atacar, pero hace ruido, alerta a todos y no aprendes nada.
4. **Ser visto no es perder.** La detección abre una persecución, y una persecución es una oportunidad de desaparecer.

### Ficha

| Campo | Valor |
|---|---|
| Nombre clave | Grimorio |
| Género | Sigilo 3D sistémico, sandbox de magia |
| Perspectiva | Tercera persona, cámara orbital con apuntado |
| Plataforma | PC (Windows), teclado + ratón |
| Duración de sesión | 15–40 min, sin final |
| Tono | Misterioso, nocturno, sin gore |
| Referencias | Dishonored, Thief, Hitman, Mark of the Ninja, Untitled Goose Game |

---

## 4. El bucle central (lo más importante del diseño)

```
haces ruido a propósito
  → el guardia investiga
    → usa SU hechizo para buscarte
      → tú lo observas desde un escondite
        → llenas la barra de estudio (4 s)
          → aprendes el hechizo
```

**Por qué funciona:** aprender exige que el enemigo *actúe*, y el enemigo solo actúa si lo provocas. Eso obliga a un ciclo constante de riesgo controlado: quieres que te persigan, pero no que te atrapen.

**Si este bucle no es divertido, el proyecto no tiene sentido.** Hay que probarlo en el hito 3, no al final.

---

## 5. Sistemas núcleo y números

Todos los números son **valores iniciales** y deben vivir en ScriptableObjects, nunca dentro de un script.

### 5.1 Percepción enemiga

**Visión**

| Parámetro | Valor |
|---|---|
| Cono | 110° |
| Alcance con luz | 16 m |
| Alcance en penumbra | 9 m |
| Alcance en oscuridad total | 3 m |
| Requiere línea de vista | Sí (raycast) |

**Medidor de detección (0–100)**

| Situación | Velocidad |
|---|---|
| En el cono, de pie, iluminado, cerca | ~55/s (detectado en 1.8 s) |
| Agachado en penumbra, lejos | ~12/s |
| Fuera del cono o sin línea de vista | −25/s |

| Umbral | Estado |
|---|---|
| 0–34 | Patrulla |
| 35–99 | Sospecha |
| 100 | Alerta (persigue y avisa) |

**Oído** (eventos de ruido, no física)

| Acción | Radio |
|---|---|
| Andar | 2 m |
| Correr | 8 m |
| Agachado | 0.5 m |
| Hechizo lanzado | 6 m |
| Puerta | 12 m |
| Objeto tirado | 8 m |
| Silbido | 14 m |

Las paredes reducen el radio un 50% por muro. El ruido no atraviesa el suelo.

**Estados de IA:** `Patrulla → Sospecha → Alerta → Búsqueda → Patrulla`. La búsqueda dura 12 s.

### 5.2 Luz y sombra

```
visibilidad = luz_recibida × factor_postura × factor_movimiento × factor_distancia
```

| Factor | Valor |
|---|---|
| De pie | 1.0 |
| Agachado | 0.45 |
| Quieto | 0.8 |
| Corriendo | 1.4 |

La oscuridad total **no** es invulnerabilidad: a 3 m te ven igual. El HUD muestra un **ojo** que se abre y se cierra con la visibilidad. Es la información más importante de la pantalla.

### 5.3 Estados alterados (los verbos del juego)

| Estado | Efecto | Duración | Se rompe con |
|---|---|---|---|
| Dormido | No percibe ni actúa | 60 s | Ruido fuerte, daño |
| Distraído | Va al punto indicado | 8 s | Ver al jugador |
| Cegado | Cono de visión a 0 | 5 s | — |
| Silenciado | No pide ayuda | 10 s | — |
| Atado | No se mueve | 4 s | Daño |
| Mojado | Conduce electricidad, apaga velas | 30 s | — |
| Ardiendo | Ruido, luz, daño | 6 s | Agua |

Regla: **todo estado debe ser visible** (postura, icono, sonido). Si el jugador no puede saber que un guardia está dormido, el estado no existe.

### 5.4 Maná

| Parámetro | Valor |
|---|---|
| Máximo | 100 |
| Regeneración | 5/s |
| Retardo tras lanzar | 2.5 s |
| Regeneración con enemigo en alerta | 2/s |

### 5.5 Movimiento

Andar 3.2 m/s · Correr 6.0 · Agachado 1.6 · Gravedad −20 · **Sin salto** (escaleras y rampas, no plataformas).

Aceleración 0.1 s · giro suave 0.1 s · altura 1.8 m de pie / 1.1 m agachado · transición 0.15 s · agacharse en modo alternar (configurable) · `Shift` agachado te levanta si hay sitio. Cámara: Cinemachine 3, distancia 4 m, pitch −30°/70°. Detalle en GDD 6.6.

### 5.6 Vida

60 de vida. Un Vigía hace 20 de daño: tres impactos. Al morir o ser capturado se reinicia en el último checkpoint, **sin perder hechizos**.

---

## 6. Hechizos (6 en la versión 1)

| # | Hechizo | Coste | Alcance | Efecto | Usos creativos |
|---|---|---|---|---|---|
| 1 | **Chispa** | 8 | 15 m | Proyectil débil, hace luz y ruido | Encender velas, quemar cuerdas, distraer, ver si hay alguien en una esquina |
| 2 | **Susurro** | 10 | 20 m | Sonido en un punto exacto | Atraer guardias, vaciar una sala, cubrir tus pasos |
| 3 | **Sueño** | 20 | 8 m | Duerme a un humanoide si no te ha visto | Dormir al de la puerta, dormir a dos seguidos |
| 4 | **Tinieblas** | 15 | Área 6 m | Apaga luces y crea sombra densa | Abrir ruta, apagar la lámpara del guardia, esconderse en el sitio obvio |
| 5 | **Atadura** | 12 | 6 m | Inmoviliza 4 s, sin ruido | Congelar al que viene, escapar de una persecución |
| 6 | **Eco** | 18 | 10 m | Ilusión que camina 6 s y atrae miradas | Vaciar un pasillo, que se persigan entre ellos |

**Reservados para la versión 2, no programar:** Levitar, Silencio, Visión lejana, Transmutar, Escudo.

### Cómo se aprende un hechizo

1. El enemigo debe **lanzarlo** (solo lo hace en Sospecha o Búsqueda).
2. El jugador debe estar a **menos de 12 m**, con el enemigo **en pantalla**, sin estar detectado.
3. Se llena una **barra de estudio de 4 s** acumulados.
4. Si te detecta, la barra se vacía **a la mitad**, no a cero.
5. Al llenarse: el hechizo entra al grimorio y se guarda inmediatamente.

### Combinaciones (versión 1.1, solo si sobra tiempo)

| Combinación | Resultado |
|---|---|
| Mojado + Chispa | Aturde |
| Susurro + Sueño | Duerme a quien va a investigar |
| Tinieblas + Eco | Nadie distingue cuál eres |
| Atadura + Chispa | Guardia atado y ardiendo (letal, ruidoso) |

---

## 7. Enemigos

Cada arquetipo existe para **enseñar un hechizo** y para amenazar de una forma distinta.

| Enemigo | Vida | Visión | Oído | Hechizo | Lo lanza cuando | Aprendes |
|---|---|---|---|---|---|---|
| **Vigía** | 30 | Normal | Normal | Chispa (ilumina un punto) | Está en Búsqueda | Chispa |
| **Celador** | 45 | +25% alcance | −50% radio | Susurro (ruido para sacarte) | Está en Sospecha | Susurro |
| **Sacerdote** | 25 | −30% | Normal | Sueño (intenta dormirte) | Te ha visto a medias | Sueño |
| **Custodio** | 80 | Normal | Normal | Atadura (te inmoviliza) | Te persigue | Atadura |
| **Maestro** | 150 | Excelente | Excelente | Todos | Según fase | — (jefe) |

Reglas de IA:

- **Siempre telegrafía** (0.6–0.9 s de animación y sonido). Si el jugador muere por algo que no vio, es un bug de diseño.
- Rutinas de 3–6 puntos con pausas de 2–5 s.
- Las rutinas son públicas: se aprenden observando.

---

## 8. Progresión (sin niveles)

**Lo que progresa:** hechizos aprendidos (6), espacios de hechizo (2 al inicio, 4 al final), conocimiento del espacio (del jugador), objetos (pociones de maná, llaves).

**Lo que NO existe:** XP, niveles de personaje, puntos de habilidad, árbol de habilidades, equipo, mejoras numéricas. **El personaje no se vuelve más fuerte: se vuelve más capaz.**

**Guardado:** autoguardado al aprender un hechizo y al alcanzar un objetivo. `PlayerPrefs` en el MVP; JSON en `persistentDataPath` después.

---

## 9. El Recinto (el sandbox)

**No hay niveles diseñados.** Hay una zona cerrada de ~40 × 40 m:

- Patio central con pilares, escaleras y una fuente.
- Cuatro estancias conectadas: dormitorio, biblioteca, capilla, almacén.
- Objetos con reacciones: velas, barriles, cuerdas, puertas, campanas, agua.
- 3–6 enemigos con rutinas que siguen sin ti.
- Un objetivo simple y sistémico (robar un objeto, apagar una llama, llegar a una torre).

### Reglas de simulación (sustituyen al diseño de niveles)

1. Todo objeto reacciona de forma predecible a un hechizo. Si el jugador puede imaginar que funciona, funciona.
2. Los enemigos reaccionan a lo que pasa, no a lo que el diseñador previó.
3. Ninguna solución es única: si algo funciona demasiado bien, el sistema le pone un coste (ruido, maná, tiempo).
4. La información es consistente. Lo visible es lo real.
5. El espacio se lee sin minimapa.

### Capas de progresión

| Etapa | Enemigos | Hechizo |
|---|---|---|
| 1 | 2 Vigías | Chispa |
| 2 | + Celador | Susurro |
| 3 | + Sacerdote | Sueño |
| 4 | + Custodio | Atadura y Tinieblas |
| 5 | + Maestro | — (prueba final) |

Cada capa se abre al aprender el hechizo de la anterior.

**Nota:** los niveles, las tres rutas y la narrativa están **aplazados, no descartados**. No se implementan hasta que el sandbox funcione.

---

## 10. Fuera de alcance para la versión 1

Combate cuerpo a cuerpo · árbol de habilidades · XP · inventario complejo · crafting · mundo abierto · diálogos ramificados · multijugador · ciclo día/noche · física de telas o agua · gamepad · móvil y consolas · voces.

Cada punto es una idea buena. Ninguna entra antes de terminar los hitos.

---

## 11. Hitos y criterios de aceptación

| # | Hito | Criterio |
|---|---|---|
| M0 | Documento y repo | GDD aprobado, Git inicializado |
| M1 | Movimiento y cámara | Cápsula que anda, corre, se agacha, con cámara orbital. Sin enemigos. Se siente bien |
| M2 | **Percepción** | Un guardia patrulla, te ve, sospecha, te persigue y te pierde. Sin hechizos. *Decide el proyecto* |
| M3 | Hechizos base | Chispa y Susurro: ruido, luz, distracción, maná |
| M4 | Aprender observando | Barra de estudio, UI, guardado del hechizo |
| M5 | Recinto jugable | Objetivo, checkpoint, detección, captura y reinicio |
| M6 | **Sandbox integrado** | El Recinto completo: 4 estancias, objetos reactivos, 3–6 enemigos, capas |
| M7 | Contenido de sistemas | 6 hechizos, 5 enemigos, combinaciones, Maestro |
| M8 | Pulido | Menús, audio, equilibrio, build final |

**M2 y M6 son los dos puntos donde el proyecto se puede caer.**

---

## 12. Stack y arquitectura

| Elemento | Decisión |
|---|---|
| Editor | **Unity 6 LTS (6000.x)** |
| Plantilla | 3D (URP) |
| Jugador | `CharacterController` |
| IA | `NavMeshAgent` |
| Cámara | Cinemachine 3 |
| Input | Input System nuevo, tras `InputReader` |
| Datos | ScriptableObjects |
| UI | uGUI + TextMeshPro |
| Versiones | Git + `.gitignore` de Unity |

**Prohibido:** assets de pago y paquetes sin justificar.

### Estructura

```
Assets/_Project/
  Art/ Audio/ Prefabs/ Scenes/ Data/ UI/
  Scripts/
    Core/         GameManager, NoiseSystem, GameEvents
    Input/        InputReader
    Player/       PlayerMotor, PlayerMana, PlayerSpellcaster, PlayerVisibility, PlayerHealth
    Perception/   VisionSensor, HearingSensor, DetectionMeter, PerceptionManager
    AI/           EnemyBrain, PatrolRoute, EnemyTelegraph
    Spells/       SpellData, SpellCaster, SpellProjectile, Effects/
    Stealth/      LightVolume, HidingSpot, NoiseEmitter
    Progression/  Grimoire, StudyTracker, SaveSystem
    Sandbox/      RecintoDirector, ReactiveObject, EnemySpawner, Objective, Checkpoint
    UI/           HUD, VisibilityEye, DetectionArc, StudyBar, SpellWheel
    Debug/        DebugOverlay
```

### Decisiones técnicas clave

- `NoiseSystem.Emit(pos, radius, intensity)` es el **único** canal de ruido. Nada de física ni `AudioSource` para propagar sonido.
- `PerceptionManager` hace tick a todos los sensores a **10 Hz**. Nunca un `Update()` por enemigo.
- Los números de diseño viven en ScriptableObjects.
- `DebugOverlay` (tecla F1) + gizmos de visión desde el hito 2. Sin poder *ver* el cono de visión, la IA es imposible de depurar.

### Convenciones

Clases y métodos en `PascalCase` · campos privados `_camelCase` · constantes `UPPER_SNAKE` · eventos con prefijo `On` · **identificadores en inglés, comentarios en español** · un archivo por clase · `[SerializeField] private` en vez de `public`.

---

## 13. Reglas duras de trabajo

1. **Nunca editar `.meta` a mano.**
2. **Nunca editar `.unity`, `.prefab` o `.asset` como YAML.** Se crean desde el editor; se da la receta paso a paso.
3. Nada de assets de pago.
4. **Un sistema por iteración.** No entregar movimiento + combate + HUD en el mismo mensaje.
5. **No se avanza de hito sin criterio de aceptación cumplido.**
6. **No se añade contenido** antes de pulir el sistema actual.
7. Si algo no está en el GDD, se pregunta o se documenta antes de programarlo.
8. Los números se cambian en ScriptableObjects, no en scripts.
9. El usuario tiene la última palabra sobre las sensaciones; las tablas son punto de partida.
10. **Prioridad absoluta: M2 (percepción).** Si la percepción no se siente justa, ningún hechizo la salva.

### Restricción del entorno

**Claude Code no puede abrir el editor de Unity ni hacer *playtest*.** El usuario es los ojos y las manos:

- Se escribe el script.
- Se explican los pasos numerados para montar la escena.
- El usuario pulsa Play y reporta el error literal de consola o la sensación.
- Se corrige **un solo problema** por vuelta.

Nunca pedir "prueba a ver si funciona" sin decir qué mirar. Nunca asumir que compila: pedir confirmación de que no hay errores en rojo.

---

## 14. Estado real del equipo

| Campo | Valor |
|---|---|
| Ruta del proyecto | `C:\Users\DiegoB)\Documents\Grimorio` |
| Git | Inicializado, rama `main` |
| Unity | 6000.6.8f1 (Unity 6.6) · URP 17.6.0 · Input System 1.20.1 · Cinemachine 6.6.0 (API de Cinemachine 3) |
| .NET | 10.0.301 (solo valida sintaxis, no compila contra Unity) |
| Proyecto Unity | Creado con la plantilla Universal 3D |
| Scripts | Ninguno |
| Documentos | `docs/GDD.md` v0.3.1, `docs/AGENT-BRIEF.md`, `docs/archive/` (Brasa) |

---

## 15. Decisiones abiertas (pendientes de respuesta del usuario)

| # | Pregunta | Recomendación |
|---|---|---|
| 1 | ¿Objetivo simple en El Recinto o sandbox puro sin objetivo? | Objetivo simple: evita "no sé qué hacer" en la primera sesión |
| 2 | ¿Cuál es la primera cosa que el jugador debe poder hacer? | Movimiento y sigilo, pero confirmarlo antes de escribir código |
| 3 | ¿Instala Unity aquí o en otra máquina? | Necesario para probar M1 |

Ninguna bloquea el diseño, pero la 1 y la 3 sí bloquean el arranque.

---

## 16. Primer paso concreto (M1)

**Objetivo:** cápsula que anda, corre, se agacha y gira, con cámara orbital. Sin enemigos, sin hechizos, sin UI de juego.

Entregables:

1. `InputReader`: mover, cámara, agacharse, correr, interactuar.
2. `PlayerMotor` con `CharacterController`: andar 3.2, correr 6.0, agachado 1.6, gravedad, giro suave.
3. Cámara orbital con Cinemachine 3 (OrbitalFollow + Decollider). `ThirdPersonCamera` solo aplica `CameraConfig`.
4. `PlayerConfig` y `CameraConfig` (ScriptableObjects) con todos esos valores. Acciones de input definidas en código, sin `.inputactions`.
5. `DebugOverlay` básico (F1): velocidad y postura.
6. Escena `Bootstrap`: suelo, cuatro cubos de referencia, una rampa y el jugador como cápsula.
7. Instrucciones numeradas para montarla en Unity.

**Criterio de aceptación:** *"puedo moverme, correr y agacharme por el escenario, la cámara orbita con el ratón sin atravesar el suelo, y agacharme se nota en la altura y la velocidad"*.

---

## 17. Prompt sugerido para arrancar Claude Code

```
Lee docs/HANDOFF-CLAUDE-CODE.md y docs/GDD.md antes de escribir nada.

Es un juego de sigilo 3D en Unity 6 LTS (URP) llamado Grimorio. Estoy en
preproducción: no hay proyecto de Unity ni código todavía.

Reglas de trabajo:
- Un sistema por iteración, nunca varios.
- No avances de hito sin cumplir su criterio de aceptación.
- No edites .meta, .unity, .prefab ni .asset como texto.
- Todos los números de diseño van en ScriptableObjects.
- No puedes abrir Unity: dame los pasos para montar la escena y yo pruebo.

Empecemos por M1 (movimiento, cámara y agacharse). Antes de escribir código,
dime qué necesitas de mí y en qué orden lo vamos a hacer.
```
