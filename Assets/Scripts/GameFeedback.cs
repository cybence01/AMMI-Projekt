using Oculus.Haptics;
using UnityEngine;

public class GameFeedback : MonoBehaviour
{
    public static GameFeedback Instance { get; private set; }

    [Header("Audio")]
    [SerializeField] private AudioClip splashSound;
    [SerializeField] private AudioClip failSound;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    [Header("Haptics")]
    [SerializeField] private HapticClip splashHaptic;
    [SerializeField] private HapticClip failHaptic;
    [SerializeField] private Controller hapticController = Controller.Both;

    private HapticClipPlayer splashPlayer;
    private HapticClipPlayer failPlayer;

    private void Awake()
    {
        Instance = this;
        splashPlayer = new HapticClipPlayer(splashHaptic);
        failPlayer = new HapticClipPlayer(failHaptic);
    }

    public void PlayHit(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(splashSound, position, volume);
        splashPlayer.Play(hapticController);
    }

    public void PlayMiss(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(failSound, position, volume);
        failPlayer.Play(hapticController);
    }

    private void OnDestroy()
    {
        splashPlayer?.Dispose();
        failPlayer?.Dispose();
    }
}