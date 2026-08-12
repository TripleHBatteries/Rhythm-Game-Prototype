using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Melanchall.DryWetMidi.Interaction;


public class Lane : MonoBehaviour
{
    public Melanchall.DryWetMidi.MusicTheory.NoteName noteRestriction;
    public KeyCode[] inputs;
    public GameObject notePrefab;
    List<Note> notes = new List<Note>();
    public List<double> timeStamps = new List<double>();

    int spawnIndex = 0;
    int inputIndex = 0;

    public float perfectThreshold = 0.01f; // seconds
    public float goodThreshold = 0.05f;    // seconds
    public float okThreshold = 0.1f;    // seconds

    public void SetTimeSteps(Melanchall.DryWetMidi.Interaction.Note[] array)
    {
        foreach (var note in array)
        {
            if (note.NoteName == noteRestriction)
            {
                var metricTimeSpan = TimeConverter.ConvertTo<MetricTimeSpan>(note.Time, SongManager.midiFile.GetTempoMap());
                timeStamps.Add((double)metricTimeSpan.Minutes * 60f + metricTimeSpan.Seconds + (double)metricTimeSpan.Milliseconds / 1000f);
            }
        }
    }

    void Update()
    {
        if (spawnIndex < timeStamps.Count)
        {
            if (SongManager.GetAudioSourceTime() >= timeStamps[spawnIndex] - SongManager.Instance.noteTime)
            {
                // Use the lane's transform.position for instantiation
                var note = Instantiate(notePrefab, transform.position, Quaternion.identity, transform);
                notes.Add(note.GetComponent<Note>());
                note.GetComponent<Note>().assignedTime = (float)timeStamps[spawnIndex];
                spawnIndex++;
            }
        }
        if (inputIndex < timeStamps.Count)
        {
            double timeStamp = timeStamps[inputIndex];
            double marginOfError = SongManager.Instance.marginOfError;
            double audioTime = SongManager.GetAudioSourceTime() - (SongManager.Instance.inputDelayInMilliseconds / 1000.0);

            foreach (var key in inputs)
            {
                if (Input.GetKeyDown(key))
                {
                    double hitOffset = Math.Abs(audioTime - timeStamp);
                    if (hitOffset < perfectThreshold)
                    {
                        Hit();
                        ScoreManager.Instance.AddScore(100);
                        ScoreJudger.Instance.JudgeScore("Perfect", transform.position);
                        JudgementCounter.Instance.RegisterJudgement("Perfect");
                        print($"Perfect hit on {inputIndex} note");
                        notes[inputIndex].TriggerHitAnimation();
                        inputIndex++;
                    }
                    else if (hitOffset < goodThreshold)
                    {
                        Hit();
                        ScoreManager.Instance.AddScore(50);
                        ScoreJudger.Instance.JudgeScore("Good", transform.position);
                        JudgementCounter.Instance.RegisterJudgement("Good");
                        print($"Good hit on {inputIndex} note");
                        notes[inputIndex].TriggerHitAnimation();
                        inputIndex++;
                    }
                    else if (hitOffset < okThreshold)
                    {
                        Hit();
                        ScoreJudger.Instance.JudgeScore("OK", transform.position);
                        JudgementCounter.Instance.RegisterJudgement("OK");
                        print($"OK hit on {inputIndex} note");
                        notes[inputIndex].TriggerHitAnimation();
                        inputIndex++;
                    }
                }
            }
            if (timeStamp + marginOfError <= audioTime)
            {
                Miss();
                ScoreJudger.Instance.JudgeScore("Miss", transform.position);
                JudgementCounter.Instance.RegisterJudgement("Miss");
                print($"Missed note at index {inputIndex}");
                inputIndex++;
            }
        }
    }

    private void Hit()
    {
        // Implement hit logic here, e.g., scoring, visual effects, etc.
        ComboManager.Hit();
        Debug.Log("Hit successful!");
    }

    private void Miss()
    {
        // Implement miss logic here, e.g., scoring, visual effects, etc.
        ComboManager.Miss();
        Debug.Log("Missed note!");
    }
}