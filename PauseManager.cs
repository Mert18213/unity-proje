using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

public class PauseManager : MonoBehaviour
{
    private GameObject[] pausePanels;
    private bool isPaused = false;

    void Start()
    {
        // 🔹 Sahnede adı "Pause Panel" olan tüm objeleri bul (Canvas fark etmez)
        pausePanels = FindObjectsOfType<Canvas>(true)
            .SelectMany(c => c.GetComponentsInChildren<Transform>(true))
            .Where(t => t.name == "Pause Panel")
            .Select(t => t.gameObject)
            .ToArray();

        // 🔹 Başta hepsi kapalı
        foreach (var p in pausePanels)
            p.SetActive(false);
    }

    void Update()
    {
        // 🔹 ESC tuşu kontrolü
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        Debug.Log("⏸️ Oyun durduruluyor...");

        foreach (var p in pausePanels)
        {
            if (p != null)
            {
                p.SetActive(true);
                Debug.Log("Panel aktif edildi: " + p.name);
            }
        }

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        isPaused = true;
    }

    public void ResumeGame()
    {
        Debug.Log("▶️ Oyun devam ediyor...");

        foreach (var p in pausePanels)
        {
            if (p != null)
                p.SetActive(false);
        }

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isPaused = false;
    }

    public void ReturnToLevelSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelect");
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
