using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class TargetZone : MonoBehaviour
{
    [SerializeField] Color gizmoColor = new Color(0.2f, 0.9f, 0.3f, 0.25f);

    // Runs when you add the component or choose Reset in the Inspector.
    void Reset()
    {
        var box = GetComponent<BoxCollider>();
        box.isTrigger = true;

        var rend = GetComponent<MeshRenderer>();
        if (rend) rend.enabled = false;   // invisible at runtime
    }

    // Draws the zone in the Scene view so you can check its placement.
    void OnDrawGizmos()
    {
        var box = GetComponent<BoxCollider>();
        if (!box) return;

        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = gizmoColor;
        Gizmos.DrawCube(box.center, box.size);
        Gizmos.color = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, 1f);
        Gizmos.DrawWireCube(box.center, box.size);
    }
}