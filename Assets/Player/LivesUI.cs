using UnityEngine;
using TMPro;

public class LivesUI : MonoBehaviour
{

    [SerializeField] TwinBee player;
    [SerializeField] TMP_Text livesText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("LivesUI Start. Player: " + player + " | Texto: " + livesText, this);
        player.OnLivesChanged += UpdateText;
        UpdateText(player.CurrentLives);
    }

    private void OnDestroy()
    {
        if (player != null) player.OnLivesChanged -= UpdateText;
    }

    // Update is called once per frame
    void UpdateText(int lives)
    {
        Debug.Log("UpdateText: " + lives, this);
        livesText.text = $"Lifes: {lives}";
    }
}
