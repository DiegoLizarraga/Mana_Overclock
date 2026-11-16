# GRIMORIO — Documento de Diseño (GDD)

**Versión:** 0.3.1 (16/11/2026: añadida 6.6 Movimiento y cámara, decisiones 9–12)
**Fecha:** 31 de octubre de 2026
**Estado:** borrador para validar antes de escribir código
**Motor:** Unity 6 LTS (URP) — 3D, tercera persona
**Sustituye a:** `archive/GDD-brasa-v0.1.md` (combate directo, descartado)

---

## 0. Qué cambió y por qué

La versión 0.1 era un juego de arenas y combate cuerpo a cuerpo. La idea nueva es otra cosa:

- **No** se gana peleando: se gana **entendiendo**.
- El progreso no es experiencia ni niveles: son **hechizos aprendidos**.
- El jugador no es un soldado con poderes, es un aprendiz curioso y frágil.

Eso convierte el proyecto en un **juego de sigilo con magia sistémica**. La consecuencia práctica más importante está en la sección 15 (Riesgos): el trabajo pesado se mueve del combate a la **simulación y a la IA de percepción**. Es más difícil que 0.1, y hay que saberlo antes de empezar.

### Cambio de la versión 0.3: fuera los niveles

La 0.2 proponía niveles con tres rutas y soluciones diseñadas. **Eso queda aplazado.** El juego no es un puzle que alguien resolvió antes que tú: es un **sandbox sistémico** donde las soluciones aparecen porque los sistemas se combinan.

- No hay "la ruta correcta" que yo diseñé.
- No hay puzles con una respuesta esperada.
- Hay reglas, objetos y enemigos que reaccionan entre sí.

La consecuencia es doble: **se elimina todo el coste de diseño de niveles** (que era el mayor del proyecto) y **se concentra el trabajo en que la simulación sea consistente**. Un sandbox con reglas pobres se siente vacío; uno con reglas ricas se siente como un juguete. Ese es el objetivo: que el Recinto sea un juguete.

---

## 1. Ficha

| Campo | Valor |
|---|---|
| Nombre clave | **Grimorio** |
| Género | Sigilo 3D sistémico, sandbox de magia |
| Perspectiva | Tercera persona |
| Cámara | Orbital cercana, con apuntado |
| Modo | Un jugador |
| Plataforma | PC (Windows), teclado + ratón |
| Duración de una sesión | 15–40 min (sin final, el jugador se pone sus metas) |
| Duración del MVP | El Recinto: una zona cerrada y jugable |
| Equipo | 1 persona + asistencia de IA |
| Tono | Misterioso, nocturno, sin gore |

### Referencias (para comunicar la sensación, no para copiar)

| Juego | Qué tomamos |
|---|---|
| **Dishonored** | Poderes que se combinan + sigilo + opción no letal |
| **Thief** | Luz y sombra como recurso, medidor de visibilidad |
| **Hitman** | Rutinas de NPC, el mundo sigue sin ti |
| **Mark of the Ninja** | Legibilidad total de la información |
| **Untitled Goose Game** | Sistemas con personalidad, travesuras emergentes |

---

## 2. Pitch

Eres un aprendiz sin grimorio. En el Sanctum, los magos no enseñan: guardan. Cada hechizo es propiedad de alguien, y nadie te dará ninguno.

Pero un hechizo no se puede esconder mientras se lanza.

Así que haces lo único que puedes hacer: **provocas, te escondes y miras**. Aprendes lo que te lanzan. Cada poder que tengas en tu grimorio te lo habrá dado alguien intentando atraparte.

**Una frase:** *un juego de sigilo donde tu única arma es la curiosidad y tu progreso es lo que logras observar.*

---

## 3. Pilares de diseño

