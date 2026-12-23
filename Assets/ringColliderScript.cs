using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ringColliderScript : MonoBehaviour
{
    //private ringTossController gamecon; gamecon should manage the scoring and stuff, potentially add a movement thingy for the red one (make it move in a separate script)
    // Start is called before the first frame update
    public string stickType;
    private float lastDetectionTime = 0f;
    private float cooldown = 0.2f;

    void Start()
    {
         
    }

    private void OnTriggerEnter(Collider other)
    {
        if (Time.time < lastDetectionTime + cooldown)
        {
            return;
        }

        lastDetectionTime = Time.time;

        if (other.CompareTag("RING"))
        {
            Vector3 otherPos = other.attachedRigidbody.position;
            Vector3 pos = transform.position;

            otherPos.y = 0f;
            pos.y = 0f;

            float distance = Vector3.Distance(otherPos, pos);

            float xDistance = Mathf.Abs(otherPos.x - pos.x);
            float zDistance = Mathf.Abs(otherPos.z - pos.z);
            print(distance);
            print("x distance: " + xDistance);
            print("z distance: " + zDistance);
            if(distance <= 0.24f)
            {
                if(stickType == "BLUE")
                {
                    Debug.Log("Successful ring toss thingy");
                    //gamecon.addpoint(1); use the number to designate how many points you get for each one
                }
                //gamecon.addpoint();
            }

            else
            {
                print("Ah almost almost");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
