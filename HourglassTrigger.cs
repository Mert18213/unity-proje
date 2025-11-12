using UnityEngine;

public class HourglassTrigger : MonoBehaviour
{
    [Tooltip("Kum saati alındığında eklenecek saniye miktarı")]
    public float timeBonus = 10f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Sahnedeki tüm GameTimer’lara süre ekle
            GameTimer[] timers = FindObjectsOfType<GameTimer>();

            foreach (GameTimer timer in timers)
            {
                timer.IncreaseTime(timeBonus);
            }

            // Kum saati yok olsun
            Destroy(gameObject);
        }
    }
}
