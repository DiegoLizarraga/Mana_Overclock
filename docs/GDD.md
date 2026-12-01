# GRIMORIO — Documento de Diseño (GDD)

**Versión:** 0.4 (25/11/2026: fusión con el plan "Arcanista urbano"; ver sección 0)
**Fecha:** 31 de octubre de 2026 · revisado 25 de noviembre de 2026
**Estado:** **aprobado** por el usuario el 25/11/2026. Es el diseño vigente.
**Motor:** Unity 6.6 (URP) — 3D, tercera persona
**Sustituye a:** v0.3.1 (en el historial de Git) · `archive/GDD-brasa-v0.1.md` (descartado) · fuente de la fusión: `archive/PLAN-arcanista-urbano.md`

---

## 0. Qué cambió y por qué

La versión 0.1 era un juego de arenas y combate cuerpo a cuerpo. La idea nueva es otra cosa:

- **No** se gana peleando: se gana **entendiendo**.
- El progreso no es experiencia ni niveles: son **hechizos aprendidos**.
- El jugador no es un soldado con poderes, es un aprendiz curioso y frágil.

Eso convierte el proyecto en un **juego de sigilo con magia sistémica**. El trabajo pesado está en la **simulación y la IA de percepción** (sección 15).

### Cambio de la versión 0.3: fuera los niveles

El juego no es un puzle que alguien resolvió antes que tú: es un **sandbox sistémico** donde las soluciones aparecen porque los sistemas se combinan. Se elimina el coste de diseño de niveles y se concentra el trabajo en que la simulación sea consistente. El objetivo: que el Recinto sea un juguete.

### Cambio de la versión 0.4: fusión con "Arcanista urbano"

Se combinaron Grimorio v0.3.1 y el plan "Arcanista urbano" quedándose con lo mejor de cada uno.

**Se queda de Grimorio**

| Qué | Por qué |
|---|---|
| Aprender hechizos **observando** | Es lo que hace único al juego. Ningún referente lo tiene |
| Sigilo como núcleo; la violencia es la salida cara | Encaja con el equipo (1 persona): la IA de percepción escala mejor que un sistema de combate pulido |
| **Tercera persona** | La cámara ya está hecha (M1). En sigilo necesitas ver tu silueta contra la luz. Evita modelar y animar manos en primera persona |
| Sandbox sistémico (El Recinto), sin árbol de habilidades ni XP | El personaje se vuelve más capaz, no más fuerte |
| Hitos con criterio de aceptación | Más fiables que semanas de calendario para una persona |

**Se toma de "Arcanista urbano"**

| Qué | Cómo entra |
|---|---|
| Ambientación: metrópoli lluviosa de neón y una megacorporación | Sustituye a la academia. El Sanctum pasa a ser **Vértice**, la corporación |
| **Magia contra máquina**: la magia analógica interfiere con los circuitos | Nuevo pilar 5. Los objetos reactivos pasan a ser tecnología |
| Enemigos robot: drones, androides y unidades pesadas | Sustituyen a Vigía, Celador, Sacerdote y Custodio con el mismo papel |
| **Rayo** (electromancia) | Nuevo hechizo **Arco**. Absorbe a Sueño y Atadura |
| **Teletransporte** (Blink) | Nuevo hechizo **Salto**. Da verticalidad sin añadir salto al movimiento |
| Sabotaje elemental y efecto *glitch* | Sinergias del pilar 2 y pista visual de la magia cerca de pantallas |
| Contraste visual frío/cálido y audio sintético contra orgánico | Sección 13 |
| La importancia de los VFX | Entran en M8 (pulido), no antes |

**No se toma**

- Primera persona y manos (ver arriba).
- Combate frenético y arenas de combate: contradicen el pilar 3.
- Árbol de habilidades y mejoras de hechizos: contradicen la sección 9.
- Niveles diseñados: siguen aplazados.
- Equipo de cuatro frentes y calendario por semanas: el equipo es una persona.
- Unreal Engine: el proyecto ya está en Unity.

---

## 1. Ficha

| Campo | Valor |
|---|---|
| Nombre clave | **Grimorio** |
| Género | Sigilo 3D sistémico, magia contra máquina |
| Perspectiva | Tercera persona |
| Cámara | Orbital cercana, con apuntado |
| Modo | Un jugador |
| Plataforma | PC (Windows), teclado + ratón |
| Duración de una sesión | 15–40 min (sin final, el jugador se pone sus metas) |
| Duración del MVP | El Recinto: una zona cerrada y jugable |
| Equipo | 1 persona + asistencia de IA |
| Tono | Misterioso, nocturno, lluvia y neón, sin gore |

### Referencias (para comunicar la sensación, no para copiar)

| Juego / obra | Qué tomamos |
|---|---|
| **Dishonored** | Poderes que se combinan + sigilo + opción no letal + teletransporte corto |
| **Thief** | Luz y sombra como recurso, medidor de visibilidad |
| **Hitman** | Rutinas de NPC, el mundo sigue sin ti |
| **Mark of the Ninja** | Legibilidad total de la información |
| **Untitled Goose Game** | Sistemas con personalidad, travesuras emergentes |
| **Ghostwire: Tokyo** | Magia en una ciudad moderna, gestos en vez de varitas |
| **Ironheart** | Lo arcano contra la ingeniería de vanguardia |

---

## 2. Pitch

La ciudad pertenece a **Vértice**. Sus autómatas abren las puertas, vigilan las calles y sirven el café. Lo que nadie sabe es que funcionan con magia: Vértice capturó los hechizos de los últimos arcanistas y los ejecuta como firmware patentado.

Eres un adolescente con una sudadera gris y la capucha puesta, un aprendiz de arcanista sin grimorio. Nadie te va a enseñar nada.

Pero un hechizo no se puede esconder mientras se ejecuta. Ni siquiera dentro de una máquina.

Así que haces lo único que puedes hacer: **provocas, te escondes y miras**. Aprendes lo que los autómatas usan para cazarte. Y tu magia, que es analógica y caótica, hace algo que la de Vértice no puede: **romper sus circuitos**.

**Una frase:** *un juego de sigilo donde robas la magia a las máquinas mirando cómo la usan contra ti.*

---

## 3. Pilares de diseño

