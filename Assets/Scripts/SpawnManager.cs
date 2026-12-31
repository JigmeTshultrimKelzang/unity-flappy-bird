using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("Spawn Config")]
    [SerializeField] private GameObject[] objectPrefabs;
    [SerializeField] private GameObject spawnPoint;
    [SerializeField] private float minSpawnTime;
    [SerializeField] private float maxSpawnTime;

    void Start()
    {
        StartCoroutine(nameof(SpawnRandomObject));
    }

    private IEnumerator SpawnRandomObject()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minSpawnTime, maxSpawnTime));

            if (GameManager.Instance.GameIsRunning())
            {
                int objectIndex = Random.Range(0, objectPrefabs.Length);
                Instantiate(objectPrefabs[objectIndex], spawnPoint.transform.position, objectPrefabs[objectIndex].transform.rotation);
            }
        }
    }
}
