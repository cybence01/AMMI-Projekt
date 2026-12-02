using Unity.VisualScripting;
using UnityEngine;

public class AudioFeedback : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource; 
    [SerializeField] private AudioClip dripSound;
    [SerializeField] private AudioClip buzzSound;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    private void OnEnable() => ScoreManager.PointAdded += PlayDrip;
    private void OnDisable() => ScoreManager.PointAdded -= PlayDrip;

    private void PlayDrip()
    {
        audioSource.PlayOneShot(dripSound, volume);
        HapticFeedback.Instance.PlayPoint();
    } 
    public void PlayBuzz()
    {
        audioSource.PlayOneShot(buzzSound, volume);
        HapticFeedback.Instance.PlayBuzz();
    }
}
