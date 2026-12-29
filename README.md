# ❌⭕ Tic-Tac-Toe — C# Windows Forms

<p align="center">
  <img src="assets/preview.png" alt="Tic-Tac-Toe Windows Forms Preview" width="750"/>
</p>

A two-player **Tic-Tac-Toe** desktop game built with **C#** and **Windows Forms**, featuring custom grid rendering, win/draw detection, and centralized board reset logic.

---

## ✨ Features
- 🎮 **2-Player Turn System:** Alternating `X` and `O` turns with invalid-move alerts.
- 🏆 **Win & Draw Detection:** Highlights winning lines (`GreenYellow`), declares `Player1` / `Player2`, and handles `Draw` states when the board is full.
- ♻️ **Centralized Reset (`RestPicture`):** Resets `BackColor`, `Image`, and `Tag` from a single helper method on restart.
- 🎨 **Custom Grid Drawing:** Draws the board lines using `Graphics.DrawLine` inside `Paint`.

---

## 🛠️ Tech Stack
- **C#** (.NET / Windows Forms)
- **Visual Studio**

---

## 🧠 What I Learned & Refactored
- Refactored repeated restart assignments into a single `RestPicture(PictureBox pb)` helper method.
- Added `IsBoardFull()` to handle draw conditions accurately after checking all win lines.

---

<p align="center">
  Made with patience by <b>Dev</b> 🖤☕
</p>