1. **Aprender mirando.** El conocimiento es el botín. Observar es la mecánica central, no un extra.
2. **Un hechizo, muchos usos.** Ningún hechizo sirve para una sola cosa: cada uno interactúa con al menos tres sistemas (luz, ruido, IA, tecnología, estados).
3. **La violencia es la salida cara.** Puedes destruir un autómata, y el juego te deja. Pero hace ruido, alerta a todos y ese autómata ya no puede enseñarte nada.
4. **Ser visto no es perder.** La detección abre una persecución, y una persecución es una oportunidad de desaparecer.
5. **Magia contra máquina.** Toda tecnología reacciona a la magia de forma predecible: el fuego sobrecalienta, el rayo cortocircuita y el teletransporte burla los sensores. Sabotear es mejor que destruir.

---

## 4. Bucles de juego

### Micro (5–20 s) — el momento de sigilo
```
Observar rutina → predecir → elegir hechizo → sabotear o esquivar → reposicionarse
```

### Bucle de estudio (30–60 s) — el corazón del juego
```
Emitir un ruido en un punto → el autómata investiga → ejecuta SU hechizo para buscarte
→ tú observas desde un escondite → llenas la barra de estudio → hechizo aprendido
```

**Este bucle es el juego.** Todo lo demás lo sostiene. Si este bucle no es divertido en El Recinto, el proyecto no funciona, y hay que saberlo en el hito 4, no en el 7.

### Sesión (15–40 min)
```
Entrar al Recinto → reconocer rutinas → provocar → aprender un hechizo
→ usarlo contra la tecnología de una forma que ni yo había previsto
```

### Progresión (el grimorio)
```
El Recinto se abre por capas → nuevos autómatas → nuevos hechizos → nuevas combinaciones
```

---

## 5. Controles

| Acción | Tecla |
|---|---|
| Avanzar / retroceder | `W` / `S` |
| Girar | `A` / `D` |
| Cámara | Automática, siempre a la espalda. El ratón solo sube o baja la vista |
| Agacharse (sigilo) | `Ctrl` o `C` (alternar por defecto; ver 6.6) |
| Correr | `Shift` |
| Lanzar hechizo activo | Clic izquierdo |
| Apuntar | Clic derecho (mantener) |
| Cambiar hechizo | Rueda del ratón o `1`–`6` |
| Interactuar / recoger | `E` |
| Silbar (señuelo gratis) | `Q` |
| Pausa / grimorio | `Esc` / `Tab` |

**Nota de diseño:** silbar es gratis y hace ruido. Es el hechizo de distracción del jugador pobre, y enseña el sistema antes de tener hechizos.

---

## 6. Sistemas núcleo

Aquí está el 80% del trabajo técnico. Todo lo demás son datos.

### 6.1 Percepción enemiga

Cada autómata tiene dos sensores y un medidor. Que sean máquinas no cambia las reglas: ven con un cono y oyen con un radio, igual que lo haría un guardia.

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

**Fórmula** (añadida el 26/11/2026 para M2, calibrada con la tabla anterior; valores en `EnemyStats`):

```
mientras te ve:  llenado/s = 60 × (0.25 + 0.75 × visibilidad/100) × factor_distancia
factor_distancia = 1.0 pegado a él → 0.5 en el límite de su alcance (lineal)
si no te ve:     −25 /s
```

Comprobación con la tabla: de pie, iluminado y andando cerca (visibilidad 90–100) da 55–60 /s, detectado en ~1.8 s. Agachado en penumbra lejos (visibilidad ~14, factor 0.6) da ~12 /s. El 0.25 de base hace que **que te vean siempre cuente algo**: estar agachado frena la detección, pero no la anula.

| Umbral | Estado |
|---|---|
| 0–34 | **Patrulla** — rutina normal |
| 35–99 | **Sospecha** — se detiene, escanea, investiga el último punto conocido |
| 100 | **Alerta** — te persigue y avisa a los cercanos |

**Oído**

| Acción | Radio de ruido |
|---|---|
| Andar | 2 m |
| Correr | 8 m |
| Agachado | 0.5 m |
| Aterrizaje / caída | 10 m |
| Hechizo lanzado | 6 m |
| Llegada de Salto | 3 m |
| Cortocircuito o explosión de un aparato | 12 m |
| Puerta | 12 m |
| Objeto tirado | 8 m |
| Silbido | 14 m |

Las paredes reducen el radio un 50% por cada muro entre el origen y el oyente. El ruido no atraviesa el suelo.

**Cómo se aplica** (añadido el 26/11/2026 para M2, iteración 5):

- **Pasos:** cada 0.8 m recorridos el jugador emite un ruido con el radio de su forma de moverse (andar, correr o agachado). Correr da más pasos por segundo y cada uno llega 4 veces más lejos. Valores en `PlayerConfig`.
- **Oído del autómata:** radio efectivo = radio del ruido × su oído (normal 1, sordo 0.5, bueno 1.25) × 0.5 por cada muro entre los dos. Lo oye si está dentro de ese radio. Valores en `EnemyStats`.
- **"No atraviesa el suelo":** no se oye nada con más de 2.5 m de diferencia de altura (otra planta).
- **Reacción:** al oír algo pasa a **Sospecha** (como mínimo) y va al punto exacto del ruido. Si ya te persigue sin verte, el ruido actualiza dónde cree que estás.

**Estados**

`Patrulla → Sospecha → Alerta → Búsqueda → Patrulla`

- **Búsqueda** dura 12 s y luego vuelve a patrulla. Es la ventana para escapar.
- Al volver, la patrulla se reanuda desde el punto más cercano, no desde cero.

**Qué hace en cada estado** (añadido el 26/11/2026 para M2; tiempos y distancias en `EnemyStats`)

| Estado | Comportamiento | Sale a |
|---|---|---|
| **Patrulla** | Sigue su ruta (1.6 m/s, pausas de 2–5 s) | Sospecha si la detección llega a 35 |
| **Sospecha** | Deja la ruta y va andando al último punto donde te vio. Allí mira alrededor 3 s | Alerta si llega a 100 · Patrulla si tras mirar ha bajado de 35 |
| **Alerta** | Te persigue a 4.5 m/s mientras te ve. Si te pierde, va a tu último punto conocido | Búsqueda al llegar a ese punto o tras 4 s sin verte |
| **Búsqueda** | Recorre puntos al azar en 6 m alrededor de donde te perdió (2.4 m/s), parándose 1 s en cada uno | Alerta si la detección vuelve a 100 · Patrulla a los 12 s |

