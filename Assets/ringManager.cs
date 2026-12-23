using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ringManager : MonoBehaviour
{
    public float score = 0f;
    public TextMeshPro scoreboardText;
    // Start is called before the first frame update
    void Start()
    {
        score = 0f;
    }

    public void addScore(float amount)
    {
        score += amount;
    }
    // Update is called once per frame
    void Update()
    {
        scoreboardText.text = "Score: " + score;
    }
}
