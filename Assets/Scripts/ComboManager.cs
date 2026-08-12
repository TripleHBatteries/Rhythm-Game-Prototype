using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComboManager : MonoBehaviour
{
    public static ComboManager Instance;
    public AudioSource hitSFX;
    public TMPro.TextMeshPro comboText;
    static int comboScore;
    // Start is called before the first frame update
    void Start()
    {
        Instance = this;
        comboScore = 0;
    }

    public static void Hit()
    {
        comboScore += 1;
        Instance.hitSFX.Play();
    }

    public static void Miss()
    {
        comboScore = 0;
    }

    // Update is called once per frame
    void Update()
    {
        comboText.text = "Combo: " + comboScore.ToString();
    }
}
