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
    if (!other.CompareTag("Ball")) return;

    ScoreManager.instance.AddPoint();
    cupRoot.SetActive(false);

    BallRespawn respawn = other.GetComponentInParent<BallRespawn>();
    if (respawn != null) respawn.RespawnBall();   // normal ball: move it back
    else Destroy(other.gameObject);               // sound ball: YellThrower spawns a new one
}
}