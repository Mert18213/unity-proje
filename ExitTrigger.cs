using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;

public class ExitTrigger : MonoBehaviour
{
    [Header("Kazanınca Gösterilecekler")]
    public AudioClip winSound;
    public StarDisplay starDisplay;

    [Header("Oyuncu Takibi")]
    public int totalPlayers = 2; // Kaç oyuncu çıkışa gelince bitiyor
    private static int playersAtExit = 0;
    private static bool gameEnded = false;

    private Button[] backButtons;

    private void Start()
    {
        if (starDisplay == null)
            starDisplay = FindObjectOfType<StarDisplay>(true);

        // Tüm "Back" isimli butonları bul, başta gizle
        backButtons = FindObjectsOfType<Button>(true);
        foreach (Button b in backButtons)
        {
            if (b.name.ToLower().Contains("back"))
            {
                b.gameObject.SetActive(false);
                b.onClick.RemoveAllListeners();
                b.onClick.AddListener(OnBackButtonPressed);
            }
        }

        playersAtExit = 0;
        gameEnded = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || gameEnded)
            return;

        // Aynı karakter birden fazla kez sayılmasın
        if (other.GetComponent<PlayerExitFlag>() != null)
            return;

        other.gameObject.AddComponent<PlayerExitFlag>();
        playersAtExit++;

        // Oyuncuyu durdur
        if (other.TryGetComponent<Rigidbody>(out var rb))
        {
            rb.velocity = Vector3.zero;
            rb.isKinematic = true;
        }

        // Bitiren oyuncu için UI tikini güncelle
        foreach (CharacterStatusUI ui in FindObjectsOfType<CharacterStatusUI>(true))
            ui.SetFinished(other.gameObject);

        // Herkes geldiyse oyunu bitir
        if (playersAtExit >= totalPlayers)
        {
            gameEnded = true;
            Debug.Log("🎉 Tüm oyuncular çıkışa ulaştı!");

            // Zamanı durdur
            GameTimer timer = FindObjectOfType<GameTimer>();
            if (timer != null) timer.isRunning = false;

            // ⭐ Kazanılan yıldız sayısını al (sahnede kaç StarManager varsa da tutarlı olsun)
            int earnedStars = 0;
            var starManagers = FindObjectsOfType<StarManager>(true);
            foreach (var sm in starManagers)
                earnedStars = Mathf.Max(earnedStars, sm.GetStarCount());

            Debug.Log($"🌟 Kazanılan: {earnedStars} yıldız");

            // Yıldız popuplarını/ikonlarını göster (varsa)
            foreach (StarDisplay display in FindObjectsOfType<StarDisplay>(true))
                display.ShowStars(earnedStars);

            // ⭐ Yıldızları tüm canvas’larda tam doldur ve güncellemeyi kilitle
            foreach (var sm in starManagers)
                sm.ShowFullStars(earnedStars);

            // Ses
            if (winSound != null)
                AudioSource.PlayClipAtPoint(winSound, transform.position);

            // Fare serbest
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Geri butonları aktif et
            foreach (Button b in backButtons)
                if (b.name.ToLower().Contains("back"))
                    b.gameObject.SetActive(true);

            // Kaydet
            SaveStars(earnedStars);

            // Sonraki leveli aç
            UnlockNextLevel();
        }
    }

    private void SaveStars(int earnedStars)
    {
        string sceneName = SceneManager.GetActiveScene().name;
        int previousStars = PlayerPrefs.GetInt(sceneName + "_stars", 0);

        if (earnedStars > previousStars)
        {
            PlayerPrefs.SetInt(sceneName + "_stars", earnedStars);
            Debug.Log($"💾 {sceneName}: {previousStars} → {earnedStars} yıldız olarak güncellendi.");
        }

        int totalStars = 0;
        foreach (string key in GetAllStarKeys())
            totalStars += PlayerPrefs.GetInt(key, 0);

        PlayerPrefs.SetInt("TotalStars", totalStars);
        PlayerPrefs.Save();
    }

    private List<string> GetAllStarKeys()
    {
        List<string> keys = new List<string>();
        string[] sceneList = {
            "Level1_1", "Level1_2", "Level1_3", "Level1_4", "Level1_5",
            "Level2_1", "Level2_2", "Level2_3"
        };

        foreach (string s in sceneList)
            if (PlayerPrefs.HasKey(s + "_stars"))
                keys.Add(s + "_stars");

        return keys;
    }

    private void UnlockNextLevel()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        string[] parts = sceneName.Replace("Level", "").Split('_');
        int worldIndex = int.Parse(parts[0]);
        int levelIndex = int.Parse(parts[1]);

        string nextKey = $"Unlocked_{worldIndex}_{levelIndex + 1}";
        PlayerPrefs.SetInt(nextKey, 1);
        PlayerPrefs.Save();

        Debug.Log($"🔓 {nextKey} açıldı!");
    }

    private void OnBackButtonPressed()
    {
        Debug.Log("⬅️ Geri Butonuna Basıldı: Level paneline dönülüyor...");

        string sceneName = SceneManager.GetActiveScene().name;
        string[] parts = sceneName.Replace("Level", "").Split('_');
        int worldIndex = int.Parse(parts[0]);

        SceneManager.LoadScene("MainMenu");

        PlayerPrefs.SetInt("ReturnToWorld", worldIndex);
        PlayerPrefs.Save();
    }
}

// 🔸 Her karakterin bir kere sayılmasını sağlar
public class PlayerExitFlag : MonoBehaviour { }
