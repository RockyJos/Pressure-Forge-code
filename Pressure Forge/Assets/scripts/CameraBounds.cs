using UnityEngine;

public class CameraBounds : MonoBehaviour
{
    [Header("Bounds Settings")]
    public float leftBound = -5f;
    public float rightBound = 7f;
    public float topBound = 4f;
    public float bottomBound = -4f;

    [Header("Visual Debug")]
    public bool showGizmos = true;

    void OnDrawGizmos()
    {
        if (!showGizmos) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(leftBound, topBound, 0), new Vector3(rightBound, topBound, 0));
        Gizmos.DrawLine(new Vector3(leftBound, bottomBound, 0), new Vector3(rightBound, bottomBound, 0));
        Gizmos.DrawLine(new Vector3(leftBound, topBound, 0), new Vector3(leftBound, bottomBound, 0));
        Gizmos.DrawLine(new Vector3(rightBound, topBound, 0), new Vector3(rightBound, bottomBound, 0));
    }
}