1. **Aprender mirando.** El conocimiento es el botín. Observar es la mecánica central, no un extra.
2. **Un hechizo, muchos usos.** Ningún hechizo sirve para una sola cosa: cada uno interactúa con al menos tres sistemas (luz, ruido, IA, física, estados).
3. **La violencia es la salida cara.** Puedes atacar, y el juego te deja. Pero hace ruido, alerta a todos y te deja sin aprender nada.
4. **Ser visto no es perder.** La detección abre una persecución, y una persecución es una oportunidad de desaparecer.

---

## 4. Bucles de juego

### Micro (5–20 s) — el momento de sigilo
```
Observar rutina → predecir → elegir hechizo → ejecutar → reposicionarse
```

### Bucle de estudio (30–60 s) — el corazón del juego
```
Emitir un ruido en un punto → el enemigo investiga → usa SU hechizo para buscar
→ tú observas desde un escondite → llenas la barra de estudio → hechizo aprendido
```

**Este bucle es el juego.** Todo lo demás lo sostiene. Si este bucle no es divertido en El Recinto, el proyecto no funciona, y hay que saberlo en el hito 3, no en el 7.

### Sesión (15–40 min)
```
Entrar al Recinto → reconocer rutinas → provocar → aprender un hechizo
→ usarlo de una forma que ni yo había previsto
```

### Progresión (el grimorio)
```
El Recinto se abre por capas → nuevos enemigos → nuevos hechizos → nuevas combinaciones
```

---

## 5. Controles

| Acción | Tecla |
|---|---|
| Mover | `WASD` |
| Cámara | Ratón |
| Agacharse (sigilo) | `Ctrl` o `C` (alternar por defecto; ver 6.6) |
| Correr | `Shift` |
| Lanzar hechizo activo | Clic izquierdo |
| Apuntar | Clic derecho (mantener) |
| Cambiar hechizo | Rueda del ratón o `1`–`5` |
| Interactuar / recoger | `E` |
| Silbar (señuelo gratis) | `Q` |
| Pausa / grimorio | `Esc` / `Tab` |

**Nota de diseño:** silbar es gratis y hace ruido. Es el hechizo de distracción del jugador pobre, y enseña el sistema antes de tener hechizos.

---

## 6. Sistemas núcleo

Aquí está el 80% del trabajo técnico. Todo lo demás son datos.

### 6.1 Percepción enemiga

Cada enemigo tiene dos sentidos y un medidor.

**Visión**

| Parámetro | Valor |
|---|---|
| Cono de visión | 110° |
| Alcance con luz | 16 m |
| Alcance en penumbra | 9 m |
| Alcance en oscuridad total | 3 m |
| Requiere línea de vista | Sí (raycast contra geometría) |

**Medidor de detección (0–100)**

| Situación | Velocidad de llenado |
|---|---|
| En el cono, de pie, iluminado, cerca | ~55 /s (detectado en 1.8 s) |
| Agachado en penumbra, lejos | ~12 /s |
| Fuera del cono o sin línea de vista | −25 /s (se enfría) |

| Umbral | Estado |
|---|---|
| 0–34 | **Patrulla** — rutina normal |
| 35–99 | **Sospecha** — se detiene, mira, investiga el último punto conocido |
| 100 | **Alerta** — te persigue y avisa a los cercanos |

**Oído**

| Acción | Radio de ruido |
|---|---|
| Andar | 2 m |
| Correr | 8 m |
| Agachado | 0.5 m |
| Aterrizaje / caída | 10 m |
| Hechizo lanzado | 6 m |
| Puerta | 12 m |
| Objeto tirado | 8 m |
| Silbido | 14 m |

Las paredes reducen el radio un 50% por cada muro entre el origen y el oyente. El ruido no atraviesa el suelo.

**Estados**

`Patrulla → Sospecha → Alerta → Búsqueda → Patrulla`

- **Búsqueda** dura 12 s y luego vuelve a patrulla. Es la ventana para escapar.
- Al volver, la posición de patrulla se reanuda desde el punto más cercano, no desde cero.

### 6.2 Luz y sombra

El jugador tiene un **nivel de visibilidad** (0–100) calculado cada 0.1 s:

