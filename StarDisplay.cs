using UnityEngine;

public class StarDisplay : MonoBehaviour
{
    public GameObject[] stars; // Yýldýz objelerini sýrayla ekle (Yýldýz1, Yýldýz2, Yýldýz3)

    public void ShowStars(int count)
    {
        // Güvenlik: 0-3 arasý tut
        count = Mathf.Clamp(count, 0, stars.Length);

        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].SetActive(i < count); // sadece kazanýlan yýldýzlar aktif
        }
    }
}
