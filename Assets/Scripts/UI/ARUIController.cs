
using UnityEngine;

public class ARUIController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ARPlacementManager placementManager;

    private StatueInteraction currentStatue;

    public void SetCurrentStatue(StatueInteraction statue)
    {
        currentStatue = statue;
    }

    public void RotateLeft()
    {
        if (currentStatue == null)
            return;

        currentStatue.RotateLeft();
    }

    public void RotateRight()
    {
        if (currentStatue == null)
            return;

        currentStatue.RotateRight();
    }

    public void ResetStatue()
    {
        if (currentStatue == null)
            return;

        currentStatue.ResetTransform();
    }
}
