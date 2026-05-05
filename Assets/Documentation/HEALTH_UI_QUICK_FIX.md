# Health UI - Quick Implementation

## The Problem
Currently, health UI only updates **once at start**. When player takes damage, the health display doesn't change until the next `UpdateUI()` call.

## The Solution
Add a simple `Update()` method to check for health changes every frame.

---

## Step-by-Step Fix

### Step 1: Open HealthDisplay.cs
**Path**: `Assets/Scripts/UI/UIelement/HealthDisplay.cs`

### Step 2: Add Two Lines After the `healthDisplayImage` Variable Declaration

```csharp
public int maximumNumberToDisplay = 3;

// ADD THESE TWO LINES:
private int previousHealth = -1;
// ADD THESE TWO LINES ☝️
```

### Step 3: Add This Method After the Start() Method

```csharp
    private void Start()
    {
        if (targetHealth == null && (GameManager.instance != null && GameManager.instance.player != null))
        {
            targetHealth = GameManager.instance.player.GetComponent<Health>();
        }
        UpdateUI();
    }

    // ADD THIS METHOD:
    private void Update()
    {
        if (targetHealth != null && targetHealth.currentHealth != previousHealth)
        {
            UpdateUI();
            previousHealth = targetHealth.currentHealth;
        }
    }
    // ADD THIS METHOD ☝️
```

### Step 4: Update the UpdateUI() Method

Find this line in `UpdateUI()`:
```csharp
    if (targetHealth != null)
    {
        SetChildImageNumber(targetHealth.currentHealth);
    }
```

Change it to:
```csharp
    if (targetHealth != null)
    {
        SetChildImageNumber(targetHealth.currentHealth);
        previousHealth = targetHealth.currentHealth;  // ADD THIS LINE
    }
```

### Step 5: Save and Test!

That's it! Now your health UI will update **instantly** when the player takes damage.

---

## What Changed?

| Part | Before | After |
|------|--------|-------|
| Health check | Once at Start | Every frame |
| UI update | When GameManager says so | When health actually changes |
| Delay | Noticeable | Instant ✅ |

---

## Testing

1. **Play game**
2. **Take damage**
3. **Watch health UI update instantly** ✅

Done!
