using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class PowerUpSpawner : MonoBehaviour
{
    public GameObject powerUpPrefab;    // assign in Inspector
    public float spawnInterval = 5f;
    public int maxLivePowerUps = 5;

    private float _timer;

    [Obsolete("Obsolete")]
    void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= spawnInterval)
        {
            // cap live powerups
            if (GameObject.FindObjectsOfType<PowerUp>().Length < maxLivePowerUps)
                SpawnPowerUp();

            _timer = 0f;
        }
    }

    void SpawnPowerUp()
    {
        if (powerUpPrefab == null)
        {
            Debug.LogWarning("PowerUpSpawner: assign powerUpPrefab in Inspector.");
            return;
        }

        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("PowerUpSpawner: No MainCamera found (tag MainCamera).");
            return;
        }

        // Works for orthographic camera
        float camH = cam.orthographicSize;
        float camW = camH * cam.aspect;

        float x = Random.Range(cam.transform.position.x - camW + 0.5f, cam.transform.position.x + camW - 0.5f);
        float y = Random.Range(cam.transform.position.y - camH + 0.5f, cam.transform.position.y + camH - 0.5f);

        Vector3 pos = new Vector3(x, y, 0f);
        GameObject pu = Instantiate(powerUpPrefab, pos, Quaternion.identity);

        // preserve prefab scale and orientation
        pu.transform.localScale = powerUpPrefab.transform.localScale;
        pu.transform.rotation = powerUpPrefab.transform.rotation;

        Debug.Log($"PowerUp spawned at {pos}");
    }
}