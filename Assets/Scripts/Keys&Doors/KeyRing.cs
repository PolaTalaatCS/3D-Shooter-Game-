using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class KeyRing
{
    private static HashSet<int> keyIDs = new HashSet<int>() { };

    public static void AddKey(int keyID)
    {
        keyIDs.Add(keyID);
    }

    public static bool HasKey(Door door)
    {
        if (door == null)
        {
            return false;
        }

        // REMOVED: The check that automatically returned true for doorID 0
        // Now, even a door with ID 0 requires the player to have collected Key 0.
        return keyIDs.Contains(door.doorID);
    }

    public static void ClearKeyRing()
    {
        keyIDs.Clear();
    }
}