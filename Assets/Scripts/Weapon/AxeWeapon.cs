using UnityEngine;

public class AxeWeapon : ProjectileWeapon
{
    protected override float GetSpawnAngle()
    {
        int Offset = CurrentAttackCount > 0 ? CurrentStats.Number - CurrentAttackCount : 0;
        return 90f - Mathf.Sign(Movement.LastMovedVector.x) * (5 * Offset);
    }
    protected override Vector2 GetSpawnOffset(float spawnAngle = 0)
    {
        return new Vector2(
            Random.Range(CurrentStats.SpawnVariance.xMin, CurrentStats.SpawnVariance.xMax),
            Random.Range(CurrentStats.SpawnVariance.yMin, CurrentStats.SpawnVariance.yMax));
    }
}
