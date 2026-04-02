using UnityEngine;

public class GardenLightingController : MonoBehaviour
{
    [Header("Light Reference")]
    [SerializeField] private Light directionalLight;

    [Header("Day Settings")]
    [SerializeField] private Color dayColor = Color.white;
    [SerializeField] private float dayIntensity = 1.0f;

    [Header("Night Settings")]
    [SerializeField] private Color nightColor = new Color(0.45f, 0.55f, 0.8f);
    [SerializeField] private float nightIntensity = 0.25f;

    private bool isNight = false;

    private void Start()
    {
        ApplyLighting();
    }

    public void ToggleDayNight()
    {
        isNight = !isNight;
        ApplyLighting();
    }

    private void ApplyLighting()
    {
        if (directionalLight == null)
            return;

        if (isNight)
        {
            directionalLight.color = nightColor;
            directionalLight.intensity = nightIntensity;
        }
        else
        {
            directionalLight.color = dayColor;
            directionalLight.intensity = dayIntensity;
        }
    }
}