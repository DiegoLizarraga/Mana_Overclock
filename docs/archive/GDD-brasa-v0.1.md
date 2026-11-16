# BRASA — Documento de Diseño (GDD)

**Versión:** 0.1
**Fecha:** 31 de octubre de 2026
**Estado:** borrador para validar antes de escribir código
**Motor:** Unity 6 LTS (URP) — 3D, tercera persona

---

## 0. Cómo leer este documento

Tres bloques:

1. **Qué es el juego** (secciones 1–4): pitch, pilares y bucles.
2. **Cómo se juega** (secciones 5–11): controles, números, enemigos, progresión, contenido.
3. **Cómo se construye** (secciones 12–17): arte, alcance, riesgos, hitos y decisiones abiertas.

Los números de las tablas son **valores iniciales**, no verdad revelada. Se ajustan jugando, y por eso vivirán en ScriptableObjects y no dentro del código.

> **Regla del documento:** si algo no está aquí, no se programa. Si aparece una idea nueva, primero se escribe aquí y después se implementa.

---

## 1. Ficha

| Campo | Valor |
|---|---|
| Nombre clave | **Brasa** |
| Género | Acción 3D en tercera persona, arenas, progresión ligera |
| Cámara | Tercera persona orbital con *lock-on* |
| Modo | Un jugador |
| Plataforma | PC (Windows), teclado + ratón |
| Duración de una partida completa | 20–30 min |
| Duración del MVP | 3–5 min |
| Equipo | 1 persona + asistencia de IA |
| Arte | Primitivas → Mixamo → packs gratuitos |
| Persistencia | `PlayerPrefs` en el MVP, JSON después |

---

## 2. Pitch

Eres el último guardián de una brasa que se apaga. Cada noche, las criaturas huecas suben hasta el santuario atraídas por el calor. No puedes matarlas todas: puedes aguantar hasta que amanezca.

Cada enemigo que cae deja **brasa**. Con ella alimentas tu fuego, y tu fuego te hace más fuerte. Morir no apaga la brasa: solo cuesta tiempo.

**Una frase:** *un juego de combate cuerpo a cuerpo donde aguantas oleadas mientras tu personaje se vuelve más fuerte entre arena y arena.*

---

## 3. Pilares de diseño

Todo lo que se implemente debe poder justificarse con uno de estos tres:

1. **El combate se lee.** Cada ataque enemigo tiene telegrafía clara: animación de anticipación, color, sonido. El jugador nunca debe morir por algo que no vio venir.
2. **Morir no castiga, enseña.** Al morir se reinicia la arena, no la partida. Las mejoras compradas se conservan. El castigo es el tiempo perdido, no el progreso.
3. **Pocas mecánicas, muy pulidas.** Cuatro verbos: moverse, atacar, esquivar, bloquear. Nada más se añade hasta que esos cuatro se sientan bien.

---

## 4. Bucles de juego

### Micro (5–20 s) — el combate
```
Leer telegrafía → esquivar o bloquear → castigar en la ventana → ganar brasa
```

### Sesión (3–6 min) — la arena
```
Entrar a la arena → 2–3 oleadas → limpiar → gastar brasa en mejoras → siguiente arena
```

### Macro (20–30 min) — la partida
```
Arena 1 → Arena 2 → Arena 3 → Arena 4 → Jefe → final
```

**Punto clave:** el jugador siempre sabe cuánto falta. El HUD muestra la oleada actual (`Oleada 2/3`).

---

## 5. Controles

| Acción | Teclado + ratón | Gamepad (post-MVP) |
|---|---|---|
| Mover | `WASD` | Stick izquierdo |
| Cámara | Ratón | Stick derecho |
| Ataque ligero | Clic izquierdo | `RB` |
| Ataque fuerte | Clic derecho | `RT` |
| Esquivar | `Espacio` | `B` |
| Correr | `Shift` (mantener) | `LS` pulsado |
| Bloquear / Parry | `F` (mantener) | `LB` |
| Lock-on | `Q` | `R3` |
| Curar | `R` | `Y` |
| Pausa | `Esc` | `Start` |

**Decisión:** el bloqueo y el parry comparten tecla. Mantener = bloqueo. Pulsar en el instante = parry. Es el patrón más legible para un primer juego.

---

## 6. Movimiento

| Parámetro | Valor inicial | Nota |
|---|---|---|
| Velocidad caminar | 2.5 m/s | Con lock-on activo |
| Velocidad correr | 5.0 m/s | Por defecto |
| Velocidad sprint | 7.0 m/s | Fuera de combate |
| Aceleración | 40 m/s² | Respuesta inmediata |
| Velocidad de giro | 720 °/s | |
| Gravedad | −20 m/s² | |
| Altura de salto | 0 m | **No hay salto.** Ver sección 13 |
| Radio del jugador | 0.35 m | Cápsula |