- En Alerta se detiene a 1.2 m de ti. **Atraparte** (captura y reinicio) llega en M5.
- "Avisa a los cercanos" se programa cuando haya más de un autómata (M6).
- Sobre la cabeza del autómata hay un **indicador de detección**, visible solo cuando es mayor que 0: amarillo al sospechar, rojo en Alerta y naranja en Búsqueda (12).

**Cámaras de seguridad:** son sensores fijos con el mismo cono y medidor, sin oído. No persiguen: al llegar a 100 ponen en Alerta a los autómatas en 15 m.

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
| Andando | 1.0 |
| Corriendo | 1.4 |

**Cómo se mide la luz recibida** (0–1, añadido el 26/11/2026 para M2; valores en `PlayerConfig`)

- Se mide a la altura del pecho (1 m sobre los pies).
- Cada luz puntual o focal suma su iluminación: intensidad ÷ distancia², con el mismo desvanecimiento hasta su alcance que usa URP. Solo cuenta si hay **línea de vista** entre la luz y el jugador: una pared te tapa de una farola.
- La luna suma su intensidad × 0.5, solo si no tienes nada encima.
- Las ventanas encendidas y los neones son emisivos: se ven, pero **no iluminan** al jugador.
- Una iluminación de 1.0 o más es luz plena (luz recibida = 1).

| Banda | Luz recibida | Alcance de visión enemigo (6.1) |
|---|---|---|
| **Iluminado** | ≥ 0.5 | 16 m |
| **Penumbra** | ≥ 0.15 | 9 m |
| **Oscuridad** | < 0.15 | 3 m |

La visibilidad final se limita a 0–100. El factor de distancia no forma parte de la visibilidad del jugador: lo aplica cada enemigo al mirarte (iteración 3 de M2).

- Farolas, neones, pantallas y focos son **apagables**: con Tinieblas, con Arco o cortando su fuente de energía.
- **La oscuridad total no es invulnerabilidad**: a 3 m te ven igual. Evita el "modo dios" de apagarlo todo.
- El HUD muestra un **ojo** que se abre y se cierra según tu visibilidad. Es la información más importante de la pantalla.

### 6.3 Ruido

Sistema de eventos, no de física:

```
NoiseSystem.Emit(posición, radio, intensidad)
```

Cada autómata escucha, calcula si el radio le alcanza, y si le alcanza pasa a Sospecha y va al punto. Sin `AudioSource`, sin física: solo un evento. Barato y predecible.

### 6.4 Estados alterados

Los "verbos" del juego. Todo hechizo aplica uno o más.

| Estado | Efecto | Duración | Se rompe con |
|---|---|---|---|
| **Reiniciando** | Autómata caído: no percibe ni actúa | 20 s | Daño |
| **Distraído** | Va al punto indicado, ignora lo demás | 8 s | Ver al jugador |
| **Cegado** | Cono de visión a 0 (autómatas y cámaras) | 5 s (cámaras: 10 s) | — |
| **Silenciado** | No puede pedir ayuda | 10 s | — |
| **Aturdido** | No se mueve ni ataca, pero sigue viendo | 4 s | Daño |
| **Mojado** | Conduce electricidad: Arco salta entre mojados. Apaga el fuego | 30 s | — |
| **Sobrecalentado** | Ruido continuo, emite luz, daño | 6 s | Agua |

**Regla:** un estado debe ser **visible** (postura, icono, sonido). Si el jugador no puede saber que un autómata está reiniciando, el estado no existe.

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
| Salto | No existe como movimiento. La verticalidad llega con el hechizo Salto (sección 7) |
| Aceleración (tiempo hasta velocidad objetivo) | 0.1 s |
| Suavizado de giro | 0.1 s |
| Altura de pie | 1.8 m |
| Altura agachado | 1.1 m |
| Transición de altura | 0.15 s |
| Modo de agacharse | Alternar (configurable a mantener) |
| Esquema de control | Relativo al personaje (configurable a relativo a la cámara) |
| Giro con `A`/`D` | 150 °/s |
| Retroceder con `S` | 0.6 × la velocidad (1.92 m/s andando) |

**Esquema de control** (25/11/2026, pedido por el usuario): la cámara va siempre a la espalda, así que `WASD` es **relativo al personaje**. `W` avanza hacia donde mira, `S` retrocede más despacio y `A`/`D` lo giran. Solo se corre hacia delante. Con la cámara a la espalda, un control relativo a la cámara haría girar al personaje sin fin, porque cada giro movería también la cámara. El esquema anterior (relativo a la cámara, con órbita por ratón) sigue disponible en `PlayerConfig` y `CameraConfig`.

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
| Seguimiento | Siempre a la espalda del jugador; tarda ~0.2 s en recolocarse al girar |
| Sensibilidad | 0.1 °/píxel horizontal y vertical, como punto de partida a ajustar por el usuario |
| Invertir eje Y | No |
| Altura del punto de mira | 1.5 m sobre los pies del jugador |
| Colisión | No atraviesa suelo ni geometría (Decollider), radio 0.2 m. La detección de suelo mira solo 1.5 m hacia arriba, para no confundir techos con suelo en interiores |
| Oclusión | Si una pared se interpone entre la cámara y el jugador, la cámara se acerca (Deoccluder), hasta un mínimo de 0.5 m |

El ratón queda bloqueado y oculto durante el juego (en el editor, `Esc` lo libera). Con el seguimiento a la espalda activado, el ratón no gira la cámara en horizontal; solo ajusta la altura de la vista.

**Pendiente:** una **vista en primera persona**, que pidió el usuario para más adelante (decisión 18). Encaja con el esquema relativo al personaje.

### 6.7 Interferencia (magia contra máquina)

Tu magia es analógica y altera los circuitos cercanos.

| Parámetro | Valor |
|---|---|
| Radio de interferencia al lanzar | 4 m |
| Efecto en pantallas y neones | Parpadeo (*glitch*) visible 1.5 s |
| Efecto en cámaras dentro del radio | Pasan a Sospecha |

El *glitch* es a la vez **pista y coste**: delata dónde has lanzado, y un jugador listo lo usa como distracción.

---

## 7. Hechizos

