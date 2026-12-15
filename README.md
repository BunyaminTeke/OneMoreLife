# One More Life

**Dodge. Collect. Survive.**

One More Life is a 3D isometric survival arcade game built with Unity and C#. Dodge enemies crossing a square arena, collect energy before it expires, and earn extra lives to extend your run. The longer you survive, the more intense the game becomes.

**Unity 6 • C# • URP • Windows • v1.0.0**

![One More Life gameplay](docs/screenshots/gameplay.webp)

## Play the game

[Download the Windows build — GitHub Releases](https://github.com/BunyaminTeke/OneMoreLife/releases)

1. Download the ZIP archive from the release.
2. Extract the entire archive into a folder.
3. Run the game executable inside the extracted folder. Keep the accompanying Unity data files with it.

| Control | Action |
| --- | --- |
| WASD / Arrow keys | Move relative to the camera |
| Left mouse button | Interact with menu buttons |

## Gameplay

- **Survive:** avoid incoming enemies and earn score over time.
- **Collect:** pick up yellow collectibles for bonus score and extra-life energy. Each collectible has a visible lifetime bar and disappears when it expires.
- **Earn another chance:** fill the energy bar to gain an extra life; store up to three extra lives.
- **Revive:** if an extra life is available, the arena is cleared, the player resumes at the same location after a short recovery period, and score and survival time are retained.
- **Adapt:** enemy spawn intervals decrease as the run progresses. A revive temporarily reduces the difficulty without restarting the entire run.
- **Game over:** when the player collides with an enemy without an extra life, the final score and survival time are displayed.

| Main menu | Revival countdown | Game over |
| :---: | :---: | :---: |
| <img src="docs/screenshots/main-menu.webp" width="280" alt="Main menu"> | <img src="docs/screenshots/revive.webp" width="280" alt="Revival countdown"> | <img src="docs/screenshots/game-over.webp" width="280" alt="Game over"> |

## Technical highlight — procedural enemy trajectories

Instead of spawning enemies at a fixed set of points or making them chase the player, the game constructs randomized straight-line trajectories using probability and vector geometry.

The process has four steps: sample a point on a surrounding circle, sample a Gaussian target, validate the heading, and validate the path's distance from the arena center. The target determines a direction; enemies continue along that direction rather than stopping at the target.

### 1. Uniform circular spawning

Spawn angles are sampled uniformly over a full revolution, giving equal-length arcs the same probability of being selected.

$$
\theta \sim U(0,2\pi),\qquad S=(R\cos\theta,\ R\sin\theta)
$$

The spawn radius is smaller than the enemy destruction radius by a configurable margin. Coordinates shown here are on the XZ plane.

![Circular spawn distribution](docs/diagrams/circular-spawn.png)

### 2. Gaussian targets using the Box–Muller transform

Target positions are sampled from a two-dimensional normal distribution centered on the arena. Two uniform random values are transformed into normally distributed coordinates:

$$
r=\sqrt{-2\ln u_1},\qquad \phi=2\pi u_2
$$

$$
T_x=\sigma r\cos\phi,\qquad T_z=\sigma r\sin\phi
$$

Here, $u_1>0$ prevents an undefined logarithm. The standard deviation $\sigma$ controls how far candidate targets spread from the center. Increasing it creates a wider distribution; decreasing it concentrates targets closer to the center.

![Gaussian target distribution](docs/diagrams/gaussian-targets.png)

### 3. Dot product — validate the direction

For spawn position $S$ and candidate target $T$, define the center vector $c=-S$ and the normalized travel direction $d=(T-S)/\|T-S\|$, ignoring the Y component.

The dot product checks whether an enemy initially moves toward the arena center:

$$
c\cdot d>0
$$

Zero or negative values indicate a tangential or outward direction, so those candidates are rejected.

![Dot product direction validation](docs/diagrams/dot-product-filter.png)

### 4. Cross product — validate the trajectory

With a normalized movement direction, the magnitude of the cross product gives the perpendicular distance from the arena center to the infinite path line.

$$
h=\|c\times d\|
$$

Combining both tests ensures that the forward path enters the configured circular region around the arena center.

![Cross product distance validation](docs/diagrams/cross-product-filter.png)

The core validation method combines these two geometric conditions:

```csharp
private bool IsValidPath(Vector3 spawnPosition, Vector3 targetPosition)
{
    Vector3 centerDirection = -spawnPosition;
    Vector3 moveDirection = targetPosition - spawnPosition;

    centerDirection.y = 0f;
    moveDirection.y = 0f;
    moveDirection.Normalize();

    float dot = Vector3.Dot(centerDirection, moveDirection);
    float distance = Vector3.Cross(centerDirection, moveDirection).magnitude;

    return dot > 0f && distance < validPathRadius;
}
```

If a candidate is invalid, the spawner samples another target. A bounded number of attempts prevents an unbounded search; if none succeed, the center is used as a fallback.

> The diagrams illustrate the algorithm using example parameters and simulated samples, not recorded gameplay statistics or guaranteed final Inspector values. The accepted paths are filtered, so their distribution is not an unrestricted Gaussian.

## Gameplay systems and architecture

The project separates gameplay responsibilities into MonoBehaviour components and uses C# events for communication between systems.

| Component | Responsibility |
| --- | --- |
| `PlayerMovements` | Camera-relative input, normalized movement and arena bounds using Rigidbody.MovePosition |
| `PlayerLife` | Collision-based death, energy accumulation, extra lives and revival |
| `EnemySpawner` | Procedural spawn positions, target sampling, path validation and difficulty progression |
| `EnemyMovements` | Straight-line movement and distance-based removal |
| `CollectibleSpawner` | Timed spawning, minimum player distance and active collectible tracking |
| `Collectible` / `CollectibleUI` | Collection events, expiration and world-space lifetime bars |
| `GameManager` | Game state, survival time, score, revive coroutine and game-over flow |
| UI and audio controllers | HUD, menus, feedback, music and sound effects |

### Implementation concepts

- Prefabs, runtime instantiation and object destruction
- Unity physics triggers and camera-relative vectors
- Encapsulation, separation of concerns and event-driven communication with `Action`
- Coroutines for revival and timed game-state transitions
- Lists of active runtime objects and event-based cleanup
- Procedural generation using trigonometry, probability, dot products and cross products
- Difficulty balancing through iterative playtesting
- Orthographic camera, Unity UI, TextMeshPro and audio feedback

## Run from source

1. Clone this repository.
2. In Unity Hub, add the project folder containing `Assets`, `Packages` and `ProjectSettings`.
3. Open it with the Unity version recorded in `ProjectSettings/ProjectVersion.txt`.
4. Open the main menu scene and press Play.

## Development

This project was created as a practical game programming exercise, with a focus on translating mathematical concepts into gameplay, structuring independent systems, and completing the full development cycle from a prototype to a playable build.

Built by **Bünyamin Teke**.

## Third-party assets

Third-party audio and other assets remain subject to their respective licenses. Review the original asset terms before reusing or redistributing them separately from the game.
