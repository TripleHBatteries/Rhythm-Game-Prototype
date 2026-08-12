using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;
using System.IO;
using UnityEngine.Networking;

public class SongManager : MonoBehaviour
{
    public static SongManager Instance;
    public AudioSource audioSource;
    public Lane[] lanes;
    public float songDelayInSeconds;
    public double marginOfError; //in seconds
    public int inputDelayInMilliseconds;

    public string fileLocation;
    public float noteTime;
    public float noteSpawnY;
    public float noteTapY;
    public float noteDespawnY
    {
        get
        {
            return noteTapY - (noteSpawnY - noteTapY);
        }
    }

    public static MidiFile midiFile;

    void Start()
    {
        Instance = this;
        if (Application.streamingAssetsPath.StartsWith("https://") || Application.streamingAssetsPath.StartsWith("http://"))
        {
            StartCoroutine(ReadFromWeb());
        }
        else
        {
            ReadFromFile();
        }
    }

    private IEnumerator ReadFromWeb()
{
    using (UnityWebRequest www = UnityWebRequest.Get(Application.streamingAssetsPath + "/" + fileLocation))
    {
        www.downloadHandler = new DownloadHandlerBuffer(); // Ensure data is downloaded as a buffer
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("Error reading MIDI file: " + www.error);
        }
        else
        {
            byte[] results = www.downloadHandler.data;
            using (var stream = new MemoryStream(results))
            {
                try
                {
                    midiFile = MidiFile.Read(stream);
                    GetDataFromMidi();
                }
                catch (IOException e)
                {
                    Debug.LogError("Error reading MIDI stream: " + e.Message);
                }
            }
        }
    }
}

    private void ReadFromFile()
    {
        midiFile = MidiFile.Read(Application.streamingAssetsPath + "/" + fileLocation);
        GetDataFromMidi();
    }

    public void GetDataFromMidi()
    {
        var notes = midiFile.GetNotes();
        var array = new Melanchall.DryWetMidi.Interaction.Note[notes.Count];
        notes.CopyTo(array, 0);

        foreach (var lane in lanes)
        {
            lane.SetTimeSteps(array);
        }
        
        Invoke(nameof(StartSong), songDelayInSeconds);
    }

    public void StartSong()
    {
        audioSource.Play();
    }

    public static double GetAudioSourceTime()
    {
        return (double)Instance.audioSource.timeSamples / Instance.audioSource.clip.frequency;
    }

    void Update()
    {
        if(audioSource.isPlaying && audioSource.time >= audioSource.clip.length - 0.1f)
        {
            audioSource.Stop();
            ResultsScreen.Instance.ShowResults();
        }
    }
}