```
visibilidad = luz_recibida × factor_postura × factor_movimiento × factor_distancia
```

| Factor | Valor |
|---|---|
| De pie | 1.0 |
| Agachado | 0.45 |
| Quieto | 0.8 |
| Corriendo | 1.4 |

- Velas y lámparas son **apagables** (hechizo, agua, viento, mano).
- **La oscuridad total no es invulnerabilidad**: a 3 m te ven igual. Evita el "modo dios" de apagar todo.
- El HUD muestra un **ojo** que se abre y se cierra según tu visibilidad. Es la información más importante de la pantalla.

### 6.3 Ruido

Sistema de eventos, no de física:

```
NoiseSystem.Emit(posición, radio, intensidad)
```

Cada enemigo escucha, calcula si el radio le alcanza, y si le alcanza pasa a Sospecha y camina al punto. Sin `AudioSource`, sin física: solo un evento. Barato y predecible.

### 6.4 Estados alterados

Los "verbos" del juego. Todo hechizo aplica uno o más.

| Estado | Efecto | Duración | Se rompe con |
|---|---|---|---|
| **Dormido** | No percibe, no actúa | 60 s | Ruido fuerte, daño, despertar manual |
| **Distraído** | Va al punto indicado, ignora lo demás | 8 s | Ver al jugador |
| **Cegado** | Cono de visión a 0 | 5 s | — |
| **Silenciado** | No puede pedir ayuda | 10 s | — |
| **Atado** | No se mueve | 4 s | Daño |
| **Mojado** | Conduce electricidad, apaga velas al pasar | 30 s | — |
| **Ardiendo** | Ruido continuo, ilumina, daño | 6 s | Agua |

**Regla:** un estado debe ser **visible** (postura, icono, sonido). Si el jugador no puede saber que un guardia está dormido, el estado no existe.

### 6.5 Maná

| Parámetro | Valor |
|---|---|
| Máximo | 100 |
| Regeneración | 5 /s |
| Retardo tras lanzar | 2.5 s |
| Regeneración con enemigo en alerta | 2 /s |

El maná no es un problema de recursos: es una **restricción de creatividad**. Te obliga a elegir dos hechizos por situación en vez de usar todos.

### 6.6 Movimiento y cámara

Valores iniciales. Viven en `PlayerConfig` y `CameraConfig` (ScriptableObjects); el usuario los ajusta por sensación.

**Movimiento** (`PlayerConfig`)

| Parámetro | Valor |
|---|---|
| Andar | 3.2 m/s |
| Correr | 6.0 m/s |
| Agachado | 1.6 m/s |
| Gravedad | −20 m/s² |
| Salto | No existe |
| Aceleración (tiempo hasta velocidad objetivo) | 0.1 s |
| Suavizado de giro | 0.1 s |
| Altura de pie | 1.8 m |
| Altura agachado | 1.1 m |
| Transición de altura | 0.15 s |
| Modo de agacharse | Alternar (configurable a mantener) |

**Reglas de postura**

- Agacharse con `Ctrl` o `C`. El modo (alternar/mantener) es un booleano en `PlayerConfig`; por defecto, alternar.
- Pulsar `Shift` agachado te levanta y corres, **si hay sitio**. Con techo encima sigues agachado.
- Nunca te levantas dentro de geometría: antes de crecer, se comprueba el espacio libre sobre la cabeza.

**Cámara** (`CameraConfig`, aplicado a Cinemachine 3)

| Parámetro | Valor |
|---|---|
| Distancia | 4 m |
| Pitch mínimo | −30° |
| Pitch máximo | 70° |
| Pitch inicial | 20° |
| Sensibilidad | 0.1 °/píxel horizontal y vertical, como punto de partida a ajustar por el usuario |
| Invertir eje Y | No |
| Altura del punto de mira | 1.5 m sobre los pies del jugador |
| Colisión | No atraviesa suelo ni geometría (Decollider), radio 0.2 m |

