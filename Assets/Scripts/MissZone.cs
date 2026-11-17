using UnityEngine;

public class MissZone : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.collider.TryGetComponent(out Ball ball) || !ball.TryResolve()) return;

        GameFeedback.Instance.PlayMiss(collision.contacts[0].point);
        Destroy(ball.gameObject, 1f);
    }
}