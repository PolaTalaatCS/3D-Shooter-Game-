# Game Over / Lose Screen Setup Guide

## Overview
This guide explains how to set up the lose screen system for your game.

## System Flow

```
Player Dies
    ↓
Health.Die() called
    ↓
Check: useLives = true?
    ↓ YES                           ↓ NO
Decrement lives            Show Game Over screen
    ↓                               ↓
Lives > 0?               Time.timeScale = 0
    ↓ YES    ↓ NO        UIManager shows Game Over page
  Respawn  Game Over
```

## Step-by-Step Setup

### Step 1: Configure Your Player's Health Component

1. Select your **Player GameObject** in the scene
2. Find the **Health** component
3. Set these values:
   - **Use Lives**: `true`
   - **Current Lives**: `3` (or your desired starting lives)
   - **Respawn Wait Time**: `3` (seconds before respawning)

### Step 2: Create Your Game Over UI Page

1. Go to your scene with **UIManager**
2. In the **Hierarchy**, create a new Canvas/Panel for the Game Over screen
3. Add Buttons:
   - **Restart Button**
   - **Main Menu Button**
   - (Optional) Display score/stats

### Step 3: Register the Game Over Page in UIManager

1. Select **UIManager** GameObject
2. In the Inspector, find **Pages** list
3. Add your Game Over UI panel to the list
4. Note down the index (e.g., if it's the 3rd page, index = 2)

### Step 4: Configure GameManager

1. Select **GameManager** GameObject
2. In the Inspector:
   - Set **Game Over Page Index** to match your Game Over page index from Step 3
   - (Optional) Assign a **Game Over Effect** prefab

### Step 5: Setup MenuActions Script

1. Create a new **Empty GameObject** and name it "MenuManager"
2. Drag the **MenuActions.cs** script onto it
3. **This GameObject should persist** (won't be destroyed between scenes)

### Step 6: Connect Buttons to MenuActions

#### For Restart Button:
1. Select your **Restart Button** in the scene
2. In Inspector, find **Button** component
3. Under **On Click ()**, click **+** to add event
4. Drag the **MenuManager** GameObject into the object field
5. From dropdown, select: **MenuActions → RestartGame()**

#### For Main Menu Button:
1. Repeat steps 1-3 above
2. Select: **MenuActions → GoToMainMenu()**
3. **Important**: Update the scene name in MenuActions.cs if your main menu scene has a different name

### Step 7: Update Your Main Menu Scene Name

In **MenuActions.cs**, line 24, update this:
```csharp
SceneManager.LoadScene("MainMenu");  // Change "MainMenu" to your actual scene name
```

## Testing

### To Test the Game Over Flow:

1. **Play your game**
2. **Take damage** until health reaches 0
3. Expected behavior:
   - Player respawns (if lives > 0)
   - ✅ Game continues
   
4. **Take damage again** until lives reach 0
5. Expected behavior:
   - ✅ Game pauses (Time.timeScale = 0)
   - ✅ Game Over screen appears
   - ✅ Buttons are clickable

6. **Click Restart**
   - ✅ Scene reloads
   - ✅ Game resumes

7. **Click Main Menu**
   - ✅ Goes to main menu

## Troubleshooting

### "Game Over screen doesn't appear on first death"

**Solution**: Check that **Use Lives = true** on your Player's Health component

### "Buttons don't work / Scene doesn't load"

**Solution**: 
- Make sure MenuActions script is attached to a GameObject
- Verify button On Click events are configured correctly
- Check that scene names in MenuActions.cs match your actual scene names

### "Time doesn't resume after restart"

**Solution**:
- Verify MenuActions.RestartGame() has `Time.timeScale = 1f;` (it does)
- Check that no other script is setting Time.timeScale to 0

### "Player keeps respawning instead of showing Game Over screen"

**Solution**:
- Make sure **Use Lives = true**
- Set **Current Lives** to a reasonable number (not infinite)
- Verify lives are being decremented in Health.Die()

## Code Reference

### Key Methods:

#### GameManager.cs
- `GameManager.GameOver()` - Triggers game over screen
- `GameManager.AddScore(int amount)` - Adds to player score
- `GameManager.ResetGamePlayerPrefs()` - Resets lives/health/score

#### MenuActions.cs
- `RestartGame()` - Reloads current scene
- `GoToMainMenu()` - Loads main menu
- `QuitGame()` - Exits application
- `ResumeGame()` - Resumes from pause

#### Health.cs
- `TakeDamage(int amount)` - Applies damage
- `Die()` - Handles death logic

## Example UI Hierarchy

```
Canvas
├── GameplayUI (Page 0)
├── PauseMenu (Page 1)
└── GameOverScreen (Page X - set gameOverPageIndex to X)
    ├── TitleText ("GAME OVER")
    ├── ScoreText
    ├── RestartButton
└── MainMenuButton
```

## Summary

| When This Happens | What Happens |
|---|---|
| Player takes damage | Health decreases |
| Health reaches 0 | Die() called, lives decrease |
| Lives > 0 | Respawn at checkpoint |
| Lives = 0 | GameManager.GameOver() called |
| GameOver() called | Time freezes, Game Over page shown |
| Restart clicked | Scene reloads, time resumes |
| Main Menu clicked | Main Menu scene loads, time resumes |

**That's it!** Your game over system is now complete! 🎮