### Esquiva (dodge roll)

| Parámetro | Valor |
|---|---|
| Distancia | 4.5 m |
| Duración | 0.40 s |
| Invulnerabilidad | 0.06 s → 0.30 s |
| Coste de stamina | 25 |
| Enfriamiento | 0.25 s |

La esquiva tiene *input buffer* de 0.15 s: si pulsas justo antes de poder esquivar, se ejecuta igual. Esto es lo que hace que se sienta responsiva.

### Stamina

| Parámetro | Valor |
|---|---|
| Máximo | 100 |
| Regeneración | 25 /s |
| Retardo antes de regenerar | 0.9 s |
| Coste de ataque ligero | 8 |
| Coste de ataque fuerte | 30 |
| Coste de bloqueo | 12 por impacto recibido |

Sin stamina no hay esquiva ni ataque. Es el recurso que impide el *button mashing*.

### Lock-on

| Parámetro | Valor |
|---|---|
| Rango de adquisición | 15 m |
| Ángulo | 60° desde el frente de cámara |
| Retención fuera de rango | 2 s |
| Velocidad de reorientación | 8 rad/s |

Con lock-on el personaje mira al objetivo y la cámara lo encuadra. Sin lock-on, la cámara es libre y el personaje gira hacia la dirección de movimiento.

---

## 7. Combate

### Ataques del jugador

| Ataque | Daño | Alcance | Duración | Ventana de daño | Notas |
|---|---|---|---|---|---|
| Ligero 1 | 10 | 1.8 m | 0.45 s | 0.15–0.28 s | Inicia combo |
| Ligero 2 | 12 | 1.8 m | 0.45 s | 0.15–0.28 s | Encadena |
| Ligero 3 | 18 | 2.2 m | 0.60 s | 0.20–0.36 s | Fin de combo, más poise |
| Fuerte | 32 | 2.4 m | 0.90 s | 0.45–0.60 s | Rompe guardia, hiperarmadura |

**Hiperarmadura** = no te interrumpen mientras el ataque fuerte está en curso, pero sigues recibiendo daño.

### Feedback de impacto (lo que hace que "se sienta")

| Efecto | Valor |
|---|---|
| *Hitstop* en golpe ligero | 60 ms |
| *Hitstop* en golpe fuerte | 120 ms |
| Sacudida de cámara | 0.08 s, amplitud proporcional al daño |
| Destello del enemigo | 80 ms |
| Sonido | Capa de impacto + capa de "carne" |

**Esto no es opcional.** Un combate sin hitstop se siente como golpear el aire, aunque los números sean correctos.

### Poise (aguante de postura)

Cada enemigo tiene una barra de poise oculta (0–100).

| Fuente | Poise quitado |
|---|---|
| Ligero 1–2 | 20 |
| Ligero 3 | 35 |
| Fuerte | 60 |
| Parry exitoso | 100 (aturde directo) |

Al llegar a 0, el enemigo entra en **stagger** 1.0 s: no se mueve, no ataca, recibe 25% más daño.

### Parry y bloqueo

| Parámetro | Valor |
|---|---|
| Ventana de parry | 0.18 s tras pulsar |
| Éxito de parry | Stamina llena, enemigo aturdido 1.5 s, próximo golpe ×2 daño |
| Bloqueo: reducción de daño | 70% |
| Bloqueo: coste | 12 stamina por impacto |
| Bloqueo sin stamina | Guardia rota, stagger 1.0 s |

### El jugador recibe daño

| Parámetro | Valor |
|---|---|
| Vida | 100 |
| Invulnerabilidad tras recibir daño | 0.4 s |
| Curas por arena | 2 (recuperan 40 cada una) |
| Tiempo de uso de cura | 1.2 s (interrumpible) |

### Muerte

Muerte → pantalla de derrota → reinicio de la **arena actual** con la vida llena y las mejoras intactas. La brasa no gastada se conserva.

---

## 8. Enemigos

Tres arquetipos. Ni uno más en la versión 1.

| Enemigo | Vida | Daño | Velocidad | Telegrafía | Comportamiento |
|---|---|---|---|---|---|
| **Hueco** | 45 | 10 | 3.0 m/s | 0.6 s | Persigue y ataca en 2 golpes. El enemigo escuela. |
| **Portador** | 70 | 14 | 2.2 m/s | 0.7 s | Bloquea de frente. Hay que romper poise o flanquear. |
| **Ascua** | 30 | 8 | 2.5 m/s | 0.8 s | Mantiene 8–12 m, lanza proyectil lento y esquivables. |
| **Corona de Ceniza** (jefe) | 400 | 18 | 3.2 m/s | 0.9 s | Dos fases. Cuatro ataques. Ver abajo. |

