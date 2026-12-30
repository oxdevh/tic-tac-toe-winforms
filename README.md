# ❌⭕ Tic-Tac-Toe — C# Windows Forms

<p align="center">
  <img src="assets/preview.png" alt="Tic-Tac-Toe Windows Forms Preview" width="750"/>
</p>

A two-player **Tic-Tac-Toe** desktop game built with **C#** and **Windows Forms**, featuring rounded custom grid rendering, centralized event handling, win/draw detection, and single-source-of-truth board reset logic.

---

## ✨ Features
- 🎮 **2-Player Turn System:** Alternating `X` and `O` turns with invalid-move alerts.
- 🖱️ **Unified Input Handling:** All 9 `PictureBox` click events share a single `pictureBox_Click` handler delegating to `ChangeImage(PictureBox)`.
- 🏆 **Win & Draw Detection:** Highlights winning lines (`GreenYellow`), declares `Player1` / `Player2`, and handles `Draw` states when the board is full.
- ♻️ **Centralized Reset (`RestPicture`):** Resets `BackColor`, `Image`, and `Tag` from a single helper method on restart.
- 🎨 **Custom Grid Drawing:** Draws the board lines using `Graphics.DrawLine` inside `Paint` with rounded `LineCap.Round` caps.

---

## 🛠️ Tech Stack
- **C#** (.NET / Windows Forms)
- **Visual Studio**

---

## 🧠 Architecture & Refactoring Notes
- Merged 9 redundant click handlers into `pictureBox_Click(object sender, EventArgs e)` using `sender` casting.
- Centralized tile placement, validation, turn switching, and win checks inside `ChangeImage(PictureBox pb)`.
- Refactored repeated restart assignments into a single `RestPicture(PictureBox pb)` helper method.
- Added `IsBoardFull()` to handle draw conditions accurately after checking all win lines.
- Upgraded `Paint` rendering with `LineCap.Round` for smoother grid intersections and removed commented-out legacy handlers in favor of Git history.

---

<p align="center">
  Made with patience by <b>Dev</b> 🖤☕
</p>