El movimiento es relativo a la cámara: `W` avanza hacia donde mira la cámara. El ratón queda bloqueado y oculto durante el juego; en el editor, `Esc` lo libera.

---

## 7. Hechizos

Seis en la versión 1. Cada uno con al menos tres usos distintos.

| # | Hechizo | Coste | Alcance | Efecto base | Usos creativos |
|---|---|---|---|---|---|
| 1 | **Chispa** | 8 | 15 m | Proyectil débil (2 daño), hace luz y ruido al impactar | Encender velas, quemar cuerdas, distraer, iluminar una esquina para ver si hay alguien, explotar barriles |
| 2 | **Susurro** | 10 | 20 m | Crea un sonido en un punto exacto | Atraer a un guardia, vaciar una sala, hacer que investiguen una puerta, cubrir tus pasos |
| 3 | **Sueño** | 20 | 8 m | Duerme a un humanoide si no te ha visto | Dormir al de la puerta, dormir a dos seguidos, combinar con Atadura |
| 4 | **Tinieblas** | 15 | Área 6 m | Apaga luces y crea sombra densa | Abrir una ruta, apagar la lámpara del guardia, esconderse en el sitio más obvio |
| 5 | **Atadura** | 12 | 6 m | Inmoviliza 4 s, sin ruido | Congelar a un guardia que viene, escapar de una persecución, dejar a alguien mirando la pared |
| 6 | **Eco** | 18 | 10 m | Ilusión que camina 6 s y atrae miradas | Vaciar un pasillo, hacer que se persigan entre ellos, probar si una sala tiene trampas |

**Reservados para la versión 2** (no programar): Levitar, Silencio, Visión lejana, Transmutar, Escudo.

### 7.1 Cómo se aprende un hechizo

**Observación, no botín.** No hay cofres ni pergaminos.

1. El enemigo debe **lanzar el hechizo**, lo que solo hace cuando está en Sospecha o Búsqueda.
2. Tú debes estar **a menos de 12 m**, con el enemigo **en pantalla**, sin estar detectado.
3. Mientras se cumple, se llena una **barra de estudio** (4 s acumulados).
4. Si te detecta, la barra se vacía a la mitad, no a cero.
5. Al llenarse: el hechizo se añade al grimorio y se guarda inmediatamente.

**Consecuencia de diseño:** el jugador *quiere* que lo persigan, pero no que lo atrapen. Ese es el tono de todo el juego.

### 7.2 Combinaciones (versión 1.1, gratis si sobra tiempo)

| Combinación | Resultado |
|---|---|
| Mojado + Chispa | Electrocutado, aturde |
| Susurro + Sueño | Duerme a quien vaya a investigar |
| Tinieblas + Eco | Ilusión en la oscuridad: nadie distingue cuál eres |
| Atadura + Chispa | Guardia atado y ardiendo (letal, ruidoso) |

No se implementa hasta que los seis hechizos base funcionen.

---

## 8. Enemigos

Cada arquetipo existe para **enseñar un hechizo** y para **amenazar de una forma distinta**.

| Enemigo | Vida | Visión | Oído | Hechizo que lanza | Lo lanza cuando | Aprendes |
|---|---|---|---|---|---|---|
| **Vigía** | 30 | Normal | Normal | **Chispa** (ilumina un punto) | Está en Búsqueda | Chispa |
| **Celador** | 45 | Aguda (+25% alcance) | Sordo (−50% radio) | **Susurro** (crea ruido para sacarte) | Está en Sospecha | Susurro |
| **Sacerdote** | 25 | Mala (−30%) | Normal | **Sueño** (intenta dormirte) | Te ha visto a medias | Sueño |
| **Custodio** | 80 | Normal | Normal | **Atadura** (te inmoviliza) | Te persigue | Atadura |
| **Maestro** | 150 | Excelente | Excelente | Todos | Según fase | — (jefe) |

**Regla de oro de la IA:** el enemigo siempre **telegrafía** lo que va a hacer (0.6–0.9 s de animación y sonido). El jugador debe poder reaccionar. Si muere por algo que no vio, es un bug de diseño.