Seis en la versión 1. Cada uno con al menos tres usos distintos, y todos con alguna reacción tecnológica (pilar 5).

| # | Hechizo | Coste | Alcance | Efecto base | Usos creativos |
|---|---|---|---|---|---|
| 1 | **Chispa** (fuego) | 8 | 15 m | Proyectil débil (2 daño) a 25 m/s, con luz propia. Al impactar deja una luz de 4 s (intensidad 15, la mitad que una farola; alcance 10 m) y hace un ruido de 8 m. Esa luz **también te ilumina a ti** si estás cerca. El daño llega cuando los autómatas tengan vida (M5) | Sobrecalentar la batería de un autómata, encender una fuga de gas, activar aspersores (vapor que tapa la visión), iluminar una esquina, distraer |
| 2 | **Susurro** | 10 | 20 m | Crea un sonido de **10 m** de radio en el punto exacto de la mira (atraviesa muros con la misma regla que cualquier ruido) | Atraer a un autómata, vaciar una sala, hacer que investiguen una puerta, cubrir tus pasos |
| 3 | **Arco** (rayo) | 14 | 12 m | Descarga eléctrica: aturde 4 s a un autómata o reinicia un dron 20 s | Cegar una cámara 10 s, alimentar un generador apagado, abrir una puerta eléctrica, encadenar entre autómatas mojados |
| 4 | **Tinieblas** | 15 | Área 6 m | Corta la energía de las luces y pantallas del área y crea sombra densa | Abrir una ruta, apagar el foco de un dron, esconderse en el sitio más obvio |
| 5 | **Salto** (teletransporte) | 16 | 8 m | Te lleva al instante a un punto visible, también a cornisas elevadas | Flanquear una unidad pesada, cruzar una barrera láser o una cristalera, escapar de una persecución, subir a la pasarela |
| 6 | **Eco** | 18 | 10 m | Holograma tuyo que camina 6 s y atrae miradas | Vaciar un pasillo, hacer que se persigan entre ellos, comprobar si una sala tiene cámaras |

**Cómo se lanza** (añadido el 27/11/2026 para M3; valores en `SpellData` y `PlayerConfig`)

- **Espacios:** `1` y `2` eligen el hechizo de cada espacio (2 al inicio, sección 9). Clic izquierdo lanza el elegido.
- **Apuntar:** el hechizo sale de las manos hacia donde mira la cámara, pero levantado 20° (el ángulo inicial de la cámara), así que con la vista normal se apunta **en horizontal**. Subir o bajar la vista con el ratón lo inclina. Va a lo primero que toque esa línea, o al punto de su alcance si no toca nada. **La mira se dibuja justo en ese punto**, así que nunca engaña. (Con la cámara mirando 20° hacia abajo, una mira fija en el centro apuntaba al suelo a 4 m.)
- **Coste:** sin maná suficiente no se lanza y no gasta nada (la mira se apaga).
- **Ruido:** lanzar emite un ruido de **6 m** donde estás (6.1). El efecto del hechizo hace su propio ruido donde ocurre.
- **Intervalo mínimo:** 0.3 s entre lanzamientos, para que no se pueda disparar en ráfaga con el mismo clic.
- El clic derecho para apuntar con más precisión queda para cuando haga falta (Arco, Salto).

**Arco del jugador en M4** (añadido el 30/11/2026; valores en `Spell_Arco`)

- Descarga **instantánea** desde las manos hasta el punto de la mira (12 m). Se ve un rayo azul quebrado durante 0.15 s.
- Si alcanza a un autómata, queda **Aturdido 4 s**: no se mueve ni descarga su porra, pero **sigue viendo y oyendo**. Mientras está aturdido no ejecuta Arco, así que no se puede estudiar.
- Al despertar sigue en el estado en el que estaba (si te perseguía, te sigue persiguiendo).
- Donde impacta hay un destello azul de 0.5 s y un ruido de 6 m.

**Efectos visibles** (30/11/2026, el usuario no veía Susurro ni Arco al lanzarlos)

- **Susurro:** tres ondas violetas que se expanden (1.6 m) donde suena. Son solo para el jugador; los autómatas reaccionan al ruido, no a las ondas.
- **Arco:** rayo azul quebrado que chisporrotea 0.35 s desde las manos hasta el impacto, con su destello.
- **Chispa:** sin cambios (proyectil con luz).

**Reglas de Salto**

- Nunca atraviesa geometría sólida: muros, suelos y techos. Sí atraviesa cristal, rejas y barreras láser.
- El destino debe ser suelo válido, con espacio para tu altura actual. Si no lo es, el hechizo no se lanza y no gasta maná.
- Al llegar hace ruido (3 m) y aparece un destello breve.

**Reservados para la versión 2** (no programar): Sueño, Atadura, Levitar, Silencio, Visión lejana, Transmutar, Escudo.

### 7.1 Cómo se aprende un hechizo

**Observación, no botín.** No hay cofres, pergaminos ni actualizaciones de firmware que comprar.

1. El autómata debe **ejecutar el hechizo**, lo que solo hace cuando está en Sospecha, Búsqueda o persiguiendo (ver sección 8).
2. Tú debes estar **a menos de 12 m**, con el autómata **en pantalla**, sin estar detectado.
3. Mientras se cumple, se llena una **barra de estudio** (4 s acumulados).
4. Si te detecta, la barra se vacía a la mitad, no a cero.
5. Al llenarse: el hechizo se añade al grimorio y se guarda inmediatamente.

**Consecuencia de diseño:** el jugador *quiere* que lo persigan, pero no que lo atrapen. Ese es el tono de todo el juego.

**Aclaraciones (30/11/2026, M4):** "sin estar detectado" significa que **ningún autómata te ve en ese momento** (decisión 20). Al principio tienes Chispa y Susurro en los espacios 1 y 2; el primer hechizo que se aprende es **Arco** y va al espacio 3.

**Cómo ejecuta Arco el Androide de seguridad** (valores en `EnemyStats`)

- Mientras está en **Alerta**, su porra está cargada: brilla en azul eléctrico. Todo ese tiempo cuenta como "ejecutando Arco" para el estudio.
- Si su objetivo está a **2.5 m** o menos, descarga: **0.7 s de aviso** (la porra se para y parpadea cada vez más fuerte) y después un destello de 0.25 s con un ruido de 6 m. Entre descargas espera 2 s.
- Si te pierde de vista y llega a tu último punto conocido, **descarga allí una vez** antes de pasar a Búsqueda. Es la oportunidad de estudiarlo desde un escondite.
- Durante el aviso y la descarga no se mueve. El destello ilumina, así que si estás cerca **te delata**.
- En M4 no hace daño. El daño llega en M5.

