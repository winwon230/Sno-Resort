using TMPro;
using UnityEngine;

public class playerTimeCon : MonoBehaviour
{
    private timesUpManager manager;
    public TextMeshPro timeText;
    private float startTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = FindFirstObjectByType<timesUpManager>();
    }
    // Update is called once per frame
    void Update()
    {
        if (!manager.inRound)
        {
            timeText.text = "";
            return;
        }
            if(manager.p1time == 0f)
            {
                if(startTime == 0f)
                {
                    startTime = Time.time;
                }
                if (Input.GetMouseButtonDown(0))
                {
                    manager.p1time = Mathf.Max(0.001f, Time.time - startTime);
                    timeText.text = "Time: " + manager.p1time.ToString("F2") + "sec";
                    startTime = 0f;
                }
            }
        else
        {
            startTime = 0f;
        }
    }
}
