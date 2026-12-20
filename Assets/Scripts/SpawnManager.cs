using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [System.Serializable]
    public struct ObstacleSpawnData
    {
        public GameObject prefab;
        public float spawnY;
        public float rewardY;
    }

    [SerializeField] private ObstacleSpawnData[] obstacles;
    [SerializeField] private GameObject rewardPrefab;
    [SerializeField] private Vector3 spawnPosition = new Vector3(25, 0, 0);

    [SerializeField] private float startDelay = 1f;
    [SerializeField] private float repeatRate = 2f;

    [SerializeField][Range(0f, 1f)] private float rewardSpawnChance = 0.6f;

    private PlayerController playerControllerScript;
    private GameManager gameManager; 
    private int obstaclesSpawned = 0; 

    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        InvokeRepeating("SpawnObstacle", startDelay, repeatRate);
    }

    void SpawnObstacle()
    {
        if (obstacles.Length == 0) return;

        if (obstaclesSpawned >= 20) return;

        if (playerControllerScript.gameOver == false)
        {
            int index = Random.Range(0, obstacles.Length);

            Vector3 finalSpawnPos = new Vector3(spawnPosition.x, obstacles[index].spawnY, spawnPosition.z);
            Instantiate(obstacles[index].prefab, finalSpawnPos, obstacles[index].prefab.transform.rotation);

            if (rewardPrefab != null && Random.value <= rewardSpawnChance)
            {
                Vector3 rewardPos = new Vector3(spawnPosition.x, obstacles[index].rewardY, spawnPosition.z);
                Instantiate(rewardPrefab, rewardPos, rewardPrefab.transform.rotation);
            }

            obstaclesSpawned++;

            if (obstaclesSpawned == 20)
            {
                Invoke("CheckWinCondition", 6f);
            }
        }
    }

    void CheckWinCondition()
    {
        if (playerControllerScript.gameOver == false)
        {
            gameManager.ShowVictory();
        }
    }
}