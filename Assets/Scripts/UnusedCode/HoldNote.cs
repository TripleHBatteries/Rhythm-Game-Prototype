using UnityEngine;

public class HoldNote : Note
{
    public float holdDuration;
    private LineRenderer lineRenderer;

    private KeyCode assignedKey;
    private bool isHolding = false;
    private bool isReleased = false;
    private bool holdComplete = false;

    private double holdStartAudioTime = -1f;
    private double heldTime = 0;

    private float perfectThreshold = 1.0f;
    private float goodThreshold = 0.8f;
    private float okThreshold = 0.5f;

    protected override void Start()
    {
        base.Start();
        lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer == null)
        {
            Debug.LogError("HoldNote requires a LineRenderer component!");
        }
        SetupLineRenderer();
    }

    public void SetAssignedKey(KeyCode key)
    {
        assignedKey = key;
    }

    public override void TriggerHit()
    {
        isHit = true;
        isHolding = true;
        isReleased = false;
        ComboManager.Hit();

        // Hold must be tracked from when the note was SCHEDULED to begin
        holdStartAudioTime = assignedTime;
    }


    protected override void Update()
    {
        base.Update();

        UpdateLineRenderer();

        if (isHit && !holdComplete)
        {
            if (!isReleased && Input.GetKey(assignedKey))
            {
                heldTime = SongManager.GetAudioSourceTime() - holdStartAudioTime;

                if (heldTime >= holdDuration)
                {
                    FinishHold(heldTime);
                }
            }
            else if (!isReleased) // player released early
            {
                heldTime = SongManager.GetAudioSourceTime() - holdStartAudioTime;
                isReleased = true;
                FinishHold(heldTime);
            }
        }
    }

    private void FinishHold(double timeHeld)
    {
        if (holdComplete) return;
        holdComplete = true;

        float ratio = (float)(timeHeld / holdDuration);
        Debug.Log($"[HoldNote] Held for {timeHeld:F2}s / {holdDuration:F2}s ({ratio:P0})");

        if (ratio >= perfectThreshold)
        {
            ScoreManager.Instance.AddScore(100);
            ScoreJudger.Instance.JudgeScore("Perfect", transform.position);
            JudgementCounter.Instance.RegisterJudgement("Perfect");
        }
        else if (ratio >= goodThreshold)
        {
            ScoreManager.Instance.AddScore(50);
            ScoreJudger.Instance.JudgeScore("Good", transform.position);
            JudgementCounter.Instance.RegisterJudgement("Good");
        }
        else if (ratio >= okThreshold)
        {
            ScoreManager.Instance.AddScore(25);
            ScoreJudger.Instance.JudgeScore("OK", transform.position);
            JudgementCounter.Instance.RegisterJudgement("OK");
        }
        else
        {
            ScoreJudger.Instance.JudgeScore("Miss", transform.position);
            JudgementCounter.Instance.RegisterJudgement("Miss");
            ComboManager.Miss();
        }

        TriggerHitAnimation();
    }

    private void SetupLineRenderer()
    {
        if (lineRenderer != null)
        {
            lineRenderer.positionCount = 2;
            lineRenderer.startWidth = 0.2f;
            lineRenderer.endWidth = 0.2f;
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        }
    }

    private void UpdateLineRenderer()
{
    if (lineRenderer == null) return;

    float xPos = transform.parent.position.x;
    float yCurrent = transform.position.y;

    double currentAudioTime = SongManager.GetAudioSourceTime();
    double noteSpawnAbsoluteTime = assignedTime - SongManager.Instance.noteTime;
    double noteTotalTravelDuration = SongManager.Instance.noteTime * 2;

    double absoluteTimeAtLineTop = assignedTime + holdDuration - SongManager.Instance.noteTime;
    float tForLineTop = (float)((absoluteTimeAtLineTop - currentAudioTime) / noteTotalTravelDuration);

    // Clamp t to [0,1] to avoid invalid values that make the line disappear
    tForLineTop = Mathf.Clamp01(tForLineTop);

    float yTopFull = Mathf.Lerp(SongManager.Instance.noteSpawnY, SongManager.Instance.noteDespawnY, tForLineTop);

    float shrinkRatio = 1f;

    if (isHolding)
    {
        double held = currentAudioTime - holdStartAudioTime;
        shrinkRatio = Mathf.Clamp01(1f - ((float)held / holdDuration));
    }

    float yTopShrunk = Mathf.Lerp(yCurrent, yTopFull, shrinkRatio);

    // Prevent the line from visually collapsing
    if (Mathf.Abs(yTopShrunk - yCurrent) < 0.05f)
    {
        yTopShrunk = yCurrent + 0.05f;
    }

    lineRenderer.SetPosition(0, new Vector3(xPos, yCurrent, 0));
    lineRenderer.SetPosition(1, new Vector3(xPos, yTopShrunk, 0));
}
}