**Cómo se mide el estudio** (M4 iteración 2; valores en `PlayerConfig`: 12 m, 4 s, se conserva el 50 %)

- "En pantalla" significa dentro del encuadre de la cámara **y sin muros entre la cámara y el pecho del autómata**. Ver su silueta a través de una pared no cuenta.
- La barra baja a la mitad **cada vez que un autómata empieza a verte**, no de forma continua.
- El progreso se acumula entre provocaciones: dejar de mirar no lo borra.
- Si varios autómatas enseñan algo nuevo, se estudia el que cumple las condiciones, o si no el más cercano.

### 7.2 Combinaciones (versión 1.1, gratis si sobra tiempo)

| Combinación | Resultado |
|---|---|
| Mojado + Arco | Descarga en cadena: reinicia a todos los mojados conectados |
| Arco + Chispa | El núcleo expuesto se sobrecalienta y explota (destruye, muy ruidoso) |
| Salto + Arco | Teletransporte a la espalda de una unidad pesada y descarga en su punto débil |
| Tinieblas + Eco | Holograma en la oscuridad: nadie distingue cuál eres |
| Susurro + Chispa | El autómata va al ruido y lo recibe una fuga de gas encendida |

No se implementa hasta que los seis hechizos base funcionen.

---

## 8. Enemigos (autómatas de Vértice)

Cada arquetipo existe para **enseñar un hechizo** y para **amenazar de una forma distinta**.

| Autómata | Vida | Visión | Oído | Hechizo que ejecuta | Lo ejecuta cuando | Aprendes |
|---|---|---|---|---|---|---|
| **Dron de vigilancia** | 20 | Aguda (+25% alcance) | Sordo (−50% radio) | **Chispa** (bengala que ilumina un punto) | Está en Búsqueda | Chispa |
| **Androide de servicio** | 30 | Normal | Normal | **Susurro** ("¿Hola? ¿Hay alguien?") y **Eco** (holograma de sí mismo para cubrir dos sitios) | Susurro en Sospecha; Eco en Búsqueda | Susurro, Eco |
| **Androide de seguridad** | 45 | Normal | Normal | **Arco** (porra eléctrica a distancia corta) | Te persigue | Arco |
| **Unidad de contención** | 120 | Mala (−30%) | Normal | **Tinieblas** (corta las luces y te busca con sensor térmico a 6 m) | Está en Búsqueda | Tinieblas |
| **Cazador** | 40 | Excelente | Bueno (+25% radio) | **Salto** (se teletransporta a tu último punto conocido) | Te persigue | Salto |
| **Director** | 150 | Excelente | Excelente | Todos | Según fase | — (jefe) |

**Rasgos de cada uno**

- **Dron:** rápido y frágil. Al detectarte avisa a todos los autómatas en 20 m. Arco lo reinicia.
- **Unidad de contención:** lenta y **blindada por delante**: de frente es inmune a Arco y Chispa. Hay que flanquearla (Salto).
- **Cazador:** el único que no pierde el rastro con facilidad: su Búsqueda dura 20 s en vez de 12.

**Regla de oro de la IA:** el autómata siempre **telegrafía** lo que va a hacer (0.6–0.9 s de animación, luz y sonido). El jugador debe poder reaccionar. Si muere por algo que no vio, es un bug de diseño.

**Rutinas:** cada autómata tiene una ruta de 3–6 puntos con pausas de 2–5 s. Las rutinas son públicas: el jugador puede aprenderlas observando. La segunda vez que juegas, eres más rápido porque *tú* sabes más.

**Movimiento de los autómatas** (`EnemyStats`; valores iniciales del Androide de seguridad, añadidos el 26/11/2026 para M2)

| Parámetro | Valor | Por qué |
|---|---|---|
| Velocidad de patrulla | 1.6 m/s | La mitad que tú andando: puedes seguirle y adelantarle sin correr |
| Velocidad de persecución | 4.5 m/s | Más que tú andando (3.2) y menos que corriendo (6.0): correr te salva, pero hace ruido |
| Giro | 360 °/s | Se gira rápido, para que su cono de visión cambie de forma legible |
| Aceleración | 8 m/s² | Arranca y frena sin deslizar |
| Distancia para dar por alcanzado un punto | 0.3 m | |
| Pausa en cada punto | 2–5 s, al azar en cada parada | |
| Altura de los ojos (visor) | 1.68 m | El cono y la línea de vista salen del visor |

**Cómo mira un autómata** (añadido el 26/11/2026, M2 iteración 3). Te ve si se cumplen las tres cosas:

1. Estás dentro de su cono de 110°.
2. Estás más cerca que el alcance de tu banda de luz (6.1), multiplicado por su visión: aguda 1.25, normal 1 o mala 0.7.
3. Hay línea de vista desde el visor hasta tu pecho o tu cabeza: un muro, un coche o una esquina te tapan.

Lo calcula un único gestor de percepción para todos los autómatas, 10 veces por segundo. Que te vea no te detecta al instante: eso lo decide el medidor de detección (iteración 4).

Las rutas son puntos colocados en la escena (`PatrolRoute`); los números viven en `EnemyStats`.

---

## 9. Progresión

### Lo que progresa

| Elemento | Cómo |
|---|---|
| **Hechizos** | Observando a quien los ejecuta (6 en total) |
| **Espacios de hechizo** | 2 rápidos al inicio, 4 al final |
| **Conocimiento del espacio** | Del jugador, no del personaje |
| **Objetos** | Viales de maná, tarjetas de acceso |

### Lo que **no** progresa

Sin niveles, sin experiencia, sin puntos de habilidad, sin árbol, sin mejoras de hechizos, sin equipo, sin mejoras numéricas. **El personaje no se vuelve más fuerte: se vuelve más capaz.**

### Guardado

