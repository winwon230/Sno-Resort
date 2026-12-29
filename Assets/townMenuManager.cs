using UnityEngine;
using UnityEngine.SceneManagement;

public class townMenuManager : MonoBehaviour
{
    public GameObject menu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        menu.SetActive(false);
    }

    public void pause()
    {
        menu.SetActive(true);
        Time.timeScale = 0f;
    }
    
    public void unpause()
    {
        Time.timeScale = 1f;
        menu.SetActive(false);
    }

    public void quit()
    {
        Time.timeScale = 1f;
        menu.SetActive(false);
        SceneManager.LoadSceneAsync(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