**Rutinas:** cada enemigo tiene una ruta de 3–6 puntos con pausas de 2–5 s. Las rutinas son públicas: el jugador puede aprenderlas observando. La segunda vez que juegas, eres más rápido porque *tú* sabes más.

---

## 9. Progresión

### Lo que progresa

| Elemento | Cómo |
|---|---|
| **Hechizos** | Observando a quien los usa (6 en total) |
| **Espacios de hechizo** | 2 rápidos al inicio, 4 al final |
| **Conocimiento del espacio** | Del jugador, no del personaje |
| **Objetos** | Pociones de maná, llaves, velas |

### Lo que **no** progresa

Sin niveles, sin experiencia, sin puntos de habilidad, sin árbol, sin equipo, sin mejoras numéricas. **El personaje no se vuelve más fuerte: se vuelve más capaz.** Esa es la diferencia con 0.1 y hay que respetarla.

### Guardado

- Autoguardado al aprender un hechizo y al alcanzar un objetivo.
- `PlayerPrefs` en el MVP; JSON en `Application.persistentDataPath` en la versión 1.

---

## 10. El Recinto (sandbox)

**Decisión v0.3:** no hay niveles diseñados ni puzles con soluciones orquestadas. Hay **un espacio sistémico** donde las soluciones aparecen solas porque los sistemas se combinan.

### Por qué

Si las soluciones las escribe el diseñador, el jugador las descubre una vez y el juego se acaba. Si las produce la simulación, cada partida es distinta y el jugador siente que fue su idea. Eso es lo que buscas: **jugar con la magia, no resolver el nivel del diseñador.**

### Qué es El Recinto

Una sola zona cerrada, de unos 40 × 40 m, con:

- **Un patio central** con pilares, escaleras y una fuente (referencia espacial).
- **Cuatro estancias** conectadas: dormitorio, biblioteca, capilla y almacén.
- **Objetos con reacciones**: velas, barriles, cuerdas, puertas, campanas, agua.
- **3–6 enemigos** con rutinas propias que siguen sin ti.
- **Un objetivo simple y sistémico**: robar un objeto, apagar una llama, llegar a una torre.

No hay guion ni puzles. Hay reglas.

### Las reglas de la simulación (esto sustituye al diseño de niveles)

1. **Todo objeto reacciona de forma predecible a un hechizo.** Si el jugador puede imaginar que funciona, funciona.
2. **Los enemigos reaccionan a lo que pasa, no a lo que yo preví.** Si un barril explota, van a mirar.
3. **Ninguna solución es la única.** Si una acción resuelve el problema demasiado bien, el sistema le pone un coste (ruido, maná, tiempo).
4. **La información es consistente.** Lo que ves es lo que hay. Sin trampas invisibles.
5. **El espacio se lee sin minimapa.** Se ve casi entero desde el centro.

### Progresión dentro del Recinto

Como no hay niveles que desbloqueen hechizos, **el Recinto se abre por capas**:

| Etapa | Enemigos presentes | Hechizo que puedes aprender |
|---|---|---|
| 1 | 2 Vigías | Chispa |
| 2 | + Celador | Susurro |
| 3 | + Sacerdote | Sueño |
| 4 | + Custodio | Atadura y Tinieblas |
| 5 | + Maestro | — (prueba final) |

Cada capa se activa al aprender el hechizo de la anterior. Es progresión por conocimiento, no por niveles.

### Lo que queda aplazado, no descartado

Los niveles diseñados, las tres rutas, los secretos y la narrativa **no se tiran: se aplazan**. Si algún día el sandbox funciona, se puede vestir con seis espacios con objetivos. Pero eso es contenido, no mecánica, y llega después de que el sistema se sienta bien.

**MVP (hito 6): El Recinto completo y pulido.** Un sandbox pequeño que engancha vale más que seis niveles regulares.

---

## 11. Fracaso, tensión y recompensa