- Autoguardado al aprender un hechizo y al alcanzar un objetivo.
- `PlayerPrefs` en el MVP; JSON en `Application.persistentDataPath` en la versión 1.
- Desde M4 (30/11/2026) se guardan los hechizos aprendidos (clave `Grimorio.LearnedSpells`, por nombre de asset). Al aprender uno sale el aviso "Hechizo aprendido: Arco · tecla 3" y va al siguiente espacio. Al volver a jugar se cargan en silencio y ningún autómata los vuelve a enseñar. Para repetir pruebas: menú **Grimorio → Borrar hechizos aprendidos**.

---

## 10. El Recinto (sandbox)

**Decisión v0.3:** no hay niveles diseñados ni puzles con soluciones orquestadas. Hay **un espacio sistémico** donde las soluciones aparecen solas porque los sistemas se combinan.

### Por qué

Si las soluciones las escribe el diseñador, el jugador las descubre una vez y el juego se acaba. Si las produce la simulación, cada partida es distinta y el jugador siente que fue su idea. Eso es lo que buscas: **jugar con la magia, no resolver el nivel del diseñador.**

### Qué es El Recinto

**Un distrito de la ciudad** (cambio del 25/11/2026, pedido por el usuario con referencias de ciudad low-poly): **4 × 4 manzanas** de 30 m separadas por calles de 10 m, unos **170 × 170 m**, cerrado por sus bordes. Es de noche y llueve. La escena es `Assets/_Project/Scenes/Ciudad.unity` y la genera `CitySceneBuilder` (menú **Grimorio → Montar escena Ciudad**). Contiene:

- **Calles con aceras** elevadas, edificios de fachadas variadas (ladrillo, amarillo, azul grisáceo, beige) y **parques** con árboles.
- **La torre de Vértice** en una manzana central, visible desde cualquier calle. Su planta baja (vestíbulo con **pasarela elevada**, oficinas y sala de servidores) es el interior principal del distrito y la meta habitual.
- **Interiores jugables** solo donde aportan sistemas (la torre, algún almacén). El resto de edificios son volumen, tejados y cornisas: con Salto se puede subir a los tejados bajos.

Construcción por pasadas, todas hechas el 25/11/2026:

1. **Trazado y volumetría** ✅
2. **Fachadas** ✅: ventanas por planta (un 35 % encendidas), cornisas entre plantas y bandas en la torre.
3. **Calle** ✅: una farola con luz real y una papelera en cada cruce, pasos de cebra, neones en el 40 % de las plantas bajas y bancos en los parques. Las farolas solo están en los cruces: entre una y otra quedan tramos en **penumbra**, que son el terreno del sigilo (6.2).
4. **Noche** ✅: luna fría, niebla, lluvia que sigue al jugador y se para bajo techo, asfalto mojado, y bloom, ACES y viñeta.
5. **Interior de la torre** ✅: vestíbulo de 8 m con recepción, pilares y fuente; oficinas; escalera a una **pasarela a 4 m**; y **sala de servidores** con el **núcleo de datos** (el objetivo).

Rendimiento medido en el editor: unos 130–160 FPS.
- **Objetos con reacciones**: farolas y neones, pantallas, cámaras, aspersores, tuberías de gas, puertas eléctricas, generadores, charcos, cristaleras y barreras láser.
- **3–6 autómatas** con rutinas propias que siguen sin ti.
- **Un objetivo simple y sistémico**: robar un núcleo de datos, apagar el servidor principal o llegar a la pasarela.

No hay guion ni puzles. Hay reglas.

### Las reglas de la simulación (esto sustituye al diseño de niveles)

1. **Todo objeto reacciona de forma predecible a un hechizo.** Si el jugador puede imaginar que funciona, funciona.
2. **Los autómatas reaccionan a lo que pasa, no a lo que yo preví.** Si un generador explota, van a mirar.
3. **Ninguna solución es la única.** Si una acción resuelve el problema demasiado bien, el sistema le pone un coste (ruido, maná, tiempo, interferencia).
4. **La información es consistente.** Lo que ves es lo que hay. Sin trampas invisibles.
5. **El espacio se lee sin minimapa.** Se ve casi entero desde el vestíbulo.

### Progresión dentro del Recinto

Como no hay niveles que desbloqueen hechizos, **el Recinto se abre por capas**:

| Etapa | Autómatas presentes | Hechizo que puedes aprender |
|---|---|---|
| 1 | 2 Drones | Chispa |
| 2 | + Androide de servicio | Susurro y Eco |
| 3 | + Androide de seguridad | Arco |
| 4 | + Unidad de contención + Cazador | Tinieblas y Salto |
| 5 | + Director | — (prueba final) |

Cada capa se activa al aprender el hechizo de la anterior. Es progresión por conocimiento, no por niveles. Salto llega en la etapa 4: **el conocimiento abre el espacio**, porque hasta entonces la pasarela solo se alcanza por la escalera vigilada.

### Lo que queda aplazado, no descartado

Los niveles diseñados, las tres rutas, los secretos y la narrativa **no se tiran: se aplazan**. Si el sandbox funciona, se puede vestir con más plantas de la torre o calles de la ciudad. Pero eso es contenido, no mecánica, y llega después de que el sistema se sienta bien.

**MVP (hito 6): El Recinto completo y pulido.** Un sandbox pequeño que engancha vale más que seis niveles regulares. Es el equivalente a la "vertical slice" del plan Arcanista urbano.

---

## 11. Fracaso, tensión y recompensa

| Situación | Consecuencia |
|---|---|
| Te detectan | Persecución. No es derrota. |
| Te alcanzan | **Capturado**: reinicio en el último checkpoint, sin perder hechizos |
| Mueres | Reinicio en checkpoint. Vida 60, tres impactos de Androide de seguridad (20 cada uno). |
| Destruyes un autómata | +ruido, +alerta global, y ese autómata ya no puede enseñarte nada |
| Terminas sin ser visto | Distintivo "Sombra" |
| Terminas aprendiendo el hechizo | Distintivo "Estudioso" |
| Terminas sin destruir ningún autómata | Distintivo "Manos limpias" |

Los distintivos no dan poder. Dan **una razón para repetir la partida**, que es contenido gratis.

---

## 12. Interfaz

### HUD mínimo

