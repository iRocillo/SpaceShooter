using UnityEngine;
using TMPro;

public class LivesUI : MonoBehaviour
{

    [Header("Config")]
    [SerializeField] Player player;
    [SerializeField] TMP_Text livesText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player.OnLivesChanged += Refresh;
        Refresh(player.CurrentLives);
    }

    private void OnDestroy()
    {
        if (player != null) player.OnLivesChanged -= Refresh;
    }

    // Update is called once per frame
    void Refresh(int lives)
    {
        livesText.text = $" x {lives}";
    }
}
