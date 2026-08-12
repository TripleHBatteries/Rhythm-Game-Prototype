using System.Collections;
using UnityEngine;
using TMPro;

public class ResultsScreen : MonoBehaviour
{
    public static ResultsScreen Instance;
    public float delayBetweenStats = 0.5f;
    public float countDuration = 1.2f;

    public GameObject resultsPanel;
    public AudioSource resultsBGM;
    public TextMeshProUGUI perfectText;
    public TextMeshProUGUI goodText;
    public TextMeshProUGUI okText;
    public TextMeshProUGUI missText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI rankText;
    public GameObject restartButton;
    public GameObject menuButton;

    public AudioSource tickSource;
    public AudioClip tickSound;
    public float tickInterval = 0.05f;

    void Awake()
    {
        Instance = this;
        if (resultsPanel != null)
        {
            resultsPanel.SetActive(false);
        }
    }

    public void ShowResults()
    {
        if (resultsPanel != null)
        {
            resultsPanel.SetActive(true);
            resultsBGM.Play();
        }
        StartCoroutine(AnimateResults());

        if (restartButton != null)
            restartButton.SetActive(false);

        if (menuButton != null)
            menuButton.SetActive(false);
    }

    public IEnumerator AnimateResults()
    {
        yield return new WaitForSeconds(1f); // wipe animation time

        int perfect = JudgementCounter.Instance.perfectCount;
        int good = JudgementCounter.Instance.goodCount;
        int ok = JudgementCounter.Instance.okCount;
        int miss = JudgementCounter.Instance.missCount;
        int score = ScoreManager.Instance.GetScore();

        int totalNotes = perfect + good + ok + miss;

        float hitRate = (perfect + good + ok) / (float)totalNotes;
        float scoreRate = score / (float)(totalNotes * 100); // assuming 100 is max per note

        string finalRank = CalculateRank(hitRate, scoreRate);

        yield return StartCoroutine(CountUp(perfectText, perfect));
        yield return new WaitForSeconds(delayBetweenStats);

        yield return StartCoroutine(CountUp(goodText, good));
        yield return new WaitForSeconds(delayBetweenStats);

        yield return StartCoroutine(CountUp(okText, ok));
        yield return new WaitForSeconds(delayBetweenStats);

        yield return StartCoroutine(CountUp(missText, miss));
        yield return new WaitForSeconds(delayBetweenStats);

        rankText.text = ""; // hide rank initially

        yield return StartCoroutine(CountUp(scoreText, score));
        yield return new WaitForSeconds(delayBetweenStats);

        foreach (char c in finalRank)
        {
            rankText.text += c;
            yield return new WaitForSeconds(0.1f);
        }

        HighScoreManager highScore = HighScoreManager.Instance;
        if (highScore != null)
        {
            highScore.SaveHighScore(score);
        }

        SaveBestRank(finalRank);

        yield return new WaitForSeconds(2f);

        if (restartButton != null)
            restartButton.SetActive(true);

        if (menuButton != null)
            menuButton.SetActive(true);
    }

    private IEnumerator CountUp(TextMeshProUGUI text, int finalValue)
    {
        float elapsed = 0f;
        int current = 0;
        float nextTick = 0f;

        while (elapsed < countDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / countDuration;
            current = Mathf.RoundToInt(Mathf.Lerp(0, finalValue, t));
            text.text = current.ToString();

            if (elapsed >= nextTick)
            {
                tickSource.PlayOneShot(tickSound);
                nextTick += tickInterval;
            }

            yield return null;
        }

        text.text = finalValue.ToString(); // Final correction
    }

    private string CalculateRank(float hitRate, float scoreRate)
    {
        if (hitRate >= 1.00f && scoreRate >= 0.98f)
            return "S";
        else if (hitRate >= 0.95f && scoreRate >= 0.90f)
            return "A";
        else if (hitRate >= 0.90f && scoreRate >= 0.80f)
            return "B";
        else if (hitRate >= 0.80f && scoreRate >= 0.65f)
            return "C";
        else if (hitRate >= 0.50f || scoreRate >= 0.40f)
            return "D";
        else
            return "F";
    }

    private void SaveBestRank(string newRank)
    {
        string currentBest = PlayerPrefs.GetString("BestRank", "F");

        if (IsNewRankBetter(newRank, currentBest))
        {
            PlayerPrefs.SetString("BestRank", newRank);
            PlayerPrefs.Save();
            Debug.Log("New best rank saved: " + newRank);
        }
    }

    private bool IsNewRankBetter(string newRank, string currentBest)
    {
        string[] rankOrder = { "F", "D", "C", "B", "A", "S" };
        return System.Array.IndexOf(rankOrder, newRank) > System.Array.IndexOf(rankOrder, currentBest);
    }
}
