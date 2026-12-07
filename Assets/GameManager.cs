using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    [SerializeField] TwinBee player;
    [SerializeField] GameObject gameOverPanel;

    bool isGameOver;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;
        gameOverPanel.SetActive(false);
        player.OnLivesChanged += onLivesChanged;
    }

    private void OnDestroy()
    {
        if(player != null) player.OnLivesChanged -= onLivesChanged;
    }

    void onLivesChanged(int lives) {
        if (lives <= 0) gameOver();
    }

    void gameOver() { 
        isGameOver = true;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameOver && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            Restart();
    }

    public void Restart() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
