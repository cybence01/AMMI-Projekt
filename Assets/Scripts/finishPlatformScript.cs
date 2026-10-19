using UnityEngine;

public class FinishPlatform : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SpeedrunTimer.Instance.StopTimer();
        }
    }
}