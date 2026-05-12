using UnityEngine;

public class WaveMove : MonoBehaviour
{
    public WaterControl waterControl;
    public float minHeight = -2f;
    public float maxHeight = 2f;

    void Start()
    {
        Vector3 pos = transform.position;
        pos.y = minHeight;
        transform.position = pos;
    }

    void Update()
    {
        float pressure = waterControl.GetFlowForce();
        float normalizedPressure = pressure / 10f;
        float targetHeight = Mathf.Lerp(minHeight, maxHeight, normalizedPressure);

        Vector3 pos = transform.position;
        pos.y = targetHeight;
        transform.position = pos;
    }
}