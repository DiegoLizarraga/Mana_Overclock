# Handoff — Grimorio para Claude Code

Documento autocontenido para que otra herramienta (Claude Code, un modelo nuevo, o yo en otra sesión) entienda el proyecto **sin leer toda la conversación previa**.

**Fecha:** 25 de noviembre de 2026
**Estado del proyecto:** M0 a M4 cerrados (M2 el 27/11/2026: la percepción "se siente justa"; M3 y M4 el 30/11/2026: los hechizos y el bucle de estudio "se sienten bien"). Siguiente hito: M5 (Recinto jugable). Estado detallado en `docs/AGENT-BRIEF.md` §2.
**Documentos fuente:** `docs/GDD.md` (diseño completo, **v0.4 aprobada**) y `docs/AGENT-BRIEF.md` (implementación). **Los números de diseño están en el GDD**; este documento no los repite para que no se desincronicen.

---

## 1. Resumen en una frase

Juego de **sigilo 3D en tercera persona** en una ciudad de neón donde un aprendiz de arcanista aprende hechizos **observando** cómo los usan contra él los autómatas de una megacorporación, en un **sandbox sistémico** (no hay niveles diseñados).

---

## 2. Historia de la idea (importante para no confundirse)

La conversación pasó por cuatro etapas. **Solo la cuarta está vigente.**

| Etapa | Idea | Estado |
|---|---|---|
| 1 | Ayuda general: "¿qué tan difícil es hacer un juego?" | Conversación |
| 2 | **Brasa**: acción 3D, arenas, combate cuerpo a cuerpo | **Descartado.** `docs/archive/GDD-brasa-v0.1.md` |
| 3 | **Grimorio v0.3**: sigilo, magia, aprender observando, academia de magos | Sustituido por la v0.4 (en el historial de Git) |
| 4 | **Grimorio v0.4**: fusión de la v0.3 con el plan "Arcanista urbano" | **Vigente** (aprobado 25/11/2026) |

- Si encuentras "Brasa", "poise", "parry", "oleadas" o "stamina de combate": etapa descartada. **No los uses como base.**
- Si encuentras "Vigía", "Celador", "Sacerdote", "Custodio", "Maestro", "Sanctum", "velas" o los hechizos "Sueño" y "Atadura" como v1: son de la v0.3. Ahora son autómatas de Vértice, y Sueño y Atadura pasaron a la versión 2.
- `docs/archive/PLAN-arcanista-urbano.md` es la fuente de la fusión, **no el diseño vigente**. De ese plan **no** se tomaron la primera persona, el combate en arenas, el árbol de habilidades, los niveles diseñados ni el calendario por semanas.

### Decisiones del usuario que definieron el proyecto

- **No** quiere un juego típico de atacar: quiere **sigilo, ataques a distancia y esconderse**.
- Quiere **soluciones creativas**: distraer, sabotear, actuar mientras el enemigo está ocupado.
- **No** quiere niveles con soluciones diseñadas. Quiere un **sandbox**.
- Pidió fusionar Grimorio con el plan "Arcanista urbano" quedándose con **lo mejor de cada uno** (25/11/2026).
- **No** quiere a Claude como coautor en los commits.

---

## 3. El juego

### Pitch

> La ciudad pertenece a **Vértice**. Sus autómatas funcionan con magia robada a los arcanistas. Eres un aprendiz sin grimorio, pero un hechizo no se puede esconder mientras se ejecuta, ni siquiera dentro de una máquina. Así que **provocas, te escondes y miras**. Y tu magia, analógica y caótica, rompe sus circuitos.

### Pilares

1. **Aprender mirando.** El conocimiento es el botín.
2. **Un hechizo, muchos usos.** Cada hechizo interactúa con al menos tres sistemas.
3. **La violencia es la salida cara.** Destruir un autómata hace ruido, alerta a todos y ya no te enseña nada.
4. **Ser visto no es perder.** Una persecución es una oportunidad de desaparecer.
5. **Magia contra máquina.** Toda tecnología reacciona a la magia de forma predecible. Sabotear es mejor que destruir.

### Contenido de la versión 1 (detalle y números en el GDD)

