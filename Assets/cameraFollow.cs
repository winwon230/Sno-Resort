using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine; // includes the unrendering for obstructions of camera view

public class cameraFollow : MonoBehaviour
{
    public Transform playerTransform;
    public Transform headTransform;
    public GameObject hiddenIndicator;
    private Vector3 offset;
    // Start is called before the first frame update
    void Start()
    {

            offset = new Vector3(0f, 21f, -30f);
            transform.position = playerTransform.position + offset;
            hiddenIndicator.SetActive(false);   
    }

    // Update is called once per frame
    void LateUpdate()
    {
            Vector3 targetTransform = playerTransform.position + offset;
            transform.position = Vector3.Lerp(transform.position, targetTransform, 5f * Time.deltaTime); //so nice i love the smooth following

            Vector3 direction = headTransform.position - transform.position; //direction for the raycast
            float distance = direction.magnitude;

            RaycastHit[] hits = Physics.RaycastAll(transform.position, direction.normalized, distance); //takes all the physical stuff between the camera and player

            bool obstructed = false;

            foreach(RaycastHit hit in hits)
            {
                if (hit.collider.CompareTag("Building"))
                {
                obstructed = true;
                break;
                }
            }
            hiddenIndicator.SetActive(obstructed); 
    }
}
