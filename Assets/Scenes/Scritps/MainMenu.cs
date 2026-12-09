using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    [Header("Config")]
    [SerializeField] string gameSceneName = "SampleScene";
    [SerializeField] InputActionReference startAction;

    void OnEnable()
    {
        startAction.action.Enable();
        startAction.action.performed += OnStart;
    }

    void OnDisable()
    {
        startAction.action.performed -= OnStart;
        startAction.action.Disable();
    }

    void OnStart(InputAction.CallbackContext ctx)
    {
        StartGame();
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }
}
