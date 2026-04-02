using UnityEngine;

public class PlantSpot : MonoBehaviour
{
    [SerializeField] private GameObject[] flowerPrefabs;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Vector3 rotationOffset;
    [SerializeField] private Vector3 scaleMultiplier = Vector3.one;
    [SerializeField] private GameObject spotMarker;

    private GameObject spawnedFlower;
    private bool planted = false;

    public void TryPlant()
    {
        if (planted) return;
        if (flowerPrefabs == null || flowerPrefabs.Length == 0) return;

        int index = Random.Range(0, flowerPrefabs.Length);
        GameObject chosenFlower = flowerPrefabs[index];

        Transform point = spawnPoint != null ? spawnPoint : transform;

        spawnedFlower = Instantiate(
            chosenFlower,
            point.position,
            Quaternion.Euler(rotationOffset),
            transform
        );

        spawnedFlower.transform.localScale = Vector3.Scale(
            spawnedFlower.transform.localScale,
            scaleMultiplier
        );

        planted = true;

        if (spotMarker != null)
            spotMarker.SetActive(false);
    }

    public void ResetSpot()
    {
        if (spawnedFlower != null)
        {
            Destroy(spawnedFlower);
        }

        planted = false;
        spawnedFlower = null;

        if (spotMarker != null)
            spotMarker.SetActive(true);
    }
}