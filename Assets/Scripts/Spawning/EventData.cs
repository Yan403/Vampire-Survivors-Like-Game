using UnityEngine;

public abstract class EventData : SpawnData
{
    [Header("Event Data")]
    [Range(0f, 1f)] public float probability = 1f; // Whether this event occurs.
    [Range(0f, 1f)] public float luckFactor = 1f; // How much luck affects the probability of this event.

    [Tooltip("If a value is specified, this event will only occur after the level runs for this number of seconds.")]
    public float activeAfter = 0;

    public abstract bool Activate(PlayerStats player = null);

    // Checks whether this event is currently active.
    public bool IsActive()
    {
        if (!GameManager.Instance) return false;
        if (GameManager.Instance.GetElapsedTime() > activeAfter) return true;
        return false;
    }

    // Calculates a random probability of this event happening.
    public bool CheckIfWillHappen(PlayerStats s)
    {
        // Probability of 1 means it always happens.
        if (probability >= 1) return true;

        // Otherwise, get a random number and see if we pass the probability test.
        // Aplica o fator de sorte (quanto maior a sorte, maior a chance de ocorrer)
        float adjustedProbability = probability * Mathf.Max(1, s.Stats.Luck * luckFactor);
        if (adjustedProbability >= Random.Range(0f, 1f))
            return true;

        return false;
    }
}
