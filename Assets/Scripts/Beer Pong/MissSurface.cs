using UnityEngine;

public class MissSurface : MonoBehaviour
{
   [SerializeField] private AudioFeedback audioFeedback;
   [SerializeField] private string ballTag ="Ball";

    private void OnCollisionEnter(Collision collision)
    {
        GameObject other = collision.rigidbody != null ? collision.rigidbody.gameObject : collision.gameObject;
        if(!other.CompareTag(ballTag)) return;

        audioFeedback.PlayBuzz();
    }

}

//Potentielt add noget cooldown 
