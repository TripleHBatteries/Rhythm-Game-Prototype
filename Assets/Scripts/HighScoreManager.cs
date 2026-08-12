using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HighScoreManager : MonoBehaviour
{
    public static HighScoreManager Instance;

    [Header("Song Keys (match PlayerPrefs keys)")]
    public string currentSongKey = ""; // Set this in each song scene

    [Header("Main Menu High Score UI")]
    public TextMeshProUGUI magicClockHighScoreText;
    public TextMeshProUGUI appleHighScoreText;

    [Header("In-Scene UI (Optional)")]
    public TextMeshProUGUI inSceneHighScoreText; // Only used in song scenes

    [Header("Key Mapping")]
    public string magicClockKey = "HighScore_MagicClock";
    public string appleKey = "HighScore_Apple";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Display main menu scores (if visible)
        DisplayMainMenuScores();

        // Display in-song high score (if applicable)
        if (!string.IsNullOrEmpty(currentSongKey) && inSceneHighScoreText != null)
        {
            int score = PlayerPrefs.GetInt(currentSongKey, 0);
            inSceneHighScoreText.text = "High Score: " + score.ToString();
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) && !string.IsNullOrEmpty(currentSongKey))
        {
            PlayerPrefs.DeleteKey(currentSongKey);
            PlayerPrefs.Save();
            Debug.Log("Reset score for " + currentSongKey);

            if (inSceneHighScoreText != null)
                inSceneHighScoreText.text = "High Score: 0";
        }
    }

    public void SaveHighScore(int score)
    {
        if (string.IsNullOrEmpty(currentSongKey)) return;

        int previous = PlayerPrefs.GetInt(currentSongKey, 0);
        if (score > previous)
        {
            PlayerPrefs.SetInt(currentSongKey, score);
            PlayerPrefs.Save();
            Debug.Log("Saved high score for " + currentSongKey + ": " + score);

            if (inSceneHighScoreText != null)
                inSceneHighScoreText.text = "High Score: " + score.ToString();
        }
    }

    public void DisplayMainMenuScores()
    {
        if (magicClockHighScoreText != null)
        {
            int score = PlayerPrefs.GetInt(magicClockKey, 0);
            magicClockHighScoreText.text = "High Score: " + score.ToString();
        }

        if (appleHighScoreText != null)
        {
            int score = PlayerPrefs.GetInt(appleKey, 0);
            appleHighScoreText.text = "High Score: " + score.ToString();
        }
    }
}
