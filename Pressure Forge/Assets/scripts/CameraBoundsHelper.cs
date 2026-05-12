using UnityEngine;

public class CameraBoundsHelper : MonoBehaviour
{
    public bool showBounds = true;

    void OnDrawGizmos()
    {
        if (!showBounds) return;

        Camera cam = Camera.main;
        if (cam != null)
        {
            float left = cam.ViewportToWorldPoint(new Vector3(0, 0, 0)).x;
            float right = cam.ViewportToWorldPoint(new Vector3(1, 0, 0)).x;
            float bottom = cam.ViewportToWorldPoint(new Vector3(0, 0, 0)).y;
            float top = cam.ViewportToWorldPoint(new Vector3(0, 1, 0)).y;

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(new Vector3(left, top, 0), new Vector3(right, top, 0));
            Gizmos.DrawLine(new Vector3(left, bottom, 0), new Vector3(right, bottom, 0));
            Gizmos.DrawLine(new Vector3(left, top, 0), new Vector3(left, bottom, 0));
            Gizmos.DrawLine(new Vector3(right, top, 0), new Vector3(right, bottom, 0));
        }
    }
}