### Jefe: Corona de Ceniza

**Fase 1 (100%–50% de vida)**
1. Barrido horizontal — telegrafía 0.9 s, esquivable hacia atrás.
2. Embestida — telegrafía 0.8 s, esquivable lateral.
3. Golpe de área — telegrafía 1.1 s, hay que salir del círculo.

**Fase 2 (50%–0%)** — se suma:
4. Invocación: aparecen 2 Huecos (máximo 2 vivos a la vez).
5. Todos los tiempos de telegrafía se reducen un 15%.

**Regla de diseño:** entre ataque y ataque hay una pausa de 1.2 s. El jugador necesita aire para respirar y para curarse.

---

## 9. Progresión y economía

### Brasa

| Fuente | Brasa |
|---|---|
| Hueco | 4 |
| Portador | 7 |
| Ascua | 3 |
| Jefe | 40 |

La brasa **no se pierde al morir**. Se gasta entre arenas.

### Mejoras (permanentes, entre arenas)

| Mejora | Efecto | Coste | Niveles máx. |
|---|---|---|---|
| Vigor | +20 vida máxima | 20 / 35 / 50 | 3 |
| Aliento | +15 stamina máxima | 15 / 25 / 40 | 3 |
| Filo | +10% daño | 25 / 40 / 60 | 3 |
| Vendaje | +1 cura por arena | 30 / 50 | 2 |
| Brasa viva | El parry cura 15 de vida | 45 | 1 |

**Lo que no hay:** árbol de habilidades, inventario, equipo, armas alternativas, niveles de personaje. Cinco mejoras y ya. Añadir más es trabajo de la versión 2.

### Persistencia

- MVP: `PlayerPrefs` (brasa total, mejoras compradas, arena desbloqueada).
- Versión 1: JSON en `Application.persistentDataPath` con guardado automático al terminar una arena.

---

## 10. Estructura de contenido

| Arena | Oleadas | Composición | Duración objetivo |
|---|---|---|---|
| 1 — Santuario | 2 | 3 Huecos / 4 Huecos | 3 min |
| 2 — Escalinata | 3 | Huecos + 1 Portador / 5 Huecos / 2 Huecos + 1 Portador | 4 min |
| 3 — Cripta | 3 | 3 Huecos + 2 Ascuas / 4 Huecos + 1 Portador / 5 Huecos + 2 Ascuas | 5 min |
| 4 — Cumbre | 1 + jefe | 4 Huecos + 2 Portadores + 2 Ascuas → Corona de Ceniza | 8 min |

**MVP (hito 4):** Arena 1 completa con Huecos. Nada más.

**Layout de arena:** círculo de 25 m de diámetro, suelo plano, 4 pilares rompibles visualmente (no funcionalmente) para dar referencia espacial. Sin plataformas, sin saltos, sin verticalidad. La verticalidad es la enemiga del primer proyecto.

---

## 11. Interfaz

### HUD (mínimo indispensable)

- Barra de vida (abajo izquierda).
- Barra de stamina (bajo la de vida, más fina).
- Brasa total (arriba derecha).
- Contador de oleada (`Oleada 2/3`, arriba centro).
- Indicador de lock-on (un rombo sobre el enemigo fijado).
- Contador de curas (iconos junto a la vida).

### Menús

- Principal: Jugar / Continuar / Opciones / Salir.
- Opciones: sensibilidad de cámara, volumen general, invertir eje Y.
- Derrota: Reintentar / Volver al menú.
- Entre arenas: tienda de mejoras.

Sin minimapa, sin brújula, sin diario. La arena es pequeña y se ve entera.

---

## 12. Arte y audio

### Arte (plan de sustitución progresiva)

| Fase | Personaje | Enemigos | Escenario |
|---|---|---|---|
| MVP | Cápsula + cubo | Cápsulas de colores | Plano + cubos |
| Versión 1 | Mixamo (humanoide) | Mixamo o packs | Kit modular gratuito |

- **Animaciones:** Mixamo (gratis). Rig **Humanoid** en Unity.
- **Clips mínimos del jugador:** idle, correr, esquivar, ataque ligero ×3, ataque fuerte, bloqueo, parry, recibir daño, muerte, curar. Total: ~12.
- **Clips mínimos del enemigo:** idle, correr, ataque, recibir daño, muerte. Total: 5.

### Audio

- Packs gratuitos (Kenney, Freesound).
- Mínimo: impacto, golpe recibido, pasos, muerte, *whoosh* de ataque, ambiente.
- La música puede llegar al final. El sonido de impacto, no.

