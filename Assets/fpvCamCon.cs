using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class fpvCamCon : MonoBehaviour //specifically for ring toss
{

    public Transform player;
    public GameObject ring;
    public string gameMode;
    private float mouseSensitivity = 5f;
    private float netXRotation = 0f;
    private float ringsLeft = 10f;
    private float forceMultiplier = 10f;
    public TextMeshPro ringsLeftText;
    public TextMeshProUGUI powerText;
    private ringTossGameManager manager;
    private float power;
    // Start is called before the first frame update
    void Start()
    {
        if(gameMode == "FPV")
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
        power = 4f;
        manager = FindFirstObjectByType<ringTossGameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            manager.pause();
        }
        ringsLeftText.text = "Rings left: " + ringsLeft;
        if(gameMode == "FPV" && Time.timeScale != 0f) //fpv is exclusive for ring toss rn
        {
            float yRotation = Input.GetAxis("Mouse X") * mouseSensitivity;
            float xRotation = Input.GetAxis("Mouse Y") * mouseSensitivity;

            Vector3 playerRotation = new Vector3(0f, yRotation, 0f);
            player.gameObject.transform.Rotate(playerRotation);

            netXRotation -= xRotation;
            netXRotation = Mathf.Clamp(netXRotation, -70f, 70f);
        
            transform.localRotation = Quaternion.Euler(netXRotation, 0f, 0f);

            if (Input.GetMouseButtonDown(0) && ringsLeft >= 1f)
            {
                GameObject spawnedRing = Instantiate(ring, transform.position, transform.rotation);
                Rigidbody rb = spawnedRing.GetComponentInChildren<Rigidbody>();

                Vector3 force = new Vector3(0f, 3f, 4f); //add a force multiplier using the scroll wheel? done with the =- buttons

                float yError = Random.Range(-0.2f, 0.2f);
                float zError = Random.Range(-0.2f, 0.2f); // add a note on the page to say that increasing power increases error 

                force.y += yError;
                force.z += zError;

                rb.AddRelativeForce(force * forceMultiplier * power);
                ringsLeft -= 1f;
            } 
        }

        if (Input.GetKeyDown(KeyCode.Equals) && power <= 7f)
        {
            power += 1f;
        }

        else if(Input.GetKeyDown(KeyCode.Minus) && power > 5f)
        {
            power -= 1f;
        }

        powerText.text = "Toss strength: " + (power-3);
    }
}
