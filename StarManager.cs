using UnityEngine;
using UnityEngine.UI;

public class StarManager : MonoBehaviour
{
    [Header("Yıldız Görselleri (sadece bu Canvas)")]
    public Image star1;
    public Image star2;
    public Image star3;

    [Header("Yıldız Sprite'ları (0,20,40,60,80,100)")]
    public Sprite[] starSprites; // 6 sprite (0 boş - 5 dolu)

    [Header("Zaman Ayarları")]
    public GameTimer timer;
    public float maxTime = 120f;

    private bool isFinalized = false; // ⭐ oyun bittiğinde true olacak

    void Update()
    {
        // ⛔ Oyun bittiyse hiçbir şey güncellenmesin
        if (isFinalized || timer == null || starSprites.Length < 6)
            return;

        float t = timer.currentTime;
        UpdateAllStarManagers(t);
    }

    void UpdateAllStarManagers(float currentTime)
    {
        foreach (StarManager sm in FindObjectsOfType<StarManager>(true))
        {
            if (sm.isFinalized) continue; // bitmiş olanları atla

            sm.UpdateStarVisual(sm.star3, currentTime, new float[] { 120, 112, 104, 96, 88, 80 }, true);
            sm.UpdateStarVisual(sm.star2, currentTime, new float[] { 80, 72, 64, 56, 48, 40 }, false);
            sm.UpdateStarVisual(sm.star1, currentTime, new float[] { 40, 32, 24, 16, 8, 0 }, false);
        }
    }

    void UpdateStarVisual(Image star, float currentTime, float[] thresholds, bool holdFull)
    {
        if (star == null) return;

        if (holdFull && currentTime > 112f)
        {
            star.sprite = starSprites[5];
            return;
        }

        if (currentTime > thresholds[1]) star.sprite = starSprites[5];
        else if (currentTime > thresholds[2]) star.sprite = starSprites[4];
        else if (currentTime > thresholds[3]) star.sprite = starSprites[3];
        else if (currentTime > thresholds[4]) star.sprite = starSprites[2];
        else if (currentTime > thresholds[5]) star.sprite = starSprites[1];
        else star.sprite = starSprites[0];
    }

    public int GetStarCount()
    {
        if (timer == null) return 0;
        float t = timer.currentTime;

        int earned = 0;
        if (t > 96f) earned++;
        if (t > 56f) earned++;
        if (t > 16f) earned++;
        return earned;
    }

    public void ShowFullStars(int earnedStars)
    {
        if (starSprites == null || starSprites.Length < 6)
            return;

        // 🔒 Tüm StarManager’ları kilitle
        foreach (StarManager sm in FindObjectsOfType<StarManager>(true))
        {
            sm.isFinalized = true; // ✅ artık Update() çalışmaz

            Image[] stars = { sm.star1, sm.star2, sm.star3 };

            for (int i = 0; i < stars.Length; i++)
            {
                if (stars[i] == null) continue;
                stars[i].sprite = (i < earnedStars) ? sm.starSprites[5] : sm.starSprites[0];
            }
        }

        Debug.Log($"🌟 Oyun bitişinde {earnedStars} yıldız tamamen dolu gösterildi ve güncelleme durduruldu!");
    }
}
