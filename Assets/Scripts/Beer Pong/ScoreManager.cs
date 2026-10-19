using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public int score = 0;
    public int maxCups = 10;
    
    public TextMeshProUGUI scoreText;
    public ParticleSystem confettiParticles;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateScoreDisplay();
    }

    public void AddPoint()
    {
        score++;
        UpdateScoreDisplay();

        // DIAGNOSTIC LOG 1: Tells us the exact math
        Debug.Log("[ScoreManager] Score is now: " + score + " | MaxCups is: " + maxCups);

        if (score >= maxCups)
        {
            // DIAGNOSTIC LOG 2: Triggers if math says we hit 10
            Debug.Log("[ScoreManager] Threshold reached. Firing confetti!");
            if (confettiParticles != null) confettiParticles.Play();
        }
        else
        {
            // DIAGNOSTIC LOG 3: Triggers if math says we are under 10
            Debug.Log("[ScoreManager] Score is too low. Confetti should NOT be playing.");
        }
    }

    private void UpdateScoreDisplay()
    {
        if (scoreText != null) scoreText.text = score + "/" + maxCups + " cups hit";
    }
}