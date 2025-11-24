🎮 Day 04 – 2D Platformer (Unity 2D)

This project is part of my 10 Days – 10 Games Challenge, where I build a complete game every day to improve my Unity, C#, and game-development workflow.
Day 04 is a classic 2D Platformer built in Unity, featuring movement, jumping, collectibles, enemies, finish zones, UI, and polished gameplay systems.

🕹️ Gameplay Overview

Run, jump, dodge enemies, and collect all pickups to unlock the finish area.
Reach the Finish Zone while avoiding enemies and hazards to complete the level.

✨ Features
✔ Player Controller

Smooth horizontal movement

Variable-height jumping

Better jumping physics

Ground detection with LayerMask

Falling animation & jump animation

Sprite flipping for movement direction

✔ Collectibles

Animated coins

Pickup sound & collection logic

UI updates for collected items

Finish zone only activates when all collectibles are collected

✔ Enemies

Moving enemy patrol logic

Player hit logic (slows you down or knocks you back)

Hit cooldown system

Hit animation trigger

✔ Level Finish

Finish zone unlock animation

Player must collect all pickups

End screen panel with level-complete UI

✔ UI

In-game score for collectibles

End panel

Clean mobile-friendly layout

✔ Polish

Multiple animations (idle, run, jump, fall, hit)

Parallax-friendly level layout

Clear level flow and easy-to-extend structure

🎮 Controls
Action	Input
Move	A / D or Left / Right Arrow Keys
Jump	Space

📦 Project Structure
Assets/
 ├── Animations
 ├── Prefabs
 ├── Scripts
 │    ├── PlayerController.cs
 │    ├── Collectible.cs
 │    ├── Enemy.cs
 │    ├── FinishZone.cs
 │    └── UIManager.cs
 ├── Scenes
 └── Sprites



📝 Development Notes

This game was created following a structured approach:

Player movement → Jump physics → Animation integration

Collectibles system → Enemy patrol + hit logic

Level design → Finish mechanics → UI polish


🛠️ Build & Play

Play the game on Itch.io:
🔗 https://momoshomo.itch.io/day-04-2d-platformer


🚀 Part of the 10 Days – 10 Games Challenge

Check out the other days here:
🔗 https://github.com/yogesh4547
