using UnityEngine;
using TMPro;
using System;

public class SpeedrunTimer : MonoBehaviour
{
    public static SpeedrunTimer Instance; 

    public TextMeshProUGUI[] timerTexts; 

    private float elapsedTime = 0f;
    private bool isTiming = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        isTiming = true; 
    }

    private void Update()
    {
        if (isTiming)
        {
            elapsedTime += Time.deltaTime;
            TimeSpan time = TimeSpan.FromSeconds(elapsedTime);
            string timeString = time.ToString(@"mm\:ss\.ff"); 

            // Update every text object in the array
            foreach (var textObj in timerTexts)
            {
                if (textObj != null)
                {
                    textObj.text = timeString;
                }
            }
        }
    }

    public void StopTimer()
    {
        isTiming = false;

        // Turn all texts green
        foreach (var textObj in timerTexts)
        {
            if (textObj != null)
            {
                textObj.color = Color.green;
            }
        }
    }
}