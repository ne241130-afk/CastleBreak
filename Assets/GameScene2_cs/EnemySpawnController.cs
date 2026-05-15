using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class EnemySpawnController : MonoBehaviour
{
    [SerializeField] private GameObject commonEnemyPrefab;
    [SerializeField] private GameObject rareEnemyPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform playerTarget;
    [SerializeField] private PlayerHealth sourcePlayer;
    [SerializeField] private CastleHealth2 sourceCastle;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField, Range(0f, 1f)] private float rareSpawnChance = 0.15f;
    [SerializeField] private TMP_Text statusText;


    private float timer;
    private readonly List<GameObject> spawnedEnemies = new List<GameObject>();

    private void Start()
    {
        UpdateStatusText();
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer < spawnInterval)
        {
            return;
        }

        timer = 0f;
        if (sourceCastle != null && sourceCastle.IsCollapsed)
        {
            return;
        }

        if (sourcePlayer != null && sourcePlayer.IsDead)
        {
            return;
        }

        SpawnEnemy(commonEnemyPrefab);

        if (Random.value <= rareSpawnChance)
        {
            SpawnEnemy(rareEnemyPrefab);
        }
    }

    public void IncreaseSpawnFrequency()
    {
        spawnInterval = Mathf.Max(0.5f, spawnInterval - 0.5f);
        UpdateStatusText();
    }

    public void DecreaseSpawnFrequency()
    {
        spawnInterval = Mathf.Min(10f, spawnInterval + 0.5f);
        UpdateStatusText();
    }

    public void IncreaseRareFrequency()
    {
        rareSpawnChance = Mathf.Clamp01(rareSpawnChance + 0.05f);
        UpdateStatusText();
    }

    public void DecreaseRareFrequency()
    {
        rareSpawnChance = Mathf.Clamp01(rareSpawnChance - 0.05f);
        UpdateStatusText();
    }

    private void SpawnEnemy(GameObject prefab)
    {
        if (prefab == null || spawnPoint == null)
        {
            return;
        }

        GameObject enemy = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        spawnedEnemies.Add(enemy);

        EnemyMover mover = enemy.GetComponent<EnemyMover>();
        if (mover != null)
        {
            mover.SetTarget(playerTarget);
        }
    }

    public void ResetSpawner()
    {
        timer = 0f;
        for (int i = spawnedEnemies.Count - 1; i >= 0; i--)
        {
            if (spawnedEnemies[i] != null)
            {
                Destroy(spawnedEnemies[i]);
            }
        }

        spawnedEnemies.Clear();
        UpdateStatusText();
    }

    private void UpdateStatusText()
    {
        if (statusText == null)
        {
            return;
        }

        int rarePercent = Mathf.RoundToInt(rareSpawnChance * 100f);
        statusText.text = $"Spawn: {spawnInterval:0.0}s  Rare: {rarePercent}%";
    }
}