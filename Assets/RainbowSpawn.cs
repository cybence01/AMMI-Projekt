using UnityEngine;

public class RainbowSpawn : MonoBehaviour
{
    [SerializeField] private GameObject rainbowCupObject;
    [SerializeField] private Vector3 spawnPosition;
    [SerializeField] private float colorCycleSpeed = 0.25f;

    private GameObject spawnedCup;

    private void OnEnable()
    {
        ScoreManager.AllCupsScored += SpawnRainbowCup;
    }

    private void OnDisable()
    {
        ScoreManager.AllCupsScored -= SpawnRainbowCup;
    }

    private void SpawnRainbowCup()
    {
        if (spawnedCup != null)
        {
            return;
        }

        if (rainbowCupObject == null)
        {
            Debug.LogError("[RainbowSpawn] Assign the hidden rainbow cup scene object.", this);
            return;
        }

        spawnedCup = rainbowCupObject;
        spawnedCup.transform.position = spawnPosition;
        spawnedCup.transform.rotation = Quaternion.identity;
        spawnedCup.SetActive(true);

        RainbowSpawn spawnedSpawner = spawnedCup.GetComponent<RainbowSpawn>();
        if (spawnedSpawner != null)
        {
            spawnedSpawner.enabled = false;
        }

        RainbowColor rainbowColor = spawnedCup.GetComponent<RainbowColor>();
        if (rainbowColor == null)
        {
            rainbowColor = spawnedCup.AddComponent<RainbowColor>();
        }

        rainbowColor.cycleSpeed = colorCycleSpeed;
    }
}

public class RainbowColor : MonoBehaviour
{
    [HideInInspector] public float cycleSpeed;

    private Renderer[] renderers;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
    }

    private void Update()
    {
        Color rainbowColor = Color.HSVToRGB(
            Mathf.Repeat(Time.time * cycleSpeed, 1f),
            1f,
            1f);

        foreach (Renderer objectRenderer in renderers)
        {
            objectRenderer.material.color = rainbowColor;
        }
    }
}
