using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

public class DropRateManager : MonoBehaviour
{
    [System.Serializable]
    public class Drops
    {
        public string Name;
        public GameObject ItemPrefab;
        public float DropRate;
    }

    public bool active = false;
    public List<Drops> drops;

    void OnDestroy()
    {
        if(!active) //Prevents spawns from happening if innactive
        {
            return;
        }

        if(!gameObject.scene.isLoaded) //Stops the spawning error from appearing when stopping play mode
        {
            return;
        }

        float RandomNumber = UnityEngine.Random.Range(0f, 100f);
        List<Drops> PossibleDrops = new List<Drops>();
        
        foreach(Drops rate in drops)
        {
            if(RandomNumber <= rate.DropRate)
            {
                PossibleDrops.Add(rate);
            }
        }
        //Check if there are possible drops
        if(PossibleDrops.Count > 0)
        {
            Drops drops = PossibleDrops[UnityEngine.Random.Range(0, PossibleDrops.Count)];
            Instantiate(drops.ItemPrefab, transform.position, Quaternion.identity);
        }
    }
}
