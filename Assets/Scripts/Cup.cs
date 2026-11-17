using UnityEngine;

public class Cup : MonoBehaviour
{
    [SerializeField] private GameObject cupRoot;

    private void Awake()
    {
        if (cupRoot == null) cupRoot = transform.parent.gameObject;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out Ball ball) || !ball.TryResolve()) return;

        GameFeedback.Instance.PlayHit(cupRoot.transform.position);
        Destroy(ball.gameObject, 0.1f);
        cupRoot.SetActive(false);
        // ScoreManager.Instance.AddPoint();
    }
}