| Qué | Resumen | GDD |
|---|---|---|
| Hechizos | Chispa (fuego), Susurro, **Arco** (rayo), Tinieblas, **Salto** (teletransporte 8 m), Eco | §7 |
| Autómatas | Dron, Androide de servicio, Androide de seguridad, Unidad de contención (blindada por delante), Cazador, Director (jefe) | §8 |
| Sensores fijos | Cámaras de seguridad: cono y medidor, sin oído, no persiguen | §6.1 |
| Estados | Reiniciando, Distraído, Cegado, Silenciado, Aturdido, Mojado, Sobrecalentado | §6.4 |
| Interferencia | Tu magia provoca *glitch* en pantallas a 4 m y pone cámaras en Sospecha | §6.7 |
| El Recinto | Distrito de 4 × 4 manzanas (~170 × 170 m) con la torre de Vértice en el centro; escena `Ciudad`, generada por `CitySceneBuilder` (menú Grimorio → Montar escena Ciudad) | §10 |
| Movimiento | Sin salto. La verticalidad la da el hechizo Salto | §6.6 |
| Protagonista y estilo | Adolescente con sudadera de capucha gris; low-poly de colores planos | §13 |

---

## 4. El bucle central (lo más importante del diseño)

```
haces ruido a propósito
  → el autómata investiga
    → ejecuta SU hechizo para buscarte
      → tú lo observas desde un escondite
        → llenas la barra de estudio (4 s)
          → aprendes el hechizo
```

**Por qué funciona:** aprender exige que el enemigo *actúe*, y el enemigo solo actúa si lo provocas. Quieres que te persigan, pero no que te atrapen.

**Si este bucle no es divertido, el proyecto no tiene sentido.** Se prueba en M4, no al final.

---

## 5. Hitos y criterios de aceptación

| # | Hito | Criterio | Estado |
|---|---|---|---|
| M0 | Documento y repo | GDD aprobado, Git inicializado | ✅ |
| M1 | Movimiento y cámara | Cápsula que anda, corre, se agacha, con cámara orbital. Sin enemigos. Se siente bien | ✅ (25/11/2026) |
| M2 | **Percepción** | Un autómata patrulla, te ve, sospecha, te persigue y te pierde. Sin hechizos. *Decide el proyecto* | ✅ (27/11/2026) |
| M3 | Hechizos base | Chispa y Susurro: ruido, luz, distracción, maná | ✅ (30/11/2026) |
| M4 | Aprender observando | Barra de estudio, UI, guardado del hechizo | ✅ (30/11/2026) |
| M5 | Recinto jugable | Objetivo, checkpoint, detección, captura y reinicio | |
| M6 | **Sandbox integrado** | El Recinto completo: estancias, objetos reactivos tecnológicos, 3–6 autómatas, capas | |
| M7 | Contenido de sistemas | 6 hechizos, 5 autómatas, cámaras, combinaciones, Director | |
| M8 | Pulido | VFX, menús, audio, equilibrio, build final | |

**M2 y M6 son los dos puntos donde el proyecto se puede caer.**

---

## 6. Stack y arquitectura

| Elemento | Decisión |
|---|---|
| Editor | **Unity 6000.6.8f1** (Unity 6.6) |
| Plantilla | Universal 3D (URP 17.6.0) |
| Jugador | `CharacterController` |
| IA | `NavMeshAgent` |
| Cámara | Cinemachine 6.6.0 (API de Cinemachine 3, namespace `Unity.Cinemachine`) |
| Input | Input System 1.20.1, acciones definidas en código dentro de `InputReader` |
| Datos | ScriptableObjects |
| UI | uGUI + TextMeshPro |
| Versiones | Git, rama `main`, remoto `origin` = https://github.com/DiegoLizarraga/Mana_Overclock (push solo cuando el usuario lo pida) |
| Automatización | Unity CLI 1.0.1 + paquete `com.unity.pipeline` 1.0.1 (ver §7) |

**Prohibido:** assets de pago y paquetes sin justificar.

La estructura de carpetas, las clases y sus responsabilidades están en `docs/AGENT-BRIEF.md` §4 y §5.

### Decisiones técnicas clave

- `NoiseSystem.Emit(pos, radius, intensity)` es el **único** canal de ruido. Nada de física ni `AudioSource` para propagar sonido.
- `PerceptionManager` hace tick a todos los sensores a **10 Hz**. Nunca un `Update()` por enemigo.
- Los números de diseño viven en ScriptableObjects.
- `DebugOverlay` (tecla F1) + gizmos de visión desde el hito 2.
- La escena de pruebas `Bootstrap` la monta el menú **Grimorio → Montar escena Bootstrap** (`BootstrapSceneBuilder`), que se amplía en cada iteración.

### Convenciones

Clases y métodos en `PascalCase` · campos privados `_camelCase` · constantes `UPPER_SNAKE` · eventos con prefijo `On` · **identificadores en inglés, comentarios en español** · un archivo por clase · `[SerializeField] private` en vez de `public` · todo dentro del namespace `Grimorio` (editor: `Grimorio.EditorTools`).

---

