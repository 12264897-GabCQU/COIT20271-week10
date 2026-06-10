using System.Collections;
using UnityEngine;

public class EnemySpawner: MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;

    private void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            float x = Random.Range(-5f, 5f); // Radius around the spawner to spawn enemies
            float z = Random.Range(-5f, 5f);
            Vector3 spawnPosition = new Vector3(x, 1f, z); // Spawn slightly above the ground
            Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            yield return new WaitForSeconds(2f);
        }
    }
    
}
