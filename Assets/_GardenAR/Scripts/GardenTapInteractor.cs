using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class GardenTapInteractor : MonoBehaviour
{
    [SerializeField] private ARPlaceGarden arPlaceGarden;
    [SerializeField] private Camera arCamera;

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    private void Update()
    {
        if (arPlaceGarden == null || !arPlaceGarden.IsGardenPlaced)
            return;

        foreach (var touch in Touch.activeTouches)
        {
            if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
            {
                TryInteract(touch.screenPosition);
                break;
            }
        }
    }

    private void TryInteract(Vector2 screenPosition)
{
    Ray ray = arCamera.ScreenPointToRay(screenPosition);

    if (Physics.Raycast(ray, out RaycastHit hit))
    {
        PlantSpot spot = hit.collider.GetComponentInParent<PlantSpot>();

        if (spot != null)
        {
            spot.TryPlant();
        }
    }
}
}