using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreDisplay : MonoBehaviour
{
    public TMP_Text scoreText;
    EnemyMovement enemy;
    PlayerMovement player;

    void Start()
    {
        enemy = GameObject.FindFirstObjectByType<EnemyMovement>();
        player = GameObject.FindFirstObjectByType<PlayerMovement>();

    }
    public void AddScore()
    {
        scoreText.text = "Health: " + player.Health + "; Enemy: " + enemy.Health;
    }

    void Update()
    {
        AddScore();
    }
}