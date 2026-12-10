# Retro Platformer

Juego de plataformas 2D de estilo retro (pixel art de 16×16) hecho en **Unity 6000.3** (probado con la 6000.3.27f1; la 6000.3.20f1 también vale).
Es el juego de ejemplo de la práctica final de *Desarrollo y Validación de Software*: podéis usarlo en lugar de un juego vuestro para hacer las pruebas unitarias y de integración.

## Abrir el proyecto

1. Descomprimid el zip.
2. Unity Hub → **Add → Add project from disk** → la carpeta `RetroPlatformer` (la que contiene `Assets`).
3. Comprobad que en la columna **Editor Version** pone una 6000.3. La primera vez tarda un par de minutos.
4. Abrid la escena `Assets/Scenes/Level1` y pulsad Play.

## Cómo se juega

| Tecla | Acción |
|---|---|
| **A / D** o **← / →** | Andar |
| **Espacio** | Saltar (solo desde el suelo: no hay doble salto ni salto en el aire) |
| **Enter** | Partida nueva desde el nivel 1, con 3 vidas y 0 monedas (tras *Game Over* o al ganar) |

- Empiezas con **3 corazones** y **3 vidas**.
- Un **slime verde** quita 1 corazón al tocarlo; el **slime morado** (grande, solo en el nivel 2) quita 2. Si les **caes encima**, mueren y rebotas.
- Los **pinchos** quitan 1 corazón. Si te quedas encima, vuelven a hacer daño cuando se acaba la invulnerabilidad.
- Después de un golpe eres **invulnerable 1 segundo** (el personaje parpadea) y sales despedido hacia atrás.
- Caer a un **foso** te mata directamente.
- Al quedarte sin corazones (nunca puedes tener menos de 0) pierdes una vida y **vuelves a la salida del nivel** con los corazones llenos. Sin vidas: *Game Over*.
- Las **monedas** suman al contador (se conservan al pasar de nivel). Los **corazones** recuperan uno, sin pasar nunca de 3.
- La **bandera** termina el nivel. El nivel 1 lleva al nivel 2; el nivel 2 es el último.

## Escenas

Las dos están en **File → Build Profiles → Scene List**.

| Escena | Contenido |
|---|---|
| `Level1` | Fosos pequeños, 2 slimes, pinchos, plataformas fijas, un corazón y 17 monedas. |
| `Level2` | Lo anterior más **plataformas móviles** sobre fosos grandes y **slimes grandes**. 20 monedas. |

## Organización

```
Assets/
  Scenes/                 Level1, Level2
  Scripts/                todo el código del juego (ver tabla)
  Resources/Prefabs/      Player, Slime, BigSlime, Coin, Heart, Spikes, Goal,
                          Platform, MovingPlatform, KillZone
  Sprites/                pixel art (16 píxeles = 1 unidad)
  Tiles/                  tiles del terreno (Tilemap)
  Physics/                material sin fricción del jugador y los enemigos
  ProjectSetup/           configuración automática del proyecto (no borrar: ver más abajo)
```

Los prefabs están en una carpeta `Resources`, así que se pueden cargar desde código con `Resources.Load<GameObject>("Prefabs/Player")`.

### Scripts

| Script | Va en | Qué hace |
|---|---|---|
| `PlayerController` | Player | Lee el teclado, anda (6 u/s), salta (hasta unas 2,8 unidades de alto), rebota al pisar enemigos y sale despedido al recibir daño. Guarda su posición inicial (`SpawnPosition`). |
| `Health` | Player | Corazones (`MaxHealth`, `CurrentHealth`), `TakeDamage`, `Heal`, `Kill`, invulnerabilidad tras un golpe. Avisa con los eventos `Damaged`, `Healed` y `Died`. |
| `Enemy` | Slime, BigSlime | Patrulla a un lado y otro de donde empieza (`patrolDistance`), hace `damage` al tocar al jugador y muere si le caen encima. |
| `Spikes` | Spikes | Hace `damage` al jugador mientras lo toca. |
| `KillZone` | KillZone | Zona invisible bajo el nivel: mata al jugador (y borra los enemigos) que caen en ella. |
| `Coin` | Coin | Suma `value` monedas. |
| `HeartPickup` | Heart | Cura `amount` corazones. |
| `Goal` | Goal | Avisa al `GameManager` de que se ha completado el nivel. |
| `MovingPlatform` | MovingPlatform | Va y viene entre su posición inicial y `offset`. El jugador que está encima se mueve con ella. |
| `GameManager` | GameManager (uno por escena) | Monedas y vidas (`static`, para que se conserven entre niveles), morir y reaparecer, nivel completado, *Game Over*, reiniciar. |
| `HUD` | HUD (Canvas) | Dibuja corazones, monedas y vidas. |
| `CameraFollow` | Main Camera | Sigue al jugador sin salirse del nivel. |
| `SpriteAnimator` | Monedas, slimes, bandera... | Animación por fotogramas. |

### Capas y etiquetas

- Capa **`Ground`** (capa 6): el terreno (Tilemap) y las plataformas. El jugador solo puede saltar si tiene `Ground` debajo.
- Etiqueta **`Player`** en el jugador.

### Entrada

El proyecto usa el **Input Manager antiguo** (`Input.GetAxisRaw("Horizontal")`, `Input.GetButtonDown("Jump")`, `Input.GetButtonDown("Submit")`), configurado en *Project Settings → Player → Active Input Handling*.

### Configuración automática (`Assets/ProjectSetup`)

Un `.unitypackage` solo lleva lo que hay en `Assets`: **no lleva *Project Settings* ni la lista de paquetes**. Por eso el proyecto trae `Assets/ProjectSetup`, un script de editor que al abrir o importar el proyecto pone solo lo que el juego necesita: la capa `Ground`, las dos escenas en la *Scene List* y el Input Manager antiguo. Se puede lanzar a mano desde **Tools → Retro Platformer → Configurar proyecto**.

- **No borréis esa carpeta.**
- Si añadís **capas, etiquetas o escenas** propias (por ejemplo para los checkpoints), añadidlas también a las listas que hay al principio de `ProjectSetup.cs`. Si no, no existirán en el proyecto donde se importe vuestra entrega.

## Entregar como `.unitypackage`

1. En la ventana *Project*, clic derecho sobre **`Assets`** → **Export Package...**
2. Dejad todo marcado (sobre todo `Scripts`, vuestras carpetas de tests y `ProjectSetup`) y pulsad **Export**.
3. Para comprobarlo: cread un proyecto nuevo con la 6000.3, **Assets → Import Package → Custom Package...** con vuestro paquete y lanzad los tests en el *Test Runner*. Si ahí pasan, al profesor también.

## Ideas para ampliarlo

- **Checkpoints**: ahora, al morir, siempre se vuelve a la salida del nivel.
- Más enemigos (que disparen, que vuelen...), plataformas que se caen, interruptores, un menú...

El proyecto no incluye tests ni *assembly definitions*.
