using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameraFollow : MonoBehaviour
{
    public Transform playerTransform;
    private Vector3 offset;
    // Start is called before the first frame update
    void Start()
    {
        offset = new Vector3(0f, 5.1f, -13f);
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 targetTransform = playerTransform.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetTransform, 5f * Time.deltaTime); //so nice i love the smooth following
    }
}
