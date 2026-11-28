Turn-Based Strategy — Unity

A Unity turn-based strategy game developed following the course
Unity Turn-Based Strategy Game: Intermediate C# Coding by Code Monkey.

The project serves as a structured study of intermediate Unity and C# patterns applied to a grid-based tactical game.

📋 About


<img width="800" height="450" alt="Moving" src="https://github.com/user-attachments/assets/0b8ffc9b-3a56-4c72-a533-10e2d4def274" />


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
1	Grid System & Unit Movement	✅ Done
2	Action System (base architecture)	🔄 In progress
3	Spin Action (second action example)	⏳ Pending
4	Enemy Units & AI	⏳ Pending
5	Turn System	⏳ Pending
6	Shoot Action & Combat	⏳ Pending
7	A* Pathfinding	⏳ Pending
8	Destructible objects	⏳ Pending
9	Grenade & Sword Actions	⏳ Pending
10	Animations & VFX	⏳ Pending
11	UI / HUD	⏳ Pending
12	Camera system (Cinemachine)	⏳ Pending
13	Audio	⏳ Pending
14	Level polish & final build	⏳ Pending

🛠️ Tech Stack

Tool	Description
Engine	Unity 2022.3 LTS (C#)
Rendering	Universal Render Pipeline (URP)
Camera	Cinemachine
Patterns	Action System, Event-driven (C# events), Generic Grid
Pathfinding	A* (planned)
