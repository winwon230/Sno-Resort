using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class fpvCamCon : MonoBehaviour
{

    public Transform player;
    public GameObject ring;
    public string gameMode;
    private float mouseSensitivity = 5f;
    private float netXRotation = 0f;
    private float ringsLeft = 10f;
    private float forceMultiplier = 40f;
    public TextMeshPro ringsLeftText;
    // Start is called before the first frame update
    void Start()
    {
        if(gameMode == "FPV")
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    // Update is called once per frame
    void Update()
    {
        ringsLeftText.text = "Rings left: " + ringsLeft;
        if(gameMode == "FPV") //fpv is exclusive for ring toss rn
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

                Vector3 force = new Vector3(0f, 3f, 4f); //add a force multiplier using the scroll wheel?

                rb.AddRelativeForce(force * forceMultiplier);
                ringsLeft -= 1f;
            } 
        }
    }
}
