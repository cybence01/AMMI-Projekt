using System.Collections;
using UnityEngine;
using TMPro;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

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
    [SerializeField] private float loudnessThreshold = 0.01f;
    [SerializeField] private float yinThreshold = 0.15f;
    [SerializeField, Range(0f, 1f)] private float smoothing = 0.3f;

    public float CurrentPitch { get; private set; }
    public float CurrentLoudness { get; private set; }
    public string CurrentNote { get; private set; }

    private AudioClip micClip;
    private string device;
    private float[] buffer;
    private float[] diff;
    private bool ready;

    private static readonly string[] NoteNames =
        { "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B" };

    private IEnumerator Start()
    {
        SetStatus("Requesting mic...");

#if UNITY_ANDROID && !UNITY_EDITOR
        if (!Permission.HasUserAuthorization(Permission.Microphone))
        {
            Permission.RequestUserPermission(Permission.Microphone);
            float timeout = 15f;
            while (!Permission.HasUserAuthorization(Permission.Microphone) && timeout > 0f)
            {
                timeout -= Time.unscaledDeltaTime;
                yield return null;
            }
            if (!Permission.HasUserAuthorization(Permission.Microphone))
            {
                SetStatus("Mic permission denied");
                yield break;
            }
        }
#endif
        yield return null; // device list can be filled a frame late

        if (Microphone.devices.Length == 0)
        {
            SetStatus("No microphone found");
            Debug.LogError("No microphone found");
            yield break;
        }

        device = PickDevice();
        Debug.Log("Mic devices: " + string.Join(", ", Microphone.devices) + " | using: " + device);

        micClip = Microphone.Start(device, true, 1, sampleRate);
        buffer = new float[bufferSize];
        diff = new float[bufferSize / 2];

        // wait until the mic is actually recording
        while (Microphone.GetPosition(device) <= 0) yield return null;

        ready = true;
    }

    private string PickDevice()
    {
        foreach (var d in Microphone.devices)
        {
            string n = d.ToLower();
            if (n.Contains("oculus") || n.Contains("quest") || n.Contains("meta")) return d;
        }
        return Microphone.devices[0];
    }

    private void SetStatus(string msg)
    {
        if (pitchText != null) pitchText.text = msg;
    }

    private void Update()
    {
        if (!ready) return;

        int pos = Microphone.GetPosition(device);
        if (pos < bufferSize) return;

        micClip.GetData(buffer, pos - bufferSize);
        CurrentLoudness = ComputeRMS(buffer);

        float detected = 0f;
        if (CurrentLoudness > loudnessThreshold)
            detected = DetectPitch(buffer);

        if (detected <= 0f) CurrentPitch = 0f;
        else if (CurrentPitch <= 0f) CurrentPitch = detected;
        else CurrentPitch = Mathf.Lerp(CurrentPitch, detected, 1f - smoothing);

        CurrentNote = CurrentPitch > 0f ? FrequencyToNote(CurrentPitch, out _) : "-";

        if (pitchText != null)
        {
            pitchText.text = CurrentPitch > 0f
                ? $"{CurrentPitch:F1} Hz\n{CurrentNote}\nLoudness {CurrentLoudness:F3}"
                : $"-- Hz\nLoudness {CurrentLoudness:F3}";
        }
    }

    private float ComputeRMS(float[] samples)
    {
        float sum = 0f;
        for (int i = 0; i < samples.Length; i++) sum += samples[i] * samples[i];
        return Mathf.Sqrt(sum / samples.Length);
    }

    private float DetectPitch(float[] x)
    {
        int minLag = Mathf.Max(2, Mathf.FloorToInt(sampleRate / maxFrequency));
        int maxLag = Mathf.Min(diff.Length - 1, Mathf.CeilToInt(sampleRate / minFrequency));
        int window = x.Length / 2;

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

        float running = 0f;
        diff[0] = 1f;
        for (int tau = 1; tau <= maxLag; tau++)
        {
            running += diff[tau];
            diff[tau] = running > 0f ? diff[tau] * tau / running : 1f;
        }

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

        float refined = best;
        if (best > 1 && best < maxLag - 1)
        {
            float a = diff[best - 1], b = diff[best], c = diff[best + 1];
            float denom = a - 2f * b + c;
            if (Mathf.Abs(denom) > 1e-6f) refined = best + 0.5f * (a - c) / denom;
        }
        return sampleRate / refined;
    }

    private string FrequencyToNote(float freq, out float cents)
    {
        float midi = 69f + 12f * Mathf.Log(freq / 440f, 2f);
        int rounded = Mathf.RoundToInt(midi);
        cents = (midi - rounded) * 100f;
        int octave = rounded / 12 - 1;
        return NoteNames[((rounded % 12) + 12) % 12] + octave;
    }

    private void OnDestroy()
    {
        if (device != null && Microphone.IsRecording(device))
            Microphone.End(device);
    }
}