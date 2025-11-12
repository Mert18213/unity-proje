using UnityEngine;

public class CharacterSwitcher : MonoBehaviour
{
    [Header("Karakterler")]
    public CubeSmartMovement[] players; // Domates ve Biber script referansları
    public Camera[] minimapCameras;     // Minimapcam1, Minimapcam2
    public Canvas[] minimapCanvases;    // Canvas1, Canvas2 (UI)

    private int activeIndex = 0;

    void Start()
    {
        SetActiveCharacter(activeIndex);
    }

    void Update()
    {
        // 🔒 Oyun durakladıysa karakter değişimini kapat
        if (Time.timeScale == 0f)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            activeIndex = (activeIndex + 1) % players.Length;
            SetActiveCharacter(activeIndex);
        }
    }


    void SetActiveCharacter(int index)
    {
        for (int i = 0; i < players.Length; i++)
        {
            bool isActive = (i == index);

            // Karakter hareketi (CubeSmartMovement) aktif/pasif
            players[i].enabled = isActive;

            // Rigidbody hızını sıfırla (hareket etmesin)
            Rigidbody rb = players[i].GetComponent<Rigidbody>();
            if (rb != null) rb.velocity = Vector3.zero;

            // Minimap kameralarını aktif/pasif yap
            if (i < minimapCameras.Length)
                minimapCameras[i].enabled = isActive;

            // Canvas’ları aktif/pasif yap (RawImage gösterimi)
            if (i < minimapCanvases.Length)
                minimapCanvases[i].enabled = isActive;

            // Kamera yönü güncelleme
            if (players[i].playerCamera != null)
                players[i].playerCamera.gameObject.SetActive(isActive);
        }
    }
}
