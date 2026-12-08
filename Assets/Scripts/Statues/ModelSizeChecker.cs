
using UnityEngine;

public class ModelSizeChecker : MonoBehaviour
{
    [ContextMenu("Check Model Size")]
    private void CheckModelSize()
    {
        Renderer[] renderers =
            GetComponentsInChildren<Renderer>(true);

        if (renderers.Length == 0)
        {
            Debug.LogWarning("No Renderer found.", this);
            return;
        }

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer renderer in renderers)
        {
            bounds.Encapsulate(renderer.bounds);
        }

        Debug.Log(
            $"Model Size: X={bounds.size.x:F3}, " +
            $"Y={bounds.size.y:F3}, " +
            $"Z={bounds.size.z:F3} meters",
            this
        );
    }
}
