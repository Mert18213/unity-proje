using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Text.RegularExpressions;

public class MainMenu : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainPanel;
    public GameObject worldPanel;
    public GameObject levelPanel;
    public GameObject settingsPanel;
    public GameObject starsPanel;

    [Header("Opsiyonel Butonlar")]
    public Button startButton;
    public Button quitButton;

    [Header("Sıfırlama Onayı")]
    public GameObject resetConfirmPanel;

    [Header("Level Settings")]
    public GameObject levelButtonPrefab;
    public Transform levelButtonParent;

    private int selectedWorld = -1;
    private int[] levelsPerWorld = { 3, 3, 3 };

    // ✅ Her aktif olduğunda yıldızları yenile
    void OnEnable()
    {
        RefreshUI();
    }

    void Start()
    {
        ShowMainPanel();
        RefreshUI();

        if (resetConfirmPanel != null)
            resetConfirmPanel.SetActive(false);
    }

    // 🔁 Tüm yıldız ve kilitleri günceller
    void RefreshUI()
    {
        UpdateWorldStarDisplays();
        LockWorldButtons();

        if (selectedWorld != -1)
            GenerateLevelButtons(selectedWorld);
    }

    // 🔹 Ana Menü Aç
    void ShowMainPanel()
    {
        mainPanel.SetActive(true);
        worldPanel.SetActive(false);
        levelPanel.SetActive(false);
        settingsPanel.SetActive(false);

        if (starsPanel != null)
            starsPanel.SetActive(false);

        SetMenuButtonsInteractable(true);

        if (PlayerPrefs.HasKey("ReturnToWorld"))
        {
            int worldToReturn = PlayerPrefs.GetInt("ReturnToWorld");
            PlayerPrefs.DeleteKey("ReturnToWorld");

            mainPanel.SetActive(false);
            worldPanel.SetActive(false);
            levelPanel.SetActive(true);

            if (starsPanel != null)
                starsPanel.SetActive(true);

            GenerateLevelButtons(worldToReturn);
        }
    }

    // 🔹 Başlat Butonu
    public void OnPlayButton()
    {
        mainPanel.SetActive(false);
        worldPanel.SetActive(true);

        if (starsPanel != null)
            starsPanel.SetActive(false);

        RefreshUI();
    }

    // 🔹 Ayarlar Aç
    public void OpenSettings()
    {
        mainPanel.SetActive(false);
        SetMenuButtonsInteractable(false);
        settingsPanel.SetActive(true);

        if (starsPanel != null)
            starsPanel.SetActive(false);

        if (resetConfirmPanel != null)
            resetConfirmPanel.SetActive(false);
    }

    // 🔹 Ayarlardan Geri Dön
    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        ShowMainPanel();
    }

    // 🔹 Oyunu Kapat
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game Quit");
    }

    // 🔹 World Seçimi
    public void SelectWorld(int worldIndex)
    {
        selectedWorld = worldIndex;

        worldPanel.SetActive(false);
        levelPanel.SetActive(true);

        if (starsPanel != null)
            starsPanel.SetActive(true);

        GenerateLevelButtons(selectedWorld);
    }

    // 🔹 Dünya Kilitleri
    private void LockWorldButtons()
    {
        int totalStars = PlayerPrefs.GetInt("TotalStars", 0);
        int[] requiredStars = { 0, 8, 16, 24 };

        Button[] worldButtons = worldPanel.GetComponentsInChildren<Button>(true);

        for (int i = 0; i < worldButtons.Length && i < requiredStars.Length; i++)
        {
            bool unlocked = totalStars >= requiredStars[i];
            worldButtons[i].interactable = unlocked;

            Transform lockIcon = worldButtons[i].transform.Find("LockIcon");
            if (lockIcon != null)
                lockIcon.gameObject.SetActive(!unlocked);
        }
    }

    // 🔹 Dünya Yıldız Görsellerini Güncelle
    private void UpdateWorldStarDisplays()
    {
        // Toplam yıldız sayısını yeniden hesapla
        int totalStars = 0;
        for (int world = 1; world <= 3; world++)
        {
            for (int level = 1; level <= 5; level++)
            {
                totalStars += PlayerPrefs.GetInt($"Level{world}_{level}_stars", 0);
            }
        }
        PlayerPrefs.SetInt("TotalStars", totalStars);
        PlayerPrefs.Save();

        foreach (Transform worldButton in worldPanel.transform)
        {
            if (worldButton.name.ToLower().Contains("geri")) continue;

            string worldName = worldButton.name;
            int worldIndex = 1;

            if (Regex.IsMatch(worldName, @"\\d+"))
                worldIndex = int.Parse(Regex.Match(worldName, @"\\d+").Value);

            int totalWorldStars = 0;
            for (int i = 1; i <= 5; i++)
            {
                string key = $"Level{worldIndex}_{i}_stars";
                totalWorldStars += PlayerPrefs.GetInt(key, 0);
            }

            Transform starTextObj = worldButton.Find("StarText");
            if (starTextObj != null)
            {
                TextMeshProUGUI text = starTextObj.GetComponent<TextMeshProUGUI>();
                text.text = "⭐ " + totalWorldStars.ToString();
            }
        }
    }

    // 🔹 Level Butonlarını Oluştur
    void GenerateLevelButtons(int worldIndex)
    {
        foreach (Transform child in levelButtonParent)
            Destroy(child.gameObject);

        int levelCount = levelsPerWorld[worldIndex - 1];

        for (int i = 1; i <= levelCount; i++)
        {
            GameObject btn = Instantiate(levelButtonPrefab, levelButtonParent);
            TextMeshProUGUI label = btn.GetComponentInChildren<TextMeshProUGUI>();

            if (label != null)
                label.text = "Level " + i;

            Button button = btn.GetComponent<Button>();
            int levelIndex = i;

            string key = $"Unlocked_{worldIndex}_{levelIndex}";
            bool unlocked = PlayerPrefs.GetInt(key, (levelIndex == 1 ? 1 : 0)) == 1;

            button.interactable = unlocked;

            Transform lockIcon = btn.transform.Find("LockIcon");
            if (lockIcon != null)
                lockIcon.gameObject.SetActive(!unlocked);

            if (label != null)
                label.color = unlocked ? Color.white : new Color(0.7f, 0.7f, 0.7f, 1f);

            // 🌟 --- YILDIZ GÖSTERİMİ ---
            int earnedStars = PlayerPrefs.GetInt($"Level{worldIndex}_{levelIndex}_stars", 0);
            Transform starPanel = FindChildRecursive(btn.transform, "StarPanel");

            if (starPanel != null)
            {
                // Boş ve dolu yıldız sprite'larını Resources klasöründen çek
                Sprite fullStar = Resources.Load<Sprite>("FSDS_5");
                Sprite emptyStar = Resources.Load<Sprite>("FSDS_0");

                for (int s = 0; s < starPanel.childCount; s++)
                {
                    Image img = starPanel.GetChild(s).GetComponent<Image>();
                    if (img != null)
                        img.sprite = (s < earnedStars ? fullStar : emptyStar);
                }
            }
            else
            {
                Debug.LogWarning($"⚠️ {btn.name} içinde 'StarPanel' bulunamadı!");
            }
            // 🌟 ------------------------

            button.onClick.AddListener(() => LoadLevel(worldIndex, levelIndex));
        }
    }

    Transform FindChildRecursive(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name)
                return child;
            Transform result = FindChildRecursive(child, name);
            if (result != null)
                return result;
        }
        return null;
    }


    // 🔹 Level Yükle
    public void LoadLevel(int worldIndex, int levelIndex)
    {
        string sceneName = $"Level{worldIndex}_{levelIndex}";
        Debug.Log("Loading Scene: " + sceneName);
        SceneManager.LoadScene(sceneName);
    }

    // 🔹 Level ekranından Dünya seçimine dön
    public void BackToWorldSelect()
    {
        levelPanel.SetActive(false);
        worldPanel.SetActive(true);

        if (starsPanel != null)
            starsPanel.SetActive(false);

        RefreshUI();
    }
    // 🔹 Geri Dön Ana Menüye
    public void BackToMainMenu()
    {
        ShowMainPanel();
    }



    // 🔹 ESC ile geri dönüş
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (resetConfirmPanel != null && resetConfirmPanel.activeSelf)
            {
                HideResetConfirm();
                return;
            }

            if (settingsPanel.activeSelf)
                CloseSettings();
            else if (levelPanel.activeSelf)
                BackToWorldSelect();
            else if (worldPanel.activeSelf)
                ShowMainPanel();
        }
    }

    // 🔹 Menü Butonlarını Yönet
    void SetMenuButtonsInteractable(bool state)
    {
        if (startButton != null)
            startButton.gameObject.SetActive(state);

        if (quitButton != null)
            quitButton.gameObject.SetActive(state);
    }

    // --- Ayarlar: Verileri Sıfırla akışı ---
    public void ShowResetConfirm()
    {
        if (resetConfirmPanel != null)
            resetConfirmPanel.SetActive(true);
    }

    public void HideResetConfirm()
    {
        if (resetConfirmPanel != null)
            resetConfirmPanel.SetActive(false);
    }

    public void ConfirmResetYes()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ConfirmResetNo()
    {
        HideResetConfirm();
    }
}
