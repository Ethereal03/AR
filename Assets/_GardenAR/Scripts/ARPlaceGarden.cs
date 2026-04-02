using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class ARPlaceGarden : MonoBehaviour
{
    [Header("AR")]
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private Camera arCamera;

    [Header("Content")]
    [SerializeField] private GameObject gardenPrefab;
    [SerializeField] private GameObject placementIndicator;
    [SerializeField] private float yOffset = 0.01f;

    private static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private Pose placementPose;
    private bool placementPoseIsValid;
    private bool gardenPlaced;
    private GameObject spawnedGarden;

    private GardenInstanceController gardenController;

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    private void Start()
    {
        if (placementIndicator != null)
            placementIndicator.SetActive(false);
    }

    private void Update()
    {
        if (gardenPlaced)
            return;

        UpdatePlacementPose();
        UpdatePlacementIndicator();

        if (placementPoseIsValid && WasPlacementTapped())
        {
            PlaceGarden();
        }
    }

    private void UpdatePlacementPose()
    {
        Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

        if (raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon))
        {
            placementPoseIsValid = true;
            placementPose = hits[0].pose;
            placementPose.position += Vector3.up * yOffset;

            Vector3 cameraForward = arCamera.transform.forward;
            Vector3 flattenedForward = new Vector3(cameraForward.x, 0f, cameraForward.z);

            if (flattenedForward.sqrMagnitude > 0.001f)
                placementPose.rotation = Quaternion.LookRotation(flattenedForward);
        }
        else
        {
            placementPoseIsValid = false;
        }
    }

    private void UpdatePlacementIndicator()
    {
        if (placementIndicator == null)
            return;

        placementIndicator.SetActive(placementPoseIsValid);

        if (placementPoseIsValid)
        {
            placementIndicator.transform.SetPositionAndRotation(
                placementPose.position,
                placementPose.rotation
            );
        }
    }

    private bool WasPlacementTapped()
    {
        foreach (var touch in Touch.activeTouches)
        {
            if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
                return true;
        }

        return false;
    }
    public void ResetFlowersOnly()
{
    if (gardenController != null)
    {
        gardenController.ResetFlowers();
    }
}

    private void PlaceGarden()
    {
        
        if (gardenPrefab == null)
        {
            Debug.LogError("Garden Prefab no está asignado.");
            return;
        }

        spawnedGarden = Instantiate(gardenPrefab, placementPose.position, placementPose.rotation);
        gardenController = spawnedGarden.GetComponent<GardenInstanceController>();
        gardenPlaced = true;

        if (placementIndicator != null)
            placementIndicator.SetActive(false);

        if (planeManager != null)
        {
            foreach (var plane in planeManager.trackables)
                plane.gameObject.SetActive(false);

            planeManager.enabled = false;
        }

        Debug.Log("Jardín colocado correctamente.");
    }

    public void ResetPlacement()
    {
        if (spawnedGarden != null)
            Destroy(spawnedGarden);

        gardenPlaced = false;
        gardenController = null;

        if (planeManager != null)
            planeManager.enabled = true;
        
        
    }
    public bool IsGardenPlaced => gardenPlaced;

}