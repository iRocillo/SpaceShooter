using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    [Header("Player")]
    [SerializeField] Player player;

    [Header("Panels")]
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] GameObject pausePanel;

    [Header("InputActions")]
    [SerializeField] InputActionReference pauseAction;
    [SerializeField] InputActionReference restartAction;


    private bool isGameOver;
    private bool isPaused;

    void OnEnable()
    {
        pauseAction.action.Enable();
        restartAction.action.Enable();

        pauseAction.action.performed += OnPause;
        restartAction.action.performed += OnRestart;
    }

    void OnDisable()
    {
        pauseAction.action.performed -= OnPause;
        restartAction.action.performed -= OnRestart;

        pauseAction.action.Disable();
        restartAction.action.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        gameOverPanel.SetActive(false);
        pausePanel.SetActive(false);
        player.OnLivesChanged += onLivesChanged;
    }

    private void OnDestroy()
    {
        if(player != null) player.OnLivesChanged -= onLivesChanged;
    }

    void onLivesChanged(int lives) {
        if (lives <= 0) gameOver();
    }

    void OnPause(InputAction.CallbackContext ctx)
    {
        if (!isGameOver) {
            if (isPaused) Resume();
            else Pause();
        }
    }

    void OnRestart(InputAction.CallbackContext ctx)
    {
        if (isGameOver)
            Restart();
    }

    void gameOver() { 
        isGameOver = true;
        isPaused = false;
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Pause()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    public void Restart() {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
