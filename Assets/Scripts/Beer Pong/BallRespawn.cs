using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallRespawn : MonoBehaviour
{
    public Transform respawnPoint;
    [SerializeField] private float minimumY = 0f;
    private Rigidbody rb;

    private bool isScoring = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (respawnPoint == null)
        {
            GameObject rightHand = GameObject.Find("RightHand");
            if (rightHand != null)
            {
                respawnPoint = rightHand.transform;
            }
        }

        RespawnBall();
    }

    void Update()
    {
        if (transform.position.y < minimumY)
        {
            RespawnBall();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // This tells us what the ball actually hit
        Debug.Log("The ball collided with: " + collision.gameObject.name + " | Tag: " + collision.gameObject.tag);

        if (collision.gameObject.CompareTag("Floor"))
        {
            Debug.Log("Floor tag detected! Triggering respawn...");
            RespawnBall();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // We now check if the lock is FALSE before allowing a score
        if (other.CompareTag("CupTrigger") && !isScoring)
        {
            isScoring = true; 

            if (other.GetComponentInParent<RainbowColor>() != null)
            {
                GameTimer.Instance?.StopTimer();
            }
            
            if (other.transform.parent != null)
            {
                Destroy(other.transform.parent.gameObject);
            }
            
            //ScoreManager.instance.AddPoint();
            RespawnBall();
        }
    }

    public void RespawnBall()
    {
        if (respawnPoint != null)
        {
            transform.position = respawnPoint.position;

            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            
            // Unlock it so you can score on the next throw
            isScoring = false; 
        }
    }
}