| Elemento | Dónde | Por qué |
|---|---|---|
| **Ojo de visibilidad** | Centro-abajo | La información más importante del juego |
| Maná | Abajo izquierda | |
| Hechizo activo + rueda | Abajo derecha | |
| Arco de detección sobre autómatas y cámaras | Sobre el sensor | Solo cuando >0 |
| Barra de estudio | Sobre el autómata observado | Solo durante la observación. Morada, encima de la de detección; se queda 1.5 s más apagada al pausarse. Conserva su tamaño en pantalla a partir de 5 m *(M4, 30/11/2026)* |
| Objetivo actual | Arriba izquierda, una línea | Sin minimapa |

### Pantalla de controles (añadida el 30/11/2026, a petición del usuario)

Al empezar la partida aparece una pantalla con el título, dos consejos ("muévete en la oscuridad", "provoca y observa para aprender") y la lista de controles. El juego queda **en pausa** mientras se ve. **Enter, Espacio o Esc** la cierran y **H** la vuelve a abrir en cualquier momento.

### Opciones (provisionales hasta el menú de M8)

| Tecla | Opción | Qué cambia |
|---|---|---|
| `F2` | **Calidad gráfica** Baja / Media / Alta | Nivel de calidad de Unity con su asset de URP: resolución interna (75 % en Baja), antialiasing, distancia y resolución de sombras, sombras suaves y HDR. Además, posprocesado apagado en Baja y menos lluvia (40 / 70 / 100 %). Se recuerda entre partidas |
| `F3` | **Día / noche** | De día: sol, cielo azul, poca niebla, farolas apagadas y sin lluvia. Se recuerda entre partidas |

**Ojo con el día:** el sol cuenta como luz en la visibilidad (6.2), así que en exteriores estás casi siempre **iluminado** y los autómatas te ven a 16 m. El juego está diseñado para la noche; el día es una opción para ver la ciudad y para probar.

### Lo que no hay

Minimapa, brújula, marcadores permanentes, enemigos resaltados a través de paredes (salvo con un hechizo futuro), daño flotante, barras de vida enemigas.

---

## 13. Arte y audio

### Estética

Ciudad nocturna con lluvia. **Lo corporativo es frío**: blanco, cian y neón, superficies limpias, pantallas por todas partes. **La magia es cálida y orgánica**: chispas doradas, fuego, runas que distorsionan las pantallas cercanas. Todo lo iluminado es visible, todo lo oscuro es seguro. La estética *es* la mecánica.

**Estilo de modelado:** low-poly estilizado, con caras planas y colores lisos, sin texturas detalladas ni realismo. Proporciones humanas naturales. La referencia la aportó el usuario el 25/11/2026: un personaje low-poly de colores planos. Se toma el **estilo**, no la ropa. Este estilo es barato de producir para una persona y deja que la luz y el neón hagan el trabajo visual.

**Protagonista:** un **adolescente con sudadera de capucha gris**. La capucha es su silueta reconocible, y que sea gris lo hace neutro frente al neón: no destaca ni en la luz ni en la sombra, solo la magia le da color.

| Fase | Personaje | Enemigos | Escenario |
|---|---|---|---|
| MVP | Adolescente provisional hecho con cubos de colores planos: sudadera y capucha grises, vaqueros, cara al frente (`BootstrapSceneBuilder`, 25/11/2026). Al agacharse se aplasta en vertical; la pose real llega con el modelo y las animaciones | Cápsulas con un "visor" que indica hacia dónde miran | Cubos y plano |
| Versión 1 | Adolescente low-poly con capucha gris, rig humanoide compatible con Mixamo | Robots low-poly de packs gratuitos o modelos simples propios | Kit modular urbano/sci-fi low-poly gratuito |

**Clips mínimos del jugador:** idle, agachado-idle, andar, agachado-andar, correr, lanzar, apuntar, recibir daño, capturado. (9)
**Clips mínimos del autómata:** idle, andar, escanear, ejecutar hechizo, reiniciando, aturdido, alerta. (7)

### VFX

Los efectos son los que hacen que la magia se sienta poderosa, pero **llegan en M8 (pulido)**. Hasta entonces, partículas básicas que comuniquen la regla (luz, chispa, destello de Salto) sin buscar belleza. Prioridad en M8: Chispa, Arco, estela de Salto, *glitch* de interferencia y cortocircuitos.

### Audio (crítico, no decorativo)

En un juego de sigilo, el sonido **es** información. Contraste: **zumbidos sintéticos** de las máquinas contra el **estruendo orgánico** del fuego y el trueno.

- Pasos propios: te dicen cuánto ruido haces.
- Servos y rotores de los autómatas: te dicen dónde están sin verlos.
- El "¿Hola?" sintetizado de sospecha: el aviso más importante del juego.
- Sirena de alerta: fallo grave.
- La lluvia como fondo constante. Cuando la lluvia es lo único que suena, el jugador se relaja. Y ahí es donde lo pillan.

---

## 14. Fuera de alcance para la versión 1

- Primera persona y manos animadas.
- Combate cuerpo a cuerpo, armas, parry, arenas de combate.
- Árbol de habilidades, mejoras de hechizos, niveles, XP, mejoras numéricas.
- Inventario complejo o crafting.
- Mundo abierto, calles conectadas, más plantas de la torre.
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
| **Salto rompe el espacio** (meterse en paredes, caer fuera, saltarse todo el Recinto) | Alto | Solo destinos validados (suelo, espacio libre, línea de vista). Alcance corto (8 m). Llega en la capa 4 |
| **La creatividad emergente es difícil de depurar** | Alto | `DebugOverlay` obligatorio, gizmos de visión, ruido y estados desde el hito 2 |
| **El jugador no encuentra nada que hacer** | Alto | Un objetivo siempre visible y 3–6 autómatas con rutinas legibles |
| El bucle de estudio resulta tedioso | Alto | Barra de 4 s, feedback constante, y probarlo en el hito 4 |
| Los sistemas emergentes generan bugs raros | Alto | Límites claros: 6 hechizos, 7 estados, 1 tipo de ruido |
| El jugador no entiende por qué lo vieron | Alto | Ojo de visibilidad + arco de detección + audio de sospecha |
| Los VFX se comen el tiempo | Medio | Prohibidos antes de M8 salvo lo mínimo para entender la regla |
| Se añade contenido antes de pulir | Alto | Regla: no se abre un hito sin cerrar el anterior |
| El proyecto se hace gigante | Alto | MVP: El Recinto. Cualquier calle o planta extra es un hito posterior |

---

## 16. Hitos

