using UnityEngine;

public class Cup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out Ball ball) || !ball.TryResolve()) return;

        GameFeedback.Instance.PlayHit(transform.position);
        Destroy(ball.gameObject, 0.1f);
        gameObject.SetActive(false);
        // ScoreManager.Instance.AddPoint();  // hook up your score here
    }
}
