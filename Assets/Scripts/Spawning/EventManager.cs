using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    float currentEventCooldown = 0;

    public EventData[] events;

    [Tooltip("How long to wait before this becomes active.")]
    public float firstTriggerDelay = 180f;

    [Tooltip("How long to wait between each event.")]
    public float triggerInterval = 30f;

    public static EventManager instance;

    [System.Serializable]
    public class Event
    {
        public EventData data;
        public float duration, cooldown = 0;
    }

    List<Event> runningEvents = new List<Event>();
    PlayerStats[] allPlayers;

    void Start()
    {
        if (instance) Debug.LogWarning("There is more than 1 Event Manager in the Scene! Please remove the extras.");
        instance = this;

        currentEventCooldown = firstTriggerDelay > 0 ? firstTriggerDelay : triggerInterval;
        allPlayers = FindObjectsByType<PlayerStats>(0);
    }

    void Update()
    {
        // Cooldown for adding another event to the slate
        currentEventCooldown -= Time.deltaTime;
        if (currentEventCooldown <= 0)
        {
            // Get an event and try to execute it
            EventData e = GetRandomEvent();
            if (e != null && e.CheckIfWillHappen(allPlayers[Random.Range(0, allPlayers.Length)]))
            {
                runningEvents.Add(new Event
                {
                    data = e,
                    duration = e.duration,
                    cooldown = 0
                });
            }
            // Set the cooldown for the next event
            currentEventCooldown = triggerInterval;
        }

        // Events that we want to remove
        List<Event> toRemove = new List<Event>();

        // Process each running event
        foreach (Event e in runningEvents)
        {
            // Reduce the current duration
            e.duration -= Time.deltaTime;
            if (e.duration <= 0)
            {
                toRemove.Add(e);
                continue;
            }

            // Reduce the current cooldown
            e.cooldown -= Time.deltaTime;
            if (e.cooldown <= 0)
            {
                // Pick a random player to apply the event on, then reset the cooldown
                e.data.Activate(allPlayers[Random.Range(0, allPlayers.Length)]);
                e.cooldown = e.data.GetSpawnInterval();
            }
        }

        // Remove all the events that have expired
        foreach (Event e in toRemove) runningEvents.Remove(e);
    }
    public EventData GetRandomEvent()
    {
        if (events.Length <= 0) return null;
        List<EventData> possibleEvents = new List<EventData>(events);
        while (possibleEvents.Count > 0)
        {
            int idx = Random.Range(0, possibleEvents.Count);
            EventData result = possibleEvents[idx];
            if (result.IsActive())
                return result;
            else
                possibleEvents.RemoveAt(idx);
        }
        return null;
    }
}