| Situación | Consecuencia |
|---|---|
| Te detectan | Persecución. No es derrota. |
| Te alcanzan | **Capturado**: reinicio en el último checkpoint, sin perder hechizos |
| Mueres | Reinicio en checkpoint. Vida 60, tres impactos de Vigía. |
| Matas a alguien | +ruido, +alerta global, y ese enemigo ya no puede enseñarte nada |
| Terminas sin ser visto | Distintivo "Sombra" |
| Terminas aprendiendo el hechizo | Distintivo "Estudioso" |
| Terminas sin matar | Distintivo "Manos limpias" |

Los distintivos no dan poder. Dan **una razón para repetir la partida**, que es contenido gratis.

---

## 12. Interfaz

### HUD mínimo

| Elemento | Dónde | Por qué |
|---|---|---|
| **Ojo de visibilidad** | Centro-abajo | La información más importante del juego |
| Maná | Abajo izquierda | |
| Hechizo activo + rueda | Abajo derecha | |
| Arco de detección sobre enemigos | Sobre la cabeza | Solo cuando >0 |
| Barra de estudio | Sobre el enemigo observado | Solo durante la observación |
| Objetivo actual | Arriba izquierda, una línea | Sin minimapa |

### Lo que no hay

Minimapa, brújula, marcadores permanentes, enemigos resaltados a través de paredes (salvo con un hechizo futuro), daño flotante, barras de vida enemigas.

---

## 13. Arte y audio

### Estética

Academia nocturna. Piedra fría, azul profundo, y **una sola fuente de color cálido: las velas**. Todo lo iluminado es visible, todo lo oscuro es seguro. La estética *es* la mecánica.

| Fase | Personaje | Enemigos | Escenario |
|---|---|---|---|
| MVP | Cápsula con capa | Cápsulas | Cubos y plano |
| Versión 1 | Mixamo (humanoide con túnica) | Mixamo o packs | Kit modular gótico gratuito |

**Clips mínimos del jugador:** idle, agachado-idle, andar, agachado-andar, correr, lanzar, apuntar, recibir daño, capturado. (9)
**Clips mínimos del enemigo:** idle, andar, mirar, lanzar, dormido, atado, alerta. (7)

### Audio (crítico, no decorativo)

En un juego de sigilo, el sonido **es** información:

- Pasos propios: te dicen cuánto ruido haces.
- Pasos enemigos: te dicen dónde están sin verlos.
- "¿Hmm?" de sospecha: el aviso más importante del juego.
- Campanas de alerta: fallo grave.
- Silencio: cuando no hay nada, el jugador se relaja. Y ahí es donde lo pillan.

---

## 14. Fuera de alcance para la versión 1

- Combate cuerpo a cuerpo, armas, parry.
- Árbol de habilidades, niveles, XP, mejoras numéricas.
- Inventario complejo o crafting.
- Mundo abierto, niveles conectados.
- Diálogos ramificados o NPCs con conversación.
- Multijugador.
- Ciclo día/noche dinámico.
- Física de telas, agua, destrucción.
- Gamepad, móvil, consolas.
- Voces; textos en español en un solo archivo.

---

## 15. Riesgos

| Riesgo | Impacto | Mitigación |
|---|---|---|
| **La IA de percepción es el corazón y lo más difícil** | Crítico | Se prototipa en el hito 2, antes de cualquier hechizo o arte |
| **Un sandbox con reglas pobres se siente vacío** | Crítico | Pocas reglas, pero muy consistentes. El Recinto se prueba en el hito 6 y se ajusta antes de añadir nada |
| **La creatividad emergente es difícil de depurar** | Alto | `DebugOverlay` obligatorio, gizmos de visión, ruido y estados desde el hito 2 |
| **El jugador no encuentra nada que hacer** | Alto | Un objetivo siempre visible y 3–6 enemigos con rutinas legibles |
| El bucle de estudio resulta tedioso | Alto | Barra de 4 s, feedback constante, y probarlo en el hito 3 |
| Los sistemas emergentes generan bugs raros | Alto | Límites claros: 6 hechizos, 7 estados, 1 tipo de ruido |
| El jugador no entiende por qué lo vieron | Alto | Ojo de visibilidad + arco de detección + audio de sospecha |
| Se añade contenido antes de pulir | Alto | Regla: no se abre un hito sin cerrar el anterior |
| El proyecto se hace gigante | Alto | MVP: El Recinto. Cualquier nivel sería un hito posterior, no el 2 |

