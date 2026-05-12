using UnityEngine;

public class MovingWall : MonoBehaviour
{
    public float moveSpeed = 1f;
    public float minHeight = -2f;
    public float maxHeight = 2f;
    public bool startMovingUp = true;

    private bool movingUp;

    void Start()
    {
        movingUp = startMovingUp;
    }

    void Update()
    {
        Vector3 pos = transform.position;

        if (movingUp)
        {
            pos.y += moveSpeed * Time.deltaTime;
            if (pos.y >= maxHeight)
            {
                pos.y = maxHeight;
                movingUp = false;
            }
        }
        else
        {
            pos.y -= moveSpeed * Time.deltaTime;
            if (pos.y <= minHeight)
            {
                pos.y = minHeight;
                movingUp = true;
            }
        }

        transform.position = pos;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(transform.position.x - 1, minHeight, 0), new Vector3(transform.position.x + 1, minHeight, 0));
        Gizmos.DrawLine(new Vector3(transform.position.x - 1, maxHeight, 0), new Vector3(transform.position.x + 1, maxHeight, 0));
    }
}