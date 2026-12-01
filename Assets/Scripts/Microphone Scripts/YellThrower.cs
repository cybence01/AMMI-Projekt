using System.Collections.Generic;
using UnityEngine;

public class YellThrower : MonoBehaviour
{
    [Header("References")]
    public Tuner tuner;
    public Transform spawnPoint;
    public Transform aimTransform;
    public Rigidbody ballPrefab;

    [Header("Yell detection (dBFS, negative values)")]
    public float yellThresholdDB = -30f;
    public float endSilenceTime = 0.2f;
    public float minYellTime = 0.1f;

    [Header("dB = power")]
    public float minDB = -30f;
    public float maxDB = -8f;
    public float minSpeed = 2f;
    public float maxSpeed = 8f;

    [Header("Aim")]
    public float upwardOffsetDegrees = 0f;

    [Header("Respawn")]
    public float respawnDelay = 1.5f;
    public float ballLifeTime = 8f;

    Rigidbody ball;
    readonly List<Rigidbody> thrown = new List<Rigidbody>();
    bool yelling;
    float yellTime;
    float silenceTime;
    float peakDB;

    void OnEnable()
    {
        if (spawnPoint == null || ballPrefab == null)
        {
            Debug.LogError("YellThrower: assign Spawn Point and Ball Prefab in the Inspector.");
            enabled = false;
            return;
        }

        if (aimTransform == null && Camera.main != null)
            aimTransform = Camera.main.transform;

        yelling = false;
        if (ball == null) SpawnBall();
    }

    void OnDisable()
    {
        CancelInvoke();

        // remove balls still in flight so they don't linger in normal mode
        foreach (var b in thrown)
            if (b != null) Destroy(b.gameObject);
        thrown.Clear();
    }

    void Update()
    {
        if (ball == null || tuner == null) return;

        float dB = 20f * Mathf.Log10(Mathf.Max(tuner.CurrentLoudness, 1e-6f));

        if (dB > yellThresholdDB)
        {
            if (!yelling)
            {
                yelling = true;
                yellTime = 0f;
                peakDB = dB;
            }
            yellTime += Time.deltaTime;
            silenceTime = 0f;
            peakDB = Mathf.Max(peakDB, dB);
        }
        else if (yelling)
        {
            silenceTime += Time.deltaTime;
            if (silenceTime >= endSilenceTime)
            {
                if (yellTime >= minYellTime) Throw();
                yelling = false;
            }
        }
    }

    void SpawnBall()
    {
        ball = Instantiate(ballPrefab, spawnPoint.position, spawnPoint.rotation, spawnPoint);
        ball.transform.localPosition = Vector3.zero;
        ball.isKinematic = true;
        ball.useGravity = false;
    }

    void Throw()
    {
        float power = Mathf.InverseLerp(minDB, maxDB, peakDB);
        float speed = Mathf.Lerp(minSpeed, maxSpeed, power);

        Vector3 dir = aimTransform.forward;
        if (upwardOffsetDegrees != 0f)
            dir = Quaternion.AngleAxis(-upwardOffsetDegrees, aimTransform.right) * dir;

        ball.transform.SetParent(null);
        ball.isKinematic = false;
        ball.useGravity = true;
        ball.linearVelocity = dir * speed;

        Destroy(ball.gameObject, ballLifeTime);
        thrown.Add(ball);
        ball = null;
        Invoke(nameof(SpawnBall), respawnDelay);
    }
}