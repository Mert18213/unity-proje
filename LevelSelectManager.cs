using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelSelectManager : MonoBehaviour
{
    [Header("Butonların bulunduğu ana panel")]
    public Transform levelButtonContainer;

    [Header("Yıldız UI Öğeleri")]
    public Image starIcon;
    public TextMeshProUGUI totalStarsText;

    [Header("Yıldız Sprite'ları (boş ve dolu)")]
    public Sprite emptyStarSprite; // FSDS_0
    public Sprite fullStarSprite;  // FSDS_5

    [Header("Bu dünyanın yıldız gereksinimleri (örnek: 0,2,5,8)")]
    public int[] requiredStarsPerLevel;

    [Header("Bu dünyanın indexi (1 = Hamburger, 2 = Tavuk Pilav, vb.)")]
    public int worldIndex = 1;

    [Header("Sahne adı deseni (örnek: Level{0}_{1})")]
    public string sceneNamePattern = "Level{0}_{1}";

    [Header("Bu dünyada kazanılan toplam yıldız eşiği → Sonraki dünyayı açar")]
    public int starsNeededToUnlockNextWorld = 8;


    // 🔹 Panel aktif olduğunda (geri dönünce) çalışır
    private void OnEnable()
    {
        RefreshWorldStars();
    }

    // 🔹 Başlangıçta da çalışır
    private void Start()
    {
        RefreshWorldStars();
    }

    private void RefreshWorldStars()
    {
        int totalWorldStars = CalculateWorldStars();

        if (totalStarsText != null)
            totalStarsText.text = totalWorldStars.ToString();

        if (starIcon != null)
            starIcon.enabled = true;

        // 🔓 Yeterli yıldız varsa sonraki dünyayı aç
        if (totalWorldStars >= starsNeededToUnlockNextWorld)
        {
            int nextWorld = worldIndex + 1;
            PlayerPrefs.SetInt("WorldUnlocked_" + nextWorld, 1);
            PlayerPrefs.Save();
        }

        SetupLevelButtons(totalWorldStars);
    }

    private void SetupLevelButtons(int totalWorldStars)
    {
        Button[] buttons = levelButtonContainer.GetComponentsInChildren<Button>(true);

        for (int i = 0; i < buttons.Length; i++)
        {
            Button btn = buttons[i];
            int levelNo = i + 1;
            string sceneName = string.Format(sceneNamePattern, worldIndex, levelNo);

            int requiredStars = (levelNo - 1 < requiredStarsPerLevel.Length)
                ? requiredStarsPerLevel[levelNo - 1]
                : 0;

            int earnedStars = PlayerPrefs.GetInt(sceneName + "_stars", 0);
            bool isUnlocked = totalWorldStars >= requiredStars;

            // 🔒 Kilit ikonunu göster/gizle
            Transform lockObj = btn.transform.Find("LockIcon");
            if (lockObj != null)
                lockObj.gameObject.SetActive(!isUnlocked);

            // 🔹 Renk tonu
            ColorBlock cb = btn.colors;
            cb.normalColor = isUnlocked ? Color.white : new Color(0.6f, 0.6f, 0.6f, 1f);
            cb.highlightedColor = cb.normalColor;
            btn.colors = cb;
            btn.interactable = isUnlocked;

            // 🔹 Yıldız paneli
            Transform starPanel = btn.transform.Find("StarPanel");
            if (starPanel != null)
            {
                for (int s = 0; s < 3; s++)
                {
                    Transform starObj = starPanel.Find("Star" + (s + 1));
                    if (starObj != null)
                    {
                        Image img = starObj.GetComponent<Image>();
                        if (img != null)
                            img.sprite = (s < earnedStars) ? fullStarSprite : emptyStarSprite;
                    }
                }
            }

            // 🔹 Tıklama olayı
            string sceneCopy = sceneName;
            bool unlockedCopy = isUnlocked;
            int reqCopy = requiredStars;

            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() =>
            {
                if (unlockedCopy)
                    SceneManager.LoadScene(sceneCopy);
                else
                    Debug.Log($"🔒 {sceneCopy} için en az {reqCopy} yıldız gerek! (Şu an: {totalWorldStars})");
            });
        }
    }

    private int CalculateWorldStars()
    {
        int total = 0;

        // 🔹 10 levele kadar kontrol et (güvenli)
        for (int i = 1; i <= 10; i++)
        {
            string key = $"Level{worldIndex}_{i}_stars";
            if (PlayerPrefs.HasKey(key))
                total += PlayerPrefs.GetInt(key, 0);
        }

        PlayerPrefs.SetInt($"WorldStars_{worldIndex}", total);
        PlayerPrefs.Save();

        return total;
    }
}
