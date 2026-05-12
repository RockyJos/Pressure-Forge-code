using UnityEngine;
using UnityEngine.UI;

public class PressureControl : MonoBehaviour
{
    public Slider pressureSlider;
    public float currentPressure;

    void Start()
    {
        if (pressureSlider == null)
            pressureSlider = GetComponent<Slider>();

        pressureSlider.minValue = 0;
        pressureSlider.maxValue = 10;
        pressureSlider.value = 5;
    }

    void Update()
    {
        currentPressure = pressureSlider.value;
    }

    public float GetPressure()
    {
        return currentPressure;
    }
}