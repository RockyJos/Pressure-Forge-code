using UnityEngine;
using UnityEngine.UI;

public class WaterControl : MonoBehaviour
{
    public Slider waterSlider;
    public float currentForce;

    void Start()
    {
        waterSlider = GetComponent<Slider>();
        waterSlider.minValue = 0;
        waterSlider.maxValue = 10;
        waterSlider.value = 5;
    }

    void Update()
    {
        currentForce = waterSlider.value;
    }

    public float GetFlowForce()
    {
        return currentForce;
    }
}