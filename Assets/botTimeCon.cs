using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class botTimeCon : MonoBehaviour
{
    private timesUpManager manager; // add a reference here also for the clock thingy to show the time when the bot grabs a time
    private float time;
    private bool givenATime = false;
    private float roll;
    public float botNo;
    public TextMeshPro clockTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = FindFirstObjectByType<timesUpManager>();
    }

    private IEnumerator waitForTime(float delay)
    {
        yield return new WaitForSeconds(delay);
        if(manager.inRound == false)//not fully necessary but ig why not
        {
            yield break;
        }
        if(botNo == 2f)
        {
            manager.p2time = time;
        }

        else if(botNo == 3f)
        {
            manager.p3time = time;
        }

        clockTime.gameObject.SetActive(true);
        clockTime.text = time.ToString("F2") + " sec"; //where we gonna put the clock thingy tho?        
    }

    // Update is called once per frame
    void Update()
    {
        if(manager.inRound == true && givenATime == false)
        {
            roll = Random.Range(0f, 1f);
            float posNegMultiplier = Random.Range(0, 2) == 0 ? -1: 1;
            if(roll < 0.15f)//good
            {
                float error = Random.Range(0f, 0.2f);
                time = manager.selectedTime + (posNegMultiplier * error);
            }
            else if(roll >= 0.15f && roll < 0.8f)
            {
                float error = Random.Range(0.2f, 0.4f);
                time = manager.selectedTime + (posNegMultiplier * error);
            }
            else if(roll >= 0.8f)
            {
                float error = Random.Range(0.4f, 0.6f);
                time = manager.selectedTime + (posNegMultiplier * error);
            }
            givenATime = true;
            Debug.Log(time);
            StartCoroutine(waitForTime(time));

        }

        else if(manager.inRound == false)
        {
            clockTime.text = "";
            givenATime = false;
            time = 0f;
        }

    }
}
