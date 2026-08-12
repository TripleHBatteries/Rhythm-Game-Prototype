using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JudgementCounter : MonoBehaviour
{
    public static JudgementCounter Instance;

    public int perfectCount = 0;
    public int goodCount = 0;
    public int okCount = 0;
    public int missCount = 0;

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

    public void RegisterJudgement(string type)
    {
        switch (type)
        {
            case "Perfect":
                perfectCount++;
                break;
            case "Good":
                goodCount++;
                break;
            case "OK":
                okCount++;
                break;
            case "Miss":
                missCount++;
                break;
        }
    }
}
