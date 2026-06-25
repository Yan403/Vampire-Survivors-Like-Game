using UnityEngine;
using System.Collections.Generic;
using System.Collections;

[System.Obsolete("Replaced by the Spawn Manager")]
public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public string WaveName;
        public List<EnemyGroup> EnemyGroups; //A list of groups of enemies to spawn in this wave
        public List<int> EnemyCount; //The number of enemies to spawn in this wave
        public int WaveQuota; //The total number of enemies to spawn in this wave
        public float SpawnInterval; //The interval at which to spawn enemies
        public int SpawnCount; //The number of enemies already spawned in this wave
    }

    [System.Serializable]
    public class EnemyGroup
    {
        public string EnemyName;
        public int EnemyCount; //The number of enemies to spawn in this wave
        public int SpawnCount; //The number of enemies of this type already spawned in this wave
        public GameObject EnemyPrefab;
    }

    public List<Wave> Waves; //A list of all the waves in the game 
    public int CurrentWaveCount; //The index of the current wave [Remember, a list starts from 0]

    [Header("Spawner Attributes")]
    float SpawnTimer; //Timer use to determine when to spawn the next enemy
    public int EnemiesAlive;
    public int MaxEnemiesAllowed; //The maxium number of enemies allowed on the map at once
    public bool MaxEnemiesReached = false; //A flag indicating if the maximum number of enemies has been reached
    public float WaveInterval; //The interval between each wave
    bool IsWaveActive = false;

    [Header("Spawn Positions")]
    public List<Transform> RelativeSpawnPoints; //A list to store all the relative spawn points of enemies;


    Transform Player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = FindAnyObjectByType<PlayerStats>().transform;
        CalculateWaveQuota();
    }

    // Update is called once per frame
    void Update()
    {
        //Check if the wave has ended and the next wave should start
        if(CurrentWaveCount < Waves.Count && Waves[CurrentWaveCount].SpawnCount == 0 && !IsWaveActive) 
        {
            StartCoroutine(BeginNextWave());
        }

        SpawnTimer += Time.deltaTime;

        //Check if it's time to spawn the next enemy
        if(SpawnTimer >= Waves[CurrentWaveCount].SpawnInterval)
        {
            SpawnTimer = 0;
            SpawnEnemies();
        }
    }
    IEnumerator BeginNextWave()
    {
        IsWaveActive = true;

        //Wave for 'WaveInterval' seconds before starting the next wave
        yield return new WaitForSeconds(WaveInterval);

        //If there are more waves to start after the current wave, move on to the next wave
        if(CurrentWaveCount < Waves.Count - 1)
        {
            IsWaveActive = false;
            CurrentWaveCount++;
            CalculateWaveQuota();
        }
    }

    void CalculateWaveQuota()
    {
        int CurrentWaveQuota = 0;
        foreach(var enemyGroup in Waves[CurrentWaveCount].EnemyGroups)
        {
            CurrentWaveQuota += enemyGroup.EnemyCount;
        }

        Waves[CurrentWaveCount].WaveQuota = CurrentWaveQuota;
    }

    /// <summary>
    /// This method will stop spawning enemies if the amount of enemies on the map is maximum
    /// The method will only spawn enemies in a particular wave until it is time for the next wave's enemies to be spawned
    /// </summary>
    void SpawnEnemies()
    {
        //Check if the minimum number of enemies in the wave have been spawned
        if (Waves[CurrentWaveCount].SpawnCount < Waves[CurrentWaveCount].WaveQuota && !MaxEnemiesReached)
        {
            //Spawn each type of enemy until the quota is filled
           foreach(var enemyGroup in Waves[CurrentWaveCount].EnemyGroups)
            {
                //Check if the minimum number of enemies of this type have been spawned
                if (enemyGroup.SpawnCount < enemyGroup.EnemyCount)
                {
                    //Spawn the enemy at a random position cloe to the player 
                    Instantiate(enemyGroup.EnemyPrefab, Player.position + RelativeSpawnPoints[Random.Range(0, RelativeSpawnPoints.Count)].position, Quaternion.identity);

                    enemyGroup.SpawnCount++;
                    Waves[CurrentWaveCount].SpawnCount++;
                    EnemiesAlive++;

                    //Limit the number of enemies that can be spawned at once
                    if (EnemiesAlive >= MaxEnemiesAllowed)
                    {
                        MaxEnemiesReached = true;
                        return;
                    }
                }
            }
        }
    }

    //Call this function when an enemy is killed
    public void OnEnemyKilled()
    {
        //Decrement the number of enemies alive
        EnemiesAlive--;

        //Reset the MaxEnemiesReached flag if the number of enemies alive has dropped below the maximum amount
        if (EnemiesAlive < MaxEnemiesAllowed)
        {
            MaxEnemiesReached = false;
        }
    }
}
