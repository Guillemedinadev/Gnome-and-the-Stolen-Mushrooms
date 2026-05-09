# Gnome and the Stolen Mushrooms

---

**An isometric 3D platformer where a brave gnome embarks on a journey to recover his stolen mushrooms.**

---

## Phase 1 - Core Foundation

### System implemented

- Rigidbody-based player movement system
- Smooth isometric camera follow system
- Input system integration (Unity New Input System)

![Gameplay Phase 1](Gif/Phase1_Gnome.gif)
> Note: GIF format is used for compatibility and fast preview in GitHub README. Some visual fidelity may be reduced due to compression.
---

## Phase 2 - Platforming core system

### Character Controller Movement System

The original Rigidbody-based movement system was replaced with a CharacterController architecture to achieve:

- more precise platforming,
- tighter movement response,
- manual control over gravity and jumps,
- easier game feel iteration.

Current movement features include:

- acceleration smoothing,
- directional rotation,
- custom gravity,
- coyote time,
- jump buffering,
- double jump support.

---

![Gameplay Phase 2](Gif/Phase2_Gnome.gif)
> Note: GIF format is used for compatibility and fast preview in GitHub README. Some visual fidelity may be reduced due to compression.
---

## Technical Challenges

### Floaty jump behaviour

The initial jump implementation felt too floaty during descent.

Solution:

- implemented a fall gravity multiplier,
- increasing downward acceleration while airborne.

Result:

- faster landing response,
- improved jump readability,
- tighter platforming feel.

---

## Controls

- WASD / Arrow keys / Gamepad(left joystick) &rarr; Move
- Camera follows the player automatically
- Space key / South Button &rarr; Jump

---

## Next step

Phase 3: (in progress)

- Moving PLatforms System
- Die(Fall)/Respawn
- Checkpoint
- Interaction Objects

---

## License

All rights reserved.

This repository is publicly visible for educational and portfolio purposes only.
