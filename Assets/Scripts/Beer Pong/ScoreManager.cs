using UnityEngine;
using TMPro;
using System;
using UnityEngine.InputSystem;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public static event Action AllCupsScored;

    public int score = 0;
    public int maxCups = 4;
    [SerializeField] private bool enableTestCupKeys;
    
    public TextMeshProUGUI scoreText;
    public ParticleSystem confettiParticles;
    private readonly bool[] testCupsScored = new bool[4];

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateScoreDisplay();
    }

    void Update()
    {
        if (!enableTestCupKeys)
        {
            return;
        }

        for (int cupIndex = 0; cupIndex < testCupsScored.Length; cupIndex++)
        {
            if (Keyboard.current == null)
            {
                return;
            }

            bool pressed = cupIndex switch
            {
                0 => Keyboard.current.digit1Key.wasPressedThisFrame,
                1 => Keyboard.current.digit2Key.wasPressedThisFrame,
                2 => Keyboard.current.digit3Key.wasPressedThisFrame,
                3 => Keyboard.current.digit4Key.wasPressedThisFrame,
                _ => false
            };

            if (pressed)
            {
                ToggleTestCup(cupIndex);
            }
        }
    }

    private void ToggleTestCup(int cupIndex)
    {
        if (testCupsScored[cupIndex])
        {
            return;
        }

        testCupsScored[cupIndex] = true;
        AddPoint();
        Debug.Log($"[ScoreManager] Test cup {cupIndex + 1} activated.");
    }

    public static event System.Action PointAdded;
    public void AddPoint()
    {
        score++;
        UpdateScoreDisplay();
        PointAdded?.Invoke();

        // DIAGNOSTIC LOG 1: Tells us the exact math
        Debug.Log("[ScoreManager] Score is now: " + score + " | MaxCups is: " + maxCups);

        if (score >= maxCups)
        {
            Debug.Log("[ScoreManager] Threshold reached. Firing confetti!");
            if (confettiParticles != null) confettiParticles.Play();

            if (score == maxCups)
            {
                AllCupsScored?.Invoke();
            }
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