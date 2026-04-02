using UnityEngine;

public class GardenInstanceController : MonoBehaviour
{
    private PlantSpot[] plantSpots;

    private void Awake()
    {
        plantSpots = GetComponentsInChildren<PlantSpot>(true);
    }

    public void ResetFlowers()
    {
        foreach (PlantSpot spot in plantSpots)
        {
            spot.ResetSpot();
        }
    }
}