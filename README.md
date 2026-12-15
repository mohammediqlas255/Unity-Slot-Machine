# Unity 2D Slot Machine Game

A playable 3-reel slot machine game built in **Unity (C#)** featuring smooth reel deceleration physics, fair RNG outcomes, preset bet controls, Wild symbol substitutions, and a browser-ready WebGL build.

---

## 🎮 Game Overview
* **Objective:** Match 3 symbols across the center payline to win credits based on each symbol's payout multiplier.
* **Controls:**
  * **`Bet 10` / `Bet 50` / `Bet 100` Buttons:** Select your wager per spin.
  * **`SPIN` Button:** Deducts the active bet and spins all three reels with staggered stop timings.
  * **`Exit` Button:** Ends the active session cleanly.
* **Core Mechanics:**
  * **Fair RNG:** Final reel outcomes are determined randomly at the start of each spin using `UnityEngine.Random.Range`.
  * **Smooth Reel Animation:** Coroutine-driven downward scrolling inside a `RectMask2D` viewport with `Mathf.SmoothStep` overshoot easing when snapping into the final symbol.

---

## ✨ Bonus Features
* **Wild Symbol Substitution:** Includes a special **Wild** symbol (`isWild = true`) that substitutes for any standard symbol to complete a winning 3-of-a-kind combination.
* **Preset Bet Controls & Input Locking:** Prevents invalid bets exceeding available credits and locks the Spin button mid-round to avoid duplicate deductions.

---

## 🧠 Thought Process & OOP Architecture
To keep the codebase modular, scalable, and easy to maintain, responsibilities are separated across four clean classes inside `Assets/Scripts/`:
* **`SymbolData` (`ScriptableObject`):** Decouples symbol configuration (name, sprite icon, payout multiplier, and Wild flag) from game logic so new symbols can be added without modifying scripts.
* **`ReelController` (`MonoBehaviour`):** Encapsulates single-reel scrolling, boundary wrapping, and smooth ease-out landing alignment.
* **`SlotMachineManager` (`MonoBehaviour`):** Acts as the central game state machine—managing economy, RNG outcome generation, staggered reel coroutines, and Wild-aware payout evaluation.
* **`UIManager` (`MonoBehaviour`):** Handles all TextMeshPro HUD updates and button interactivity states independently of core game math.

---

## 🌐 Instructions to Run the WebGL Build
The compiled WebGL build is located in **`/Build/WebGL`**. Because modern browsers block local `file://` WebAssembly requests due to CORS security rules, run it via a lightweight local HTTP server:

### Option 1: Using VS Code Live Server
1. Open the repository folder in **Visual Studio Code**.
2. Right-click **`Build/WebGL/index.html`** and select **Open with Live Server**.

### Option 2: Using Python
1. Open a terminal inside the **`Build/WebGL`** directory.
2. Run:
   ```bash
   python -m http.server 8000
   ```
3. Open your browser and navigate to **`http://localhost:8000`**.
4.