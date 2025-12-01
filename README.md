
# 📦 Trunk Master: The Hypercasual Packing Puzzle

## 🏷️ Project Status

**Status:** Functionally Complete (V1.0 Core Mechanics)
**Built With:** Unity Engine 2022.3 LTS (or later)

-----

## 📋 Table of Contents

1.  [🎯 Game Overview](https://www.google.com/search?q=%23%F0%9F%8E%AF-game-overview)
2.  [💻 Technical Architecture & Features](https://www.google.com/search?q=%23%F0%9F%92%BB-technical-architecture--features)
3.  [🗺️ Level Design & Progression](https://www.google.com/search?q=%23%EF%B8%8F-level-design--progression)
4.  [▶️ Setup and Running](https://www.google.com/search?q=%23%E2%96%B6%EF%B8%8F-setup-and-running)
5.  [📜 License](https://www.google.com/search?q=%23-license)

-----

## 🎯 Game Overview

**Trunk Master** is a vibrant, mobile-first puzzle game in the style of "Block Jam" and "Tile Master" genres. The player’s main goal is to clear a congested car trunk space by clicking and matching colored suitcases. The core challenge lies in the **Layer Blocking** mechanic, which forces strategic planning.

### Core Mechanics

  * **Match-3 Clear:** Three or more items of the same color, when docked, are immediately destroyed, clearing space.
  * **Layer Blocking:** Higher-level items physically **occlude** (block) lower-level items based on **Sorting Order**, making them unclickable until the top item is removed.

-----

## 💻 Technical Architecture & Features

The project utilizes a robust manager system to ensure data persistence and stability across multiple scenes.

### Data Persistence & Economy (Singleton)

  * **Global Manager:** Uses the **Singleton** pattern (`DontDestroyOnLoad`) in `GameManager.cs` to ensure player data (Coins, Hearts, Unlocked Levels) persists across all scenes.
  * **Offline Regeneration:** Implements a realistic **Heart Regeneration** system that tracks time passed while the application is closed.
  * **Storage:** All player data is managed via `PlayerPrefs`.

### Polish & Game Feel (Juice)

  * **Non-Linear Movement:** All item movement (Position, Scale, Rotation) is handled by **Lerp (Tweening)** for a smooth, "bubbly" feel, avoiding robotic movements.
  * **VFX & SFX:** Integrated **Particle System** (VFX) and dedicated sound effects (SFX) for match completion, button clicks, and level transitions.

-----

## 🗺️ Level Design & Progression

The difficulty is structured to guide the player from basic interaction to complex strategic planning.

| Level Range | Objective / Concept Introduced | Challenge Type |
| :--- | :--- | :--- |
| **L01 - L03** | **Core Tutorial & Blocking.** Teaches basic click-to-dock and the need to clear top items first. | Foundational |
| **L04 - L07** | **Planning & Constraints.** Introduces complex color mixing and tight movement limits (`Move Limit`). | Intermediate |
| **L08 +** | **Strategic Veracity.** Focuses on high-stack puzzles, limited time, and optimal sequence planning. | Advanced / Strategic |

-----
<img width="371" height="767" alt="Screenshot 2025-12-01 155839" src="https://github.com/user-attachments/assets/8f3f4dbc-2110-47f0-a58d-e27ab98b373b" />

<img width="387" height="773" alt="Screenshot 2025-12-01 154607" src="https://github.com/user-attachments/assets/f31a88bf-4b30-4abf-bceb-50b564aca586" />

<img width="379" height="769" alt="Screenshot 2025-12-01 154620" src="https://github.com/user-attachments/assets/f7ab45ff-2825-4dd9-abdc-f66f41f7a2e3" />

<img width="316" height="615" alt="Screenshot 2025-12-01 154814" src="https://github.com/user-attachments/assets/3a8eae84-f852-4522-984f-a89bb9940e04" />

## ▶️ Setup and Running

1.  Clone this repository.
2.  Open the project in **Unity 2022.3 LTS** (or later).
3.  Ensure **Android Build Support** is installed via Unity Hub.
4.  Verify that all 5 scenes (`MainMenu`, `GameScene`, etc.) are added to `File > Build Settings`.
5.  Run the **MainMenu** scene (Index 0).

-----

## 📜 Contact & License

**Developer:** Metin Özel
**Project Status:** Active Development

This project is open-source under the MIT License.
