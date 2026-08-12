using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreJudger : MonoBehaviour
{
    public static ScoreJudger Instance;

    public GameObject perfectPrefab;
    public GameObject goodPrefab;
    public GameObject okPrefab;
    public GameObject missPrefab;

    private GameObject currentFeedback; // Reference to the current feedback prefab

    void Awake()
    {
        Instance = this;
    }

    public void JudgeScore(string type, Vector3 position)
    {
        GameObject prefab = null;
        switch (type)
        {
            case "Perfect":
                prefab = perfectPrefab;
                break;
            case "Good":
                prefab = goodPrefab;
                break;
            case "OK":
                prefab = okPrefab;
                break;
            case "Miss":
                prefab = missPrefab;
                break;
        }
        // Destroy the previous feedback instantly if it exists
        if (currentFeedback != null)
        {
            Destroy(currentFeedback);
        }
        if (prefab != null)
        {
            currentFeedback = Instantiate(prefab, transform.position, Quaternion.identity);
            Destroy(currentFeedback, 0.5f);
        }
    }
}