### Estética

Ruinas oscuras, piedra gris azulada, y **un solo color saturado: naranja brasa**. Todo lo peligroso o importante es naranja. Esto reduce el trabajo de arte y hace legible el combate.

---

## 13. Fuera de alcance para la versión 1

Escribir esto es tan importante como el resto del documento.

- Historia con diálogos, NPCs o cinemáticas.
- Mundo abierto o niveles conectados.
- Salto y plataformas.
- Inventario, equipo, múltiples armas o magia.
- Multijugador de cualquier tipo.
- Guardado en la nube.
- Gamepad (se añade después del MVP si el resto funciona).
- Móvil, consolas, VR.
- Localización a otros idiomas (el juego sale en español, textos en un solo archivo).
- Logros, ranking, monetización.

Cada punto de esta lista es una idea buena. Ninguna entra antes de que la lista de hitos esté completa.

---

## 14. Riesgos

| Riesgo | Impacto | Mitigación |
|---|---|---|
| La cámara se siente mal y arrastra todo el proyecto | Alto | Se implementa en el hito 1, antes que el combate |
| Las animaciones de Mixamo no encajan con el *timing* | Medio | Los tiempos de daño van por *animation events*, no por código fijo |
| El combate no se siente bien | Alto | Hitstop y sacudida desde el primer golpe, no "para después" |
| Se añade contenido antes de pulir | Alto | Regla: no se empieza un hito sin cerrar el anterior |
| El usuario no puede probar con frecuencia | Medio | Sesiones cortas con criterios de aceptación explícitos por hito |
| Se pierde el proyecto o la escena se corrompe | Medio | Repositorio Git desde el día 1, `.gitignore` de Unity correcto |

---

## 15. Hitos

Cada hito tiene un **criterio de aceptación**: si no se cumple, no se avanza.

| # | Hito | Criterio de aceptación |
|---|---|---|
| M0 | Documento y repo | GDD aprobado, Git inicializado |
| M1 | Movimiento y cámara | La cápsula se mueve, corre y esquiva con cámara orbital. Sin animaciones, se siente bien. |
| M2 | Animación | Personaje con idle/correr/esquiva, sin patinar, transiciones limpias |
| M3 | Combate básico | Combo de 3, ataque fuerte, un muñeco de entrenamiento que recibe daño con hitstop |
| M4 | Enemigo y arena | Un Hueco te persigue, te ataca y muere. Oleada de 3. Victoria y derrota. |
| M5 | Progresión | Brasa, tienda entre arenas, mejoras persistentes al reabrir el juego |
| M6 | Contenido | 4 arenas, 3 enemigos, jefe con 2 fases |
| M7 | Pulido | Audio, menús, opciones, equilibrio de números, build jugable de principio a fin |

**Estimación realista:** M1–M4 es la mayor parte del trabajo técnico. M6 es sobre todo contenido y datos (tablas), no código nuevo.

---

## 16. Decisiones abiertas

Cada una tiene un valor por defecto. Si no dices lo contrario, se implementa el defecto.

| # | Decisión | Valor por defecto |
|---|---|---|
| 1 | Tema y estética | Ruinas oscuras + brasa naranja |
| 2 | ¿Curar con consumible o en checkpoint? | Consumible (2 por arena) |
| 3 | ¿Roguelite puro (pierdes mejoras al morir)? | No. Se conservan |
| 4 | ¿Saltar? | No |
| 5 | ¿Bloqueo y parry en la misma tecla? | Sí |
| 6 | ¿Gamepad desde el inicio? | No, post-MVP |
| 7 | ¿Idioma del código? | Identificadores en inglés, comentarios en español |
| 8 | ¿Sistema de input? | Capa `InputReader`, empezar con el Input System nuevo |
| 9 | ¿Física? | `CharacterController`, no Rigidbody |
| 10 | ¿NavMesh o steering propio? | NavMesh (`NavMeshAgent`) para enemigos |

---

## 17. Glosario

| Término | Significado |
|---|---|
| **Brasa** | Moneda y tema del juego |
| **Hueco / Portador / Ascua** | Los tres arquetipos de enemigo |
| **Poise** | Resistencia a ser aturdido |
| **Stagger** | Estado de aturdimiento tras romper el poise |
| **Hitstop** | Congelación breve del juego al impactar, para dar peso |
| **I-frames** | Fotogramas de invulnerabilidad |
| **Lock-on** | Cámara y personaje fijados a un enemigo |
| **Telegrafía** | Animación de anticipación antes de un ataque |
| **Input buffer** | Ventana que recuerda una pulsación reciente |
| **Vertical slice** | Versión mínima jugable que demuestra el juego completo |
