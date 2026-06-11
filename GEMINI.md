# Project Overview: Unity 3D Game

This is a Unity 3D game project, likely a simple runner or avoidance game. The player controls a vehicle (BMW X5 model included in assets) moving along a track, avoiding obstacles to reach the end.

## Technologies and Tools
- **Engine:** Unity 5.4.0f3
- **Language:** C#
- **Physics:** Rigidbody-based movement
- **UI:** Unity UI (Legacy Text component)

## Project Structure
- `Build/game/Assets/`: Main game assets including models, materials, and scripts.
  - `Script/`: Contains the C# logic for movement, collisions, and game management.
  - `Materials/`: Visual materials for game objects.
  - `level1.unity`: The primary game scene.
- `Build/game/ProjectSettings/`: Unity project configuration files.
- `Report/`: Contains project documentation (`Report Title.docx`, `Report Title.pdf`).

## Key Scripts
- **PlayerMovement.cs:** Handles automatic forward force and lateral movement using 'A' and 'D' keys.
- **PlayerCollision.cs:** Detects collisions with objects tagged as "Obstacle". Disables movement and triggers game over on collision.
- **GameManager.cs:** Manages the game state, including restarting the level after a delay and handling level completion UI.
- **Score.cs:** Updates the UI Text component with the player's progress (Z-position).
- **FollowPlayer.cs:** (Inferred) Smoothly follows the player's transform with the camera.

## Building and Running
1. **Prerequisites:** Install Unity Version 5.4.0f3 (or a compatible newer version, though some migration might be required).
2. **Open Project:** Open the `Build/game` directory as a Unity project.
3. **Load Scene:** Open `Assets/level1.unity`.
4. **Play:** Press the "Play" button in the Unity Editor to run the game.

## Development Conventions
- **Physics:** Use `FixedUpdate` for all Rigidbody manipulations to ensure consistent physics behavior.
- **Tags:** Obstacles must be tagged with "Obstacle" for collision detection to work.
- **UI:** The game expects a UI Canvas with a Text component for the score and a "CompleteLevel" UI panel.
- **Movement:** Lateral movement uses `ForceMode.VelocityChange` for responsive control.

## TODO / Next Steps
- [ ] Migrate to a newer Unity version if modern features are needed.
- [ ] Implement additional levels and a main menu.
- [ ] Add sound effects and background music.
