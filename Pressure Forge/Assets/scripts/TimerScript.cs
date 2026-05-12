using UnityEngine;
using TMPro;

public class TimerScript : MonoBehaviour
{
    public float timeLeft = 90f;
    public TMP_Text timerText;
    public TMP_Text diamondText;

    public int diamonds = 0;
    private bool timerActive = true;

    void Update()
    {
        if (timerActive && timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;
            int seconds = Mathf.FloorToInt(timeLeft);
            timerText.text = seconds.ToString();

            if (timeLeft <= 30f)
            {
                timerText.color = Color.red;
            }
        }
        else if (timeLeft <= 0)
        {
            timerActive = false;
            timerText.text = "0";
        }
    }

    public void AddDiamond()
    {
        diamonds++;
        diamondText.text ="Diamond: "+ diamonds.ToString();
    }
}