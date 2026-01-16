# GAME DESIGN DOCUMENT
## Project: Delivery: Lost Pages

---

## 1. High Concept

**Delivery: Lost Pages** is a minimalist 3D endless runner where the player controls a delivery truck driving through a curved, collapsing world. The truck has lost its delivery pages, scattered across the road. The goal is to collect as many pages as possible before crashing.

The vehicle constantly moves forward while the player steers left and right with smooth, continuous input. The world visually bends like a small planet, reinforcing the feeling of being lost yet endlessly moving forward.

---

## 2. Core Pillars

1. **Simple Controls, Strong Feel**
   - Always moving forward
   - Only horizontal control
   - Smooth, analog steering

2. **Minimalist 3D Presentation**
   - Simple geometry
   - Few materials
   - Lighting and shaders carry the mood

3. **Endless & Performant**
   - Full object pooling
   - No runtime instantiation
   - Deterministic spawning

4. **Theme Through Mechanics**
   - Pages represent progress
   - Loss ends the run
   - Collected pages are summarized on game over

---

## 3. Target Platforms

- PC (Keyboard + Mouse)
- Mobile (Touch / Swipe)

Unified input logic across platforms.

---

## 4. Player Vehicle

### Representation

- **Visual**: 3D delivery truck model
- **Physics**: Invisible sphere collider
  - The truck mesh has no colliders
  - The sphere handles all collisions and triggers

### Movement Rules

- Constant forward movement on the Z axis
- Smooth horizontal movement on the X axis
- No jumping
- No vertical movement
- No lane system

Forward speed may gradually increase over time.

---

## 5. Controls

### PC

- Keyboard:
  - A / Arrow Left → Move left
  - D / Arrow Right → Move right

- Mouse:
  - Click and drag left/right
  - Continuous movement while dragging

### Mobile

- Touch swipe left/right
- If finger remains on screen, movement continues in that direction
- Movement stops when the finger is released

Input is continuous and analog, not discrete.

---

## 6. Camera

- Third-person chase camera
- Positioned slightly above and behind the truck
- Fixed rotation

Camera frustum is used to:
- Detect objects that passed behind the camera
- Recycle pooled objects

---

## 7. World Design

### Road Structure

- Rectangular road platform
- Endless forward extension
- Modular road segments

### Curved World Illusion

- Visual-only curvature
- Implemented via shader world-position offset
- The road visually bends downward in the distance
- No actual physics curvature

---

## 8. Game Objects

### 8.1 Collectibles – Pages

- Simple mesh or quad
- Slight hover or rotation animation
- Trigger-based pickup

Purpose:
- Increase score
- Displayed on game over screen

---

### 8.2 Obstacles

- Simple readable shapes (crates, barriers, debris)
- Collision results in game over
- Spawned from object pool

Rules:
- Never block the entire road width
- Always leave a valid path

---

### 8.3 Road Segments

- Modular segments
- Spawned ahead of the player
- Recycled after passing behind the camera

---

## 9. Spawning System

### General Rules

- Fully pooled
- No Instantiate during gameplay
- Spawning based on distance traveled

### Spawn Types

1. Road segments
2. Pages
3. Obstacles

### Spawn Constraints

- Random horizontal placement within bounds
- Minimum distance between obstacles
- Fair and readable layouts

---

## 10. Object Pooling

- Central pool service
- Separate pools for:
  - Road segments
  - Pages
  - Obstacles

Objects return to pool when:
- They exit the camera frustum behind the camera
- Or pass a defined Z threshold

---

## 11. Game Loop

### Start

- Reset score
- Reset speed
- Spawn initial road and objects
- Enable movement

### Gameplay

- Player drives forward endlessly
- Avoids obstacles
- Collects pages

### Game Over

Triggered by collision with an obstacle.

### End Screen

- Pages collected
- Restart option

---

## 12. UI

- In-game page counter
- Game over screen with results

Minimal UI only.

---

## 13. Audio (Optional)

- Engine loop
- Page pickup sound
- Collision sound

Low priority polish.

---

## 14. Technical Architecture (High-Level)

Core systems:
- GameEntryPoint
- Input Service
- Player Movement Controller
- Spawn Manager
- Pool Service
- Game State Controller
- Camera Frustum Checker

Principles:
- Single responsibility per component
- Logic separated from visuals
- No hard coupling between systems

---

## 15. Art & Asset Strategy

- Simple primitives
- Flat colors
- Minimal textures
- Lighting and shader effects

---

## 16. Scope Control

### Must Have

- Endless movement
- Smooth steering
- Page pickups
- Obstacles
- Pooling
- Game over screen

### Nice to Have

- Speed increase
- Visual polish
- Camera effects
- Sound

### Out of Scope

- Story text
- Meta progression
- Shops or upgrades
- Multiplayer

---

## 17. Team Responsibilities

### Developer 1

- Architecture
- Input system
- Movement
- Pooling
- Spawning logic

### Developer 2

- Simple models
- Road segments
- Obstacles
- Page visuals
- Wheel animation
