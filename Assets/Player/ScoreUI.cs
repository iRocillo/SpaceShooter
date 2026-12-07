using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{

    [SerializeField] TMP_Text scoreText;

    public int Score { get; private set; }

    private void OnEnable()
    {
        Enemy.OnEnemyKilled += AddScore;
    }

    private void OnDisable()
    {
        Enemy.OnEnemyKilled -= AddScore;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateText();
    }

    void AddScore(int points)
    {
        this.Score += points;
        UpdateText();
    }

    void UpdateText()
    {
        scoreText.text = $"Points: {this.Score}";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
