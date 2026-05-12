using UnityEngine;
using UnityEngine.UI;

public class ForgeManager : MonoBehaviour
{
    public PressureControl pressureControl;

    private CoalMove currentCoal = null;
    private bool isOccupied = false;

    void Start()
    {
        Debug.Log("ForgeManager: Start() called on " + gameObject.name);

        if (pressureControl == null)
        {
            Debug.LogError("ForgeManager: PressureControl not assigned in Inspector!");
        }
        else
        {
            Debug.Log("ForgeManager: PressureControl assigned");
        }
    }

    void Update()
    {
        if (isOccupied && currentCoal != null)
        {
            float currentPressure = pressureControl.GetPressure();
            currentCoal.UpdateColor(currentPressure);

            float target = currentCoal.GetTargetPressure();
            float difference = Mathf.Abs(currentPressure - target);

            if (difference < 0.8f)
            {
                Debug.Log("ForgeManager: Pressure matched! Difference: " + difference);
                currentCoal.MakeDiamond();
            }
        }
    }

    public void CoalArrived(CoalMove coal)
    {
        Debug.Log("ForgeManager: CoalArrived called");
        currentCoal = coal;
        isOccupied = true;
        Debug.Log("ForgeManager: Forge is now occupied");
    }

    public void CoalFinished()
    {
        Debug.Log("ForgeManager: CoalFinished called");
        currentCoal = null;
        isOccupied = false;
        Debug.Log("ForgeManager: Forge is now empty");
    }

    public bool IsForgeOccupied()
    {
        return isOccupied;
    }
}