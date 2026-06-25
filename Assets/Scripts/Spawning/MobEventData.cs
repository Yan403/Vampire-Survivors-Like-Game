using UnityEngine;

[CreateAssetMenu(fileName = "Mob Event Data", menuName = "2D Top-Down Rogue-lite/Event Data/Mob")]
public class MobEventData : EventData
{
    [Header("Mob Data")]
    [Range(0f, 360f)] public float possibleAngles = 360f;
    [Min(0)] public float spawnRadius = 2f, spawnDistance = 20f;

    public override bool Activate(PlayerStats player = null)
    {
        // Only activate this if the player is present.
        if (player)
        {
            // Spawn a mob outside of the screen and move it towards the player.
            float randomAngle = Random.Range(0, possibleAngles) * Mathf.Deg2Rad;
            foreach (GameObject o in GetSpawns())
            {
                Vector3 spawnPosition = player.transform.position + new Vector3(
                    (spawnDistance + Random.Range(-spawnRadius, spawnRadius)) * Mathf.Cos(randomAngle),
                    (spawnDistance + Random.Range(-spawnRadius, spawnRadius)) * Mathf.Sin(randomAngle),
                    0f);
                Instantiate(o, spawnPosition, Quaternion.identity);
            }
            return true;
        }
        return false;
    }
}
