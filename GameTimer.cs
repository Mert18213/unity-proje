using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Header("Zaman Ayarları")]
    public float startTime = 60f;     // Başlangıç süresi
    public float currentTime;         // Anlık süre (kalan)
    public bool isRunning = true;

    [Header("UI Bağlantısı")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI timerText2;

    [Header("Karakter Takibi")]
    public GameObject player1;
    public GameObject player2;

    private bool player1Finished = false;
    private bool player2Finished = false;

    void Start()
    {
        currentTime = startTime;
        UpdateTimerUI();
    }

    void Update()
    {
        if (!isRunning)
            return;

        // Süreyi azalt
        currentTime -= Time.deltaTime;

        if (currentTime <= 0)
        {
            currentTime = 0;
            isRunning = false;
            Debug.Log("⏰ Süre bitti!");
        }

        // İki karakter de bitirdiyse süreyi durdur
        if (player1Finished && player2Finished)
        {
            isRunning = false;
            Debug.Log($"🏁 Oyuncular bitirdi! Kalan Süre: {currentTime:F2} saniye");
        }

        UpdateTimerUI();
    }

    // 🕒 UI güncelleme
    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);
        string formattedTime = $"{minutes:00}:{seconds:00}";

        if (timerText != null)
            timerText.text = formattedTime;
        if (timerText2 != null)
            timerText2.text = formattedTime;
    }

    // ⏫ Süreyi artır (Kum saati alındığında)
    public void IncreaseTime(float amount)
    {
        currentTime += amount; // 🔹 Gerçek artış (artık 60’a sabitlenmez)

        UpdateTimerUI();
        Debug.Log($"⏳ Süre eklendi (+{amount}). Yeni süre: {currentTime:F2} sn");
    }

    // 🔻 Süreyi azalt (opsiyonel)
    public void DecreaseTime(float amount)
    {
        currentTime -= amount;
        if (currentTime < 0)
            currentTime = 0;
        UpdateTimerUI();
    }

    // 🏁 Oyuncular çıkışa ulaştığında çağrılacak
    public void PlayerReachedExit(GameObject player)
    {
        if (player == player1)
            player1Finished = true;
        else if (player == player2)
            player2Finished = true;
    }
}
