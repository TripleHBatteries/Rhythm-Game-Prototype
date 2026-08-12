using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    public TextMeshPro scoreText;
    public int score = 0;

    void Awake()
    {
        Instance = this;
        score = 0;
    }

    public void AddScore(int amount)
    {
        score += amount;
    }

    void Update()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score.ToString();
    }

    public int GetScore()
    {
        return score;
    }
}
