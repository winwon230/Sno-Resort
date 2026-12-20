using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class signScript : MonoBehaviour
{
    public GameObject player;
    public string signType;
    private PlayerMovement playerScript;
    private bool nearPlayer;
    private bool interactingWithSign = false;
    // Start is called before the first frame update
    void Start()
    {
        playerScript = player.GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Vector3.Distance(player.transform.position, transform.position) <= 5f)
        {
            nearPlayer = true;
        }

        else
        {
            nearPlayer = false;
        }

        if(nearPlayer == true && interactingWithSign == false)
        {
            playerScript.signSignal(signType);
            interactingWithSign = true;
        }

        else if(nearPlayer == false && interactingWithSign == true)
        {
            playerScript.stopSignSignal();
            interactingWithSign = false;
        }
    }
}
