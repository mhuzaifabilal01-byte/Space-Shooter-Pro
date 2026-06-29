# 🚀 Space Shooter Pro

A fast-paced, action-packed 2D space shooter game built with **Unity**. Battle through waves of enemies, collect power-ups, dodge asteroids, and survive as long as you can in the depths of space!

---

## 🎮 Demo Video

▶️ **[Watch the Demo on Google Drive](https://drive.google.com/file/d/1b8dV2216h2Xm8LLozW7uINSZsNW76eSI/view?usp=sharing)**

---

## 📖 About the Project

**Space Shooter Pro** is a complete 2D arcade-style space shooter developed in Unity. The player pilots a spaceship through an endless wave of enemy ships and asteroids, collecting power-ups to gain advantages like triple-shot, speed boosts, and shields. The game features a polished UI with a main menu, live score tracking, lives system, and a game-over screen.

This project was built as a comprehensive Unity learning exercise, covering core game development concepts such as object pooling, coroutines, prefab management, physics, and UI systems.

---

## ✨ Features

- 🛸 **Player Spaceship** – Smooth movement with horizontal wrapping, firing lasers with cooldown
- 👾 **Enemy AI** – Enemies spawn from the top, fly downward, and shoot back at the player
- ☄️ **Asteroids** – Rotating asteroids that explode into enemies when destroyed
- ⚡ **Power-Ups** – Triple-shot, speed boost, and shield collectibles
- 🛡️ **Shield System** – Visual shield with multiple-hit support
- 💥 **Explosions & Animations** – Animated explosion effects on enemy/player death
- 📊 **Score & Lives UI** – Real-time score display and lives counter using TextMesh Pro
- 🎮 **Main Menu & Game Over Screen** – Full scene management with restart and quit options
- 🌌 **Scrolling Space Background** – Seamless looping galaxy background for immersion

---

## 🗂️ Project Structure

```
Assets/
├── 2D Galaxy Assets/       # Space background and visual assets
├── Animation/              # Animation clips and controllers
├── Materials/              # Game object materials
├── Prefabs/                # Reusable game objects (Player, Enemy, Laser, Power-ups, etc.)
├── Scenes/                 # Game scenes (Main Menu, Game Scene)
├── Scripts/                # All C# gameplay scripts
│   ├── Player.cs           # Player movement, shooting, and power-up handling
│   ├── Enemy.cs            # Enemy AI behavior and shooting
│   ├── SpawnManager.cs     # Manages wave spawning of enemies and power-ups
│   ├── Laser.cs            # Laser projectile movement
│   ├── Astroid.cs          # Asteroid rotation and destruction logic
│   ├── Powerup.cs          # Power-up collection and type handling
│   ├── Explosion.cs        # Explosion animation destruction
│   ├── GameManager.cs      # Game state management (game over, etc.)
│   ├── UI_Manager.cs       # Score, lives, and game over UI updates
│   └── Main Menu/          # Main menu scripts
└── TextMesh Pro/           # TextMesh Pro assets for UI text
```

---

## 🛠️ Built With

- **Unity** (2D)
- **C#**
- **TextMesh Pro** – For crisp, scalable UI text
- **Unity Animator** – For explosion and player animation
- **Unity Physics 2D** – For collision detection

---

## 🚀 Getting Started

### Prerequisites
- Unity **2020.3 LTS** or later (recommended)
- Git

### Installation

1. **Clone the repository:**
   ```bash
   git clone https://github.com/mhuzaifabilal01-byte/Space-Shooter-Pro.git
   ```

2. **Open in Unity:**
   - Launch **Unity Hub**
   - Click **"Open"** and navigate to the cloned project folder
   - Let Unity import all assets

3. **Play the Game:**
   - Open the **Main Menu** scene from `Assets/Scenes/`
   - Press the **Play** button in Unity Editor

---

## 🎮 Controls

| Action        | Key              |
|---------------|------------------|
| Move Left     | `A` / `←`        |
| Move Right    | `D` / `→`        |
| Move Up       | `W` / `↑`        |
| Move Down     | `S` / `↓`        |
| Fire Laser    | `Space`          |

---

## 📸 Screenshots

> *Launch the game to see the full experience — featuring a dynamic scrolling space background, explosive combat, and a polished HUD!*

---

## 👤 Author

**Muhammad Huzaifa Bilal**
- GitHub: [@mhuzaifabilal01-byte](https://github.com/mhuzaifabilal01-byte)

---

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

---

> ⭐ If you enjoyed this project, please consider giving it a star on GitHub!
