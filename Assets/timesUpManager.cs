using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class timesUpManager : MonoBehaviour
{
    public TextMeshPro bigClockText;
    private float p1Wins;
    private float p2Wins;
    private float p3Wins;
    public float p1time;
    public float p2time;
    public float p3time;
    public bool inRound = false;
    private bool p1Ready = false;
    public float selectedTime;
    public TextMeshPro p1WinsText;
    public TextMeshPro p2WinsText;
    public TextMeshPro p3WinsText;
    public GameObject readyUpText;
    private bool gameOver;
    public GameObject menu;

    public Rigidbody p1rb;
    public Rigidbody p2rb;
    public Rigidbody p3rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;
        bigClockText.text = "";
        menu.SetActive(false);
    }

    public void startRound() //basically each player/bot has to individually get that time and then send it to the manager
    {
        p1time = 0f;
        p2time = 0f;
        p3time = 0f;
        inRound = true;
        selectedTime = Random.Range(5, 26);
        bigClockText.text = selectedTime + "s";
        StartCoroutine(waitForTimes());
    }

    private IEnumerator waitForTimes()
    {
        yield return new WaitUntil(()=> p1time > 0f && p2time > 0f && p3time > 0f);

        print("All times received and winner being determined");
        float p1diff = Mathf.Abs(selectedTime - p1time);
        float p2diff = Mathf.Abs(selectedTime - p2time);
        float p3diff = Mathf.Abs(selectedTime - p3time);

        float winningDiff = Mathf.Min(p1diff, p2diff, p3diff);
        if(winningDiff == p1diff)
        {
            p1Wins += 1f;
        }

        else if(winningDiff == p2diff)
        {
            p2Wins += 1f;
        }

        else if(winningDiff == p3diff)
        {
            p3Wins += 1f;
        }

        yield return new WaitForSeconds(3f);

        p1Ready = false;
        inRound = false;
        bigClockText.text = "";
    }

    // Update is called once per frame
    void Update()
    {
        p1WinsText.text = "Wins: " + p1Wins;
        p2WinsText.text = "Wins: " + p2Wins;
        p3WinsText.text = "Wins: " + p3Wins;
        
        if(inRound == false && p1Ready == true && Mathf.Max(p1Wins, p2Wins, p3Wins) < 3f)
        {
            startRound();
        }

        if (!p1Ready && inRound == false && Input.GetKeyDown(KeyCode.F))
        {
            p1Ready = true;
        }

        if (!p1Ready && !gameOver)
        {
            readyUpText.SetActive(true);
        }

        else
        {
            readyUpText.SetActive(false);
        }

        if(Mathf.Max(p1Wins, p2Wins, p3Wins) >= 3f && gameOver == false)
        {
            if(p1Wins >= 3f)
            {
                print("player wins!");
                p2rb.useGravity = true;
                p3rb.useGravity = true;
                gameOver = true;
            }

            else if(p2Wins >= 3f)
            {
                print("player 2 wins!");
                p1rb.useGravity = true;
                p3rb.useGravity = true;
                gameOver = true;
            }

            else if(p3Wins >= 3f)
            {
                print("player 3 wins!");
                p1rb.useGravity = true;
                p2rb.useGravity = true;
                gameOver = true;//add the menu that pops up here after this
            }
        }

        if (gameOver)
        {
            menu.SetActive(true);
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            menu.SetActive(true);
        }

    }

    public void pause()
    {
        Time.timeScale = 0f;
        menu.SetActive(true);
    }

    public void unpause()
    {
        menu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void quit()
    {
        SceneManager.LoadSceneAsync(1);
    }
}
