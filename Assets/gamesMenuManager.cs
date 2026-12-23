using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class gamesMenuManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void playRingToss()
    {
        SceneManager.LoadSceneAsync(2);
    }

    public void playTimesUp()
    {
        SceneManager.LoadSceneAsync(3);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
