# Game Over Screen - Quick Setup Checklist

## ✅ What We've Created For You

### 1. **MenuActions.cs** (Assets/Scripts/Utility/)
- `RestartGame()` - Restarts current level
- `GoToMainMenu()` - Goes to main menu
- `QuitGame()` - Exits application
- `ResumeGame()` - Resumes from pause

### 2. **GameManager.cs** (Already Updated)
- Automatically calls `GameOver()` when player dies
- Pauses time and shows game over screen
- Handles score/lives management

### 3. **Health.cs** (Already Set Up)
- Triggers `GameOver()` when lives reach 0
- Respawns player if lives > 0

---

## 🎮 Complete Setup Instructions

### Step 1: Create Game Over UI Page
1. Open your game scene
2. Create a new **Canvas → Panel** (or duplicate existing UI)
3. Name it **"GameOverPanel"**
4. Add these children:
   ```
   GameOverPanel
   ├── TitleText ("GAME OVER")
   ├── ScoreText (optional)
   ├── RestartButton
   └── MainMenuButton
   ```

### Step 2: Register with UIManager
1. Select **UIManager** in scene
2. Find **Pages** list in Inspector
3. Drag **GameOverPanel** into the list
4. **Note the index** (e.g., if it's 3rd item, index = 2)

### Step 3: Configure GameManager
1. Select **GameManager** in scene
2. Set **Game Over Page Index** = the index from Step 2
3. (Optional) Assign **Game Over Effect** prefab

### Step 4: Setup MenuActions
1. Create **Empty GameObject**, name it "MenuManager"
2. Drag **MenuActions.cs** onto it

### Step 5: Connect Restart Button
1. Select **RestartButton** in scene
2. In Inspector → **Button** component
3. **On Click ()** → Click **+**
4. Drag **MenuManager** into object field
5. Dropdown → **MenuActions → RestartGame()**

### Step 6: Connect Main Menu Button
1. Repeat Step 5 for **MainMenuButton**
2. Select **MenuActions → GoToMainMenu()** instead
3. ⚠️ **Update scene name** in MenuActions.cs if needed

### Step 7: Configure Player Health
1. Select **Player** GameObject
2. In **Health** component:
   - **Use Lives**: ✅ `true`
   - **Current Lives**: `3`
   - **Respawn Wait Time**: `3`

---

## 🧪 Testing Flow

```
1. Play Game
   ↓
2. Take Damage until Health = 0
   ↓
3. ✅ Player respawns (lives decrease)
   ↓
4. Take Damage again until Lives = 0
   ↓
5. ✅ Game Over Screen appears
   ✅ Time is paused
   ✅ Buttons work
   ↓
6. Click Restart
   ↓
7. ✅ Scene reloads
   ✅ Game resumes
```

---

## 📝 Summary Table

| Action | Trigger | Result |
|--------|---------|--------|
| Player takes damage | Enemy hits | Health decreases |
| Health reaches 0 | TakeDamage() | Lives decrease |
| Lives > 0 | RespawnCheck() | Player respawns |
| Lives = 0 | Die() called | GameOver() called |
| GameOver() | Health.Die() | Game stops, screen shown |
| Restart clicked | Button click | Scene reloads |
| Main Menu clicked | Button click | Main menu loads |

---

## ⚠️ Common Issues & Fixes

### "Game Over screen doesn't appear"
**Fix**: Check **Use Lives = true** in Player Health component

### "Buttons don't work"
**Fix**: 
- Verify MenuActions is on an active GameObject
- Check Button On Click events are properly configured
- Verify scene name in MenuActions.GoToMainMenu()

### "Game doesn't pause"
**Fix**: GameManager.GameOver() sets `Time.timeScale = 0` automatically

### "Buttons are unresponsive"
**Fix**: Make sure Game Over panel is active in hierarchy (it should be disabled until game over)

---

## 🎯 Next Steps (Optional)

1. **Add score display** on Game Over screen
2. **Add sound effects** when game over
3. **Add animations** for screen transitions
4. **Add difficulty selection** on restart
5. **Add leaderboard** functionality

---

**You're all set! The game over system is now fully functional!** 🎮✨
