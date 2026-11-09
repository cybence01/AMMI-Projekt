using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class Tuner : MonoBehaviour
{

    [Header("UI")]
    [SerializeField] private TMP_Text pitchText;

    [Header("Microphone")]
    [SerializeField] private int sampleRate = 44100;
    [SerializeField] private int bufferSize = 2048;

    [Header("Detection")]
    [SerializeField] private float minFrequency = 80f;
    [SerializeField] private float maxFrequency = 1000f;
    [SerializeField] private float loudnessThreshold = 0.01f;  //Undgår stilhed
    [SerializeField] private float yinThreshold = 0.15f; // YIN-algorithmen. Læs op på dette
    [SerializeField, Range(0f,1f)] private float smoothing = 0.3f;
    
    // Andre scripts gør brug af disse
    public float CurrentPitch { get; private set; }
    public float CurrentLoudness { get; private set;}
    public string CurrentNote {get; private set;}

    private AudioClip micClip;
    private string device;
    private float[] buffer;
    private float[] diff;

    private static readonly string[] NoteNames = 
    { "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B" };

    // Start is called onSece before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("No microphone found");
            enabled = false;
            return;
        }

        device = Microphone.devices[0];
        micClip = Microphone.Start(device, true, 1, sampleRate);
        buffer = new float [bufferSize];
        diff = new float[bufferSize / 2];
    }

    // Update is called once per frame
    void Update()
    {
        if (micClip == null) return;

        int pos = Microphone.GetPosition(device);
        if (pos < bufferSize) return;

        micClip.GetData(buffer, pos - bufferSize);

        CurrentLoudness = ComputeRMS(buffer);

        float detected = 0f;
        if (CurrentLoudness > loudnessThreshold)
            detected = DetectPitch(buffer);

        //Smooth, but jump to a new note after silence
        if (detected <= 0f) CurrentPitch = 0f;
        else if (CurrentPitch <= 0f) CurrentPitch = detected;
        else CurrentPitch = Mathf.Lerp(CurrentPitch, detected, 1f - smoothing);

        CurrentNote = CurrentPitch > 0f ? FrequencyToNote(CurrentPitch, out float cents) : "-";

        if (pitchText != null)
        {
            pitchText.text = CurrentPitch > 0f
            ? $"{CurrentPitch:F1} Hz\n{CurrentNote}\nLoudness {CurrentLoudness:F3}"
                : $"-- Hz\nLoudness {CurrentLoudness:F3}";
        }

        float ComputeRMS(float[] samples) //Bruges til YIN-algorithmen RMS=Root Mean Squared
        {
            float sum = 0f;
            for (int i = 0; i < samples.Length; i++) sum += samples[i] * samples[i];
            return Mathf.Sqrt(sum / samples.Length);
        }

        //Bruger YIN algoritmen til at finde pitch
        float DetectPitch(float[] x)
        {
            int minLag = Mathf.Max(2, Mathf.FloorToInt(sampleRate / maxFrequency));
            int maxLag = Mathf.Min(diff.Length - 1, Mathf.CeilToInt(sampleRate / minFrequency));
            int window = x.Length / 2;

            //Step 1: differense funktionen
            for (int tau = 1; tau <= maxLag; tau++)
            {
                float sum = 0f;
                for (int j = 0; j < window; j++)
                {
                    float d = x[j] - x[j + tau];
                    sum += d * d;
                }
                diff[tau] = sum;
            }

            //Step 2: Cumulative mean normalised difference
            float running = 0f;
            diff[0] = 1f;
            for (int tau = 1; tau <= maxLag; tau++)
            {
                running += diff[tau];
                diff[tau] = running > 0f ? diff[tau] * tau / running : 1f;
            }

            //Step 3: Første dyk under det satte threshold
            int best = -1;
            for (int tau = minLag; tau < maxLag; tau++)
            {
                if (diff[tau] < yinThreshold)
                {
                    while (tau + 1 < maxLag && diff[tau + 1] < diff[tau]) tau++;
                    best = tau;
                    break;
                }
            }
            if (best < 0) return 0f;

            //Step 4: Parabolic interpolation for sub-sample accuracy
            float refined = best;
            if (best > 1 && best < maxLag - 1)
            {
                float a = diff[best - 1], b = diff[best], c = diff[best + 1];
                float denom = a - 2f * b + c;
                if (Mathf.Abs(denom) > 1e-6f) refined = best + 0.5f * (a - c) / denom;
            }
            return sampleRate / refined;
        }

        string FrequencyToNote(float freq, out float cents)
        {
            float midi = 69f + 12f * Mathf.Log(freq / 440f, 2f);
            int rounded = Mathf.RoundToInt(midi);
            cents = (midi - rounded) * 100f;
            int octave = rounded / 12 - 1;
            return NoteNames[((rounded % 12) + 12) % 12] + octave;
        }

        void OnDestroy()
        {
            if (device != null && Microphone.IsRecording(device))
                Microphone.End(device);
        }
    }
}