---

## 16. Hitos

| # | Hito | Criterio de aceptación |
|---|---|---|
| M0 | Documento y repo | GDD aprobado, Git inicializado |
| M1 | Movimiento y cámara | Cápsula que anda, corre, se agacha y se mueve con cámara orbital. Sin enemigos. Se siente bien. |
| M2 | **Percepción** | Un guardia patrulla, te ve, sospecha, te persigue y te pierde. Sin hechizos. *Este es el hito que decide el proyecto.* |
| M3 | Hechizos base | Chispa y Susurro funcionan: ruido, luz, distracción, maná |
| M4 | Aprender observando | Barra de estudio, UI, guardado del hechizo |
| M5 | Recinto jugable | Objetivo, checkpoint, detección, captura y reinicio |
| M6 | **Sandbox integrado** | El Recinto completo: 4 estancias, objetos reactivos, 3–6 enemigos, capas de progresión |
| M7 | Contenido de sistemas | 6 hechizos, 5 enemigos, combinaciones, Maestro |
| M8 | Pulido | Menús, audio, equilibrio, build final |

**Estimación honesta:** M2 y M6 son los dos momentos donde el proyecto se puede caer. Todo lo demás es trabajo constante.

---

## 17. Decisiones abiertas

| # | Decisión | Valor por defecto |
|---|---|---|
| 1 | ¿Tercera o primera persona? | **Tercera**, para ver al mago y su capa |
| 2 | ¿Se puede matar? | Sí, pero hace ruido y alerta. El juego no lo impide |
| 3 | ¿Aprender observando o al derrotar? | **Observando**. Derrotar a alguien no enseña nada |
| 4 | ¿Maná o enfriamientos? | Maná |
| 5 | ¿Niveles o sandbox? | **Sandbox sistémico**. Los niveles quedan aplazados |
| 6 | ¿Tono? | Misterioso, sin gore, casi infantil en lo visual |
| 7 | ¿Saltar? | **No**. Escaleras y rampas, no plataformas |
| 8 | ¿Idioma del código? | Identificadores en inglés, comentarios en español |
| 9 | ¿Cámara propia o Cinemachine? | **Cinemachine 3** (OrbitalFollow + Decollider). `ThirdPersonCamera` solo aplica `CameraConfig` *(decidido 16/11/2026)* |
| 10 | ¿Agacharse mantener o alternar? | **Alternar** por defecto, booleano en `PlayerConfig` *(decidido 16/11/2026)* |
| 11 | ¿Correr agachado? | `Shift` te levanta si hay sitio *(decidido 16/11/2026)* |
| 12 | ¿Acciones de input? | Definidas en código dentro de `InputReader`, sin asset `.inputactions` *(decidido 16/11/2026)* |

---

## 18. Glosario

| Término | Significado |
|---|---|
| **Grimorio** | El conjunto de hechizos aprendidos |
| **Bucle de estudio** | Provocar → esconderse → observar → aprender |
| **Visibilidad** | Cuánto te ve el mundo ahora mismo (0–100) |
| **Detección** | Cuánto te ha visto *un* enemigo (0–100) |
| **Sospecha / Alerta / Búsqueda** | Estados de la IA |
| **Telegrafía** | Anticipación visible antes de una acción enemiga |
| **El Recinto** | Zona cerrada y sistémica donde ocurre toda la acción |
| **Sandbox** | Espacio con reglas, no con puzles: las soluciones las produce la simulación |
| **Vertical slice** | El Recinto terminado y pulido que demuestra el juego completo |