## 7. Reglas duras de trabajo

1. **Nunca editar `.meta` a mano.**
2. **Nunca editar `.unity`, `.prefab` o `.asset` como YAML.** Se crean desde el editor, preferentemente con un script de editor.
3. Nada de assets de pago.
4. **Un sistema por iteración.**
5. **No se avanza de hito sin criterio de aceptación cumplido.**
6. **No se añade contenido** antes de pulir el sistema actual.
7. Si algo no está en el GDD, se pregunta o se documenta antes de programarlo.
8. Los números se cambian en ScriptableObjects, no en scripts.
9. El usuario tiene la última palabra sobre las sensaciones; las tablas son punto de partida.
10. **Prioridad absoluta: M2 (percepción).**
11. **Commits sin coautor de Claude.** No se hace `push` sin que el usuario lo pida.

### Control del editor con el Unity CLI (desde el 25/11/2026)

El proyecto tiene el paquete `com.unity.pipeline` 1.0.1 y el equipo tiene el **Unity CLI** (`unity`, 1.0.1). Con el editor abierto, Claude Code lo controla directamente:

- `unity status --project-path <proyecto>`: ver si el editor está conectado (`ready`).
- `unity command script recompile` + `script recompile_status`: compilar y ver errores.
- `unity command script eval --file <archivo.cs>`: ejecutar C# en el editor. Por ejemplo, `Grimorio.EditorTools.BootstrapSceneBuilder.BuildWithoutPrompts();` regenera la escena sin diálogos.
- `unity command editor.playmode start` / `stop`, `console get`, `capture game_view`.

Trampas conocidas:

- **PowerShell 5.1 elimina las comillas dobles** de los argumentos que pasa a programas externos: el C# con comillas va siempre en un archivo `--file`, nunca en línea.
- **El teclado simulado solo llega a las acciones si la ventana Game tiene el foco** (`editorInputBehaviorInPlayMode = PointersAndKeyboardsRespectGameViewFocus`). Antes de simular teclas: `editor focus` y enfocar la GameView con `EditorWindow.GetWindow(GameView).Focus()`.
- La consola suele llevar errores "Layout update failed to stabilize" del propio editor. No son del juego.

**Lo que sigue siendo del usuario:** las **sensaciones** (si se siente bien, si la cámara marea, si el ritmo es bueno) y la aprobación de cada hito. Claude verifica lo comprobable (números, estados, errores) y el usuario juzga lo que se siente.

Si el editor no está abierto o el CLI falla, se vuelve al método manual: el usuario pulsa el menú, luego Play, y reporta el error literal o la sensación. Se corrige **un solo problema** por vuelta, y nunca se pide "prueba a ver si funciona" sin decir qué mirar.

---

## 8. Siguiente paso concreto

1. **M2 cerrado** (27/11/2026). Hay un Androide de seguridad en la escena Ciudad con patrulla, visión (cono, luz, línea de vista), medidor de detección, estados Patrulla/Sospecha/Alerta/Búsqueda y oído por `NoiseSystem`. Todo se puede depurar con F1.
2. **M3 cerrado** (30/11/2026). Maná con regeneración, lanzamiento con mira (clic izquierdo, ranuras 1–5), Susurro (ruido a distancia que atrae al autómata) y Chispa (proyectil con luz al volar y al impactar). Opciones provisionales F2 calidad y F3 día/noche.
3. **M4 cerrado** (30/11/2026). El Androide de seguridad ejecuta Arco en Alerta; escondido y sin que te vean, una barra de estudio de 4 s te lo enseña; Arco va a la tecla 3, se guarda en `PlayerPrefs` y aturde 4 s. Al empezar sale una pantalla de controles (H para verla otra vez).
4. **Arrancar M5 (Recinto jugable):** objetivo, checkpoint, detección, captura y reinicio. Antes de programar, acordar con el usuario el orden de iteraciones.

---

## 9. Prompt sugerido para retomar en una sesión nueva

```
Lee docs/HANDOFF-CLAUDE-CODE.md, docs/AGENT-BRIEF.md y docs/GDD.md antes
de escribir nada. El proyecto está en C:\Users\DiegoB)\Documents\Grimorio.

Reglas de trabajo:
- Un sistema por iteración, nunca varios.
- No avances de hito sin cumplir su criterio de aceptación.
- No edites .meta, .unity, .prefab ni .asset como texto.
- Todos los números de diseño van en ScriptableObjects.
- No puedes abrir Unity: amplía BootstrapSceneBuilder y dime qué probar.
- Commits sin coautor de Claude.

Sigamos donde lo dejamos (sección 8 del HANDOFF).
```
