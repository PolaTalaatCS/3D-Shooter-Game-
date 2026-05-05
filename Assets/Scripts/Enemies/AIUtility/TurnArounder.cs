using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnArounder : MonoBehaviour
{
    [Header("Settings")]
    public bool on = true;
    public Transform targetLocationTransform;
    [Min(0)] public float locationVariance = 0;
    [Min(0)] public float minimumAmountOfTimeToTry = 1f;
    public float maximumAmountofTimetToTry = 5f;

    // تحسين: إضافة cooldown عشان الكود ميتنفذش بجنون في OnTriggerStay
    private Dictionary<int, float> cooldowns = new Dictionary<int, float>();

    void AssignNewLocation(Collider collision)
    {
        if (!on || targetLocationTransform == null) return;

        // التحقق من الـ Tag أولاً لتحسين الأداء
        if (collision.CompareTag("Enemy"))
        {
            int id = collision.GetInstanceID();

            // لو العدو لسه واخد أمر قريب، متبعتلوش أمر جديد دلوقت
            if (cooldowns.ContainsKey(id) && Time.time < cooldowns[id]) return;

            GroundEnemy groundEnemy = collision.attachedRigidbody?.GetComponent<GroundEnemy>();

            if (groundEnemy != null)
            {
                Debug.Log("Turning around: " + collision.name);

                Vector3 targetLocation = targetLocationTransform.position +
                    new Vector3(Random.Range(-locationVariance, locationVariance), 0, Random.Range(-locationVariance, locationVariance));

                float timeToTry = Random.Range(minimumAmountOfTimeToTry, maximumAmountofTimetToTry);
                groundEnemy.GoToTarget(targetLocation, timeToTry);

                // ضبط الـ cooldown للعدو ده
                cooldowns[id] = Time.time + 1.0f;
            }
        }
    }

    private void OnTriggerEnter(Collider collision) => AssignNewLocation(collision);
    private void OnTriggerStay(Collider collision) => AssignNewLocation(collision);

    public void TurnOff() => on = false;
    public void TurnOn() => on = true;
}