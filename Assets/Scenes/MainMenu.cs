using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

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

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
            StartGame();
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }
}
