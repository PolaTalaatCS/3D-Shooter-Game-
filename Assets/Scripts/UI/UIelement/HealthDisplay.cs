using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays the player's current health on the UI.
/// </summary>
public class HealthDisplay : UIelement
{
    [Header("References")]
    [Tooltip("The health component to display. If left empty, the player's Health will be used.")]
    public Health targetHealth = null;
    [Tooltip("The prefab image used to show health.")]
    public GameObject healthDisplayImage = null;
    [Tooltip("The prefab used to display the health as a number when there are too many pips.")]
    public GameObject numberDisplay = null;

    [Header("Settings")]
    [Tooltip("The maximum number of images to show before switching to a number display.")]
    public int maximumNumberToDisplay = 5;

    public override void UpdateUI()
    {
        Health displayedHealth = GetDisplayedHealth();
        if (displayedHealth == null)
        {
            SetChildImageNumber(0);
            return;
        }

        SetChildImageNumber(Mathf.Max(0, displayedHealth.currentHealth));
    }

    private Health GetDisplayedHealth()
    {
        if (targetHealth != null)
        {
            return targetHealth;
        }

        if (GameManager.instance != null && GameManager.instance.player != null)
        {
            return GameManager.instance.player.GetComponent<Health>();
        }

        return null;
    }

    private void SetChildImageNumber(int number)
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }

        if (healthDisplayImage == null)
        {
            return;
        }

        if (maximumNumberToDisplay >= number)
        {
            for (int i = 0; i < number; i++)
            {
                Instantiate(healthDisplayImage, transform);
            }
            return;
        }

        Instantiate(healthDisplayImage, transform);
        if (numberDisplay != null)
        {
            GameObject createdNumberDisplay = Instantiate(numberDisplay, transform);
            Text numberText = createdNumberDisplay.GetComponent<Text>();
            if (numberText != null)
            {
                numberText.text = number.ToString();
            }
        }
    }
}
