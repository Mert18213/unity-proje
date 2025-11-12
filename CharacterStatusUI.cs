using UnityEngine;
using UnityEngine.UI;

public class CharacterStatusUI : MonoBehaviour
{
    [System.Serializable]
    public class CharacterStatus
    {
        public Image characterImage; // karakterin fotoğrafı
        public Image statusIcon;     // tik veya çarpı resmi
        public bool finished = false;
    }

    [Header("Karakter Bilgileri (sırayla Player1, Player2)")]
    public CharacterStatus[] characters;

    [Header("İkonlar")]
    public Sprite checkIcon; // ✅
    public Sprite crossIcon; // ❌

    void Start()
    {
        // 🟥 Oyun başında tüm karakterleri kırmızı çarpı yap
        UpdateUI();
    }

    public void SetFinished(GameObject player)
    {
        foreach (var c in characters)
        {
            if (c.characterImage == null) continue;

            // İsim kontrolü + tag kontrolü
            if (c.characterImage.name == player.name ||
                c.characterImage.gameObject.name.Contains(player.name) ||
                player.transform.root.name.Contains(c.characterImage.name))
            {
                c.finished = true;
            }
        }
        UpdateUI();
    }


    public void UpdateUI()
    {
        foreach (var c in characters)
        {
            if (c.statusIcon != null)
            {
                c.statusIcon.sprite = c.finished ? checkIcon : crossIcon;
                c.statusIcon.color = c.finished ? Color.green : Color.red;
            }
        }
    }
}
