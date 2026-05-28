# Singleton Design Pattern - Game Resource Manager

## Overview

This project demonstrates the **Singleton Design Pattern** in C# using a game-based resource management system.

The application simulates a simple game engine where textures/resources are loaded only once and shared across different game components such as:

* Player
* Enemy
* Game Settings

This avoids unnecessary duplication of resources and improves memory efficiency.

---

## Design Pattern Used

### Singleton Pattern

The `ResourceManager` class is implemented as a Singleton.

Only one instance of `ResourceManager` exists throughout the application.

### Why Singleton?

In real-world game development:

* textures should not load multiple times
* sounds should be shared
* configurations should remain centralized

Creating multiple resource managers would:

* waste memory
* increase loading time
* duplicate assets

Singleton solves this problem by ensuring a single shared object.

---

## Project Structure

```text
singletondesign
│
├── Program.cs
├── Player.cs
├── Enemy.cs
├── GameSettings.cs
├── ResourceManager.cs
├── singletondesign.csproj
```

---

## Technologies Used

* C#
* .NET
* Visual Studio
* Git
* GitHub

---

## Concepts Demonstrated

* Singleton Design Pattern
* Object-Oriented Programming
* Encapsulation
* Constructor Initialization
* Shared Resource Management
* Multiple Class Interaction
* Collections (`Dictionary`)
* Professional Multi-File Project Structure

---

## How It Works

1. `Program.cs` creates:

   * Player
   * Enemy
   * GameSettings

2. Each class requests access to `ResourceManager`

3. `ResourceManager` initializes only once

4. All classes share the same instance

---

## Sample Output

```text
Resource Manager Initialized
Game Textures Loaded
player texture: player.png
enemy texture: enemy.png
background texture: background.jpg
```

---

## Key Learning

This project demonstrates how Singleton can be used in realistic software architecture scenarios instead of simple textbook examples.

It resembles how actual game engines manage shared assets and resources efficiently.

---

## Author

Ayush
