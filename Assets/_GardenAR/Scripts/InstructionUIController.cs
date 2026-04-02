using TMPro;
using UnityEngine;

public class InstructionUIController : MonoBehaviour
{
    [SerializeField] private ARPlaceGarden arPlaceGarden;
    [SerializeField] private TextMeshProUGUI instructionsText;

    [TextArea]
    [SerializeField] private string beforePlacementMessage =
        "Busca una superficie plana y toca para colocar el jardín.";

    [TextArea]
    [SerializeField] private string afterPlacementMessage =
        "Toca los círculos para plantar flores.\nUsa los botones para reiniciar flores o cambiar Día/Noche.";

    private bool lastPlacedState = false;

    private void Start()
    {
        RefreshText();
    }

    private void Update()
    {
        if (arPlaceGarden == null || instructionsText == null)
            return;

        if (arPlaceGarden.IsGardenPlaced != lastPlacedState)
        {
            RefreshText();
        }
    }

    private void RefreshText()
    {
        lastPlacedState = arPlaceGarden != null && arPlaceGarden.IsGardenPlaced;

        if (instructionsText == null)
            return;

        instructionsText.text = lastPlacedState
            ? afterPlacementMessage
            : beforePlacementMessage;
    }
}