| # | Hito | Criterio de aceptación |
|---|---|---|
| M0 | Documento y repo | GDD aprobado, Git inicializado |
| M1 | Movimiento y cámara | Cápsula que anda, corre, se agacha y se mueve con cámara orbital. Sin enemigos. Se siente bien. |
| M2 | **Percepción** | Un autómata patrulla, te ve, sospecha, te persigue y te pierde. Sin hechizos. *Este es el hito que decide el proyecto.* |
| M3 | Hechizos base | Chispa y Susurro funcionan: ruido, luz, distracción, maná |
| M4 | Aprender observando | Barra de estudio, UI, guardado del hechizo |
| M5 | Recinto jugable | Objetivo, checkpoint, detección, captura y reinicio |
| M6 | **Sandbox integrado** | El Recinto completo: 4 estancias + vestíbulo, objetos reactivos tecnológicos, 3–6 autómatas, capas de progresión |
| M7 | Contenido de sistemas | 6 hechizos (con Arco y Salto), 5 autómatas, cámaras, combinaciones, Director |
| M8 | Pulido | VFX, menús, audio, equilibrio, build final |

Equivalencia con el plan Arcanista urbano: su "greybox" son M1–M5 y su "vertical slice" es M6. No hay fechas por semanas: un hito termina cuando cumple su criterio.

**Estimación honesta:** M2 y M6 son los dos momentos donde el proyecto se puede caer. Todo lo demás es trabajo constante.

---

## 17. Decisiones abiertas

| # | Decisión | Valor por defecto |
|---|---|---|
| 1 | ¿Tercera o primera persona? | **Tercera**. Confirmado en la fusión v0.4 aunque el plan nuevo proponía primera (ver sección 0) |
| 2 | ¿Se puede destruir a un enemigo? | Sí, pero hace ruido y alerta. El juego no lo impide |
| 3 | ¿Aprender observando o al derrotar? | **Observando**. Destruir un autómata no enseña nada |
| 4 | ¿Maná o enfriamientos? | Maná |
| 5 | ¿Niveles o sandbox? | **Sandbox sistémico**. Los niveles quedan aplazados |
| 6 | ¿Tono? | Misterioso, nocturno, lluvia y neón, sin gore |
| 7 | ¿Saltar? | **No** como movimiento. La verticalidad la da el hechizo Salto |
| 8 | ¿Idioma del código? | Identificadores en inglés, comentarios en español |
| 9 | ¿Cámara propia o Cinemachine? | **Cinemachine 3** (OrbitalFollow + Decollider). `ThirdPersonCamera` solo aplica `CameraConfig` *(decidido 16/11/2026)* |
| 10 | ¿Agacharse mantener o alternar? | **Alternar** por defecto, booleano en `PlayerConfig` *(decidido 16/11/2026)* |
| 11 | ¿Correr agachado? | `Shift` te levanta si hay sitio *(decidido 16/11/2026)* |
| 12 | ¿Acciones de input? | Definidas en código dentro de `InputReader`, sin asset `.inputactions` *(decidido 16/11/2026)* |
| 13 | ¿Ambientación? | **Ciudad de neón y megacorporación Vértice**, enemigos autómatas *(fusión v0.4, aprobado 25/11/2026)* |
| 14 | ¿Árbol de habilidades? | **No**. El plan nuevo lo proponía; contradice la sección 9 *(fusión v0.4, aprobado 25/11/2026)* |
| 15 | ¿Qué hechizos salen? | Sueño y Atadura pasan a v2; entran Arco y Salto *(fusión v0.4, aprobado 25/11/2026)* |
| 16 | ¿Protagonista y estilo? | **Adolescente con capucha gris**, estilo **low-poly de colores planos** *(decidido por el usuario 25/11/2026)* |
| 17 | ¿Qué es El Recinto? | **Un distrito de 4 × 4 manzanas** (~170 × 170 m) con la torre de Vértice en el centro, en vez de solo la planta baja de la torre *(pedido por el usuario 25/11/2026)* |
| 18 | ¿Cámara y controles? | **Cámara siempre a la espalda** y **WASD relativo al personaje** (A/D giran). Vista en primera persona **pendiente, para más adelante** *(pedido por el usuario 25/11/2026)* |
| 19 | ¿Opciones de día/noche y calidad? | **Sí**: F3 día/noche y F2 calidad Baja/Media/Alta, provisionales hasta el menú de M8 (12) *(pedido por el usuario 27/11/2026)* |
| 20 | ¿Qué es "sin estar detectado" al estudiar (7.1)? | **Que ningún autómata te vea en ese momento.** Que te persiga no basta para impedir el estudio: el bucle es provocar, esconderse y mirar *(aprobado 30/11/2026)* |
| 21 | ¿Qué hechizo se aprende en M4? | **Arco**, del Androide de seguridad, el único autómata de la escena. En M4 Arco solo aturde 4 s; el resto de sus usos llega en M7 *(aprobado 30/11/2026)* |
| 22 | ¿Cómo aprende los controles un jugador nuevo? | **Pantalla de controles al empezar**, en pausa, con H para volver a verla *(pedido por el usuario 30/11/2026)* |

---

## 18. Glosario

| Término | Significado |
|---|---|
| **Grimorio** | El conjunto de hechizos aprendidos |
| **Vértice** | La megacorporación que ejecuta magia robada en sus autómatas |
| **Autómata** | Cualquier enemigo: dron, androide, unidad de contención, cazador o Director |
| **Bucle de estudio** | Provocar → esconderse → observar → aprender |
| **Sabotaje** | Usar un hechizo contra la tecnología en vez de contra la vida de un enemigo |
| **Interferencia** | *Glitch* que provoca tu magia en los aparatos cercanos |
| **Visibilidad** | Cuánto te ve el mundo ahora mismo (0–100) |
| **Detección** | Cuánto te ha visto *un* sensor (0–100) |
| **Sospecha / Alerta / Búsqueda** | Estados de la IA |
| **Telegrafía** | Anticipación visible antes de una acción enemiga |
| **El Recinto** | La planta baja de la torre de Vértice: zona cerrada y sistémica donde ocurre toda la acción |
| **Sandbox** | Espacio con reglas, no con puzles: las soluciones las produce la simulación |
| **Vertical slice** | El Recinto terminado y pulido que demuestra el juego completo (M6) |
