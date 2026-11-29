Turn-Based Strategy — Unity

A Unity turn-based strategy game developed following the course
Unity Turn-Based Strategy Game: Intermediate C# Coding by Code Monkey.

The project serves as a structured study of intermediate Unity and C# patterns applied to a grid-based tactical game.

📋 About


<img width="800" height="423" alt="TurnBasedStrategyGif" src="https://github.com/user-attachments/assets/e35decb5-4097-4d47-b0b5-bec3e7d3a928" />



This project implements a turn-based tactical game where units move across a grid and engage in combat. The codebase emphasizes clean architecture using the Action System pattern, event-driven communication, and grid-based spatial logic.

✅ Current Progress

🗂️ Grid System
Logical grid representation with GridSystem<TGridObject>
World-to-grid and grid-to-world coordinate conversion
Visual debug overlay for grid cells

🚶 Unit Movement
Units snap and move between valid grid positions
MoveAction implemented as the first entry in the Action System
Input detection for cell selection via raycasting
Movement range validation (walkable cells only)
Walk animation integrated with movement logic

🗺️ Roadmap — Upcoming Course Steps

#	Feature	Status

1	 Unit Movement	✅ Done

2 Movement Animation ✅ Done

4	Action System (base architecture)	🔄 In progress

5	Spin Action (second action example)	⏳ Pending

6	Enemy Units & AI	⏳ Pending

5	Turn System	⏳ Pending

7	Shoot Action & Combat	⏳ Pending

8	A* Pathfinding	⏳ Pending

9	Destructible objects	⏳ Pending

10	Grenade & Sword Actions	⏳ Pending

11	Animations & VFX	⏳ Pending

12	UI / HUD	⏳ Pending

13	Camera system (Cinemachine)	⏳ Pending

14	Audio	⏳ Pending

15	Level polish & final build	⏳ Pending


🛠️ Tech Stack

Tool	Description
Engine	Unity 2022.3 LTS (C#)
Rendering	Universal Render Pipeline (URP)
Camera	Cinemachine
Patterns	Action System, Event-driven (C# events), Generic Grid
Pathfinding	A* (planned)
