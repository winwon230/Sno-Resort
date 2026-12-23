using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public TMP_Text pressToInteract;
    private CharacterController controller;
    private Camera cam;
    private float moveSpeed = 10f;
    private float jumpHeight = 2f;
    private float gravityMagnitude = 9.81f;
    private float yVelocity;
    private bool nearSign;
    private string signMessage;
    private string signType;
    public string mode; //USE THIS TO STOP THE AUTO ROTATION FOR MINIGAMES
    private Vector3 move;

    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
        pressToInteract.gameObject.SetActive(false);
        cam = FindFirstObjectByType<Camera>();
    }

    public void signSignal(string type)
    {
        pressToInteract.gameObject.SetActive(true);
        pressToInteract.text = "Press E to interact";
        nearSign = true;
        signType = type;
        if(signType == "POND")
        {
            signMessage = "Pond. Press F to interact";
        }

        else if(signType == "TOWN")
        {
            signMessage = "North: Mountains, East: Games, South: Pond, West: Houses";
        }

        else if(signType == "PENGUIN1")
        {
            signMessage = "Penguin: Hit the rooad dude... This is priiiivate property!";
        }

        else if(signType == "PENGUIN2")
        {
            signMessage = "I think Ima head outa town soon. I need more cheese bols...";
        }

        else if(signType == "GAMES")
        {
            signMessage = "Games house: Press F to enter the games menu"; //maybe a coroutine would work or send the sign smth?
        }

        else if(signType == "MOUNTAIN")
        {
            signMessage = "Looks like a tunnel. Press F to enter the snow racing menu";
        }
    }

    public void stopSignSignal()
    {
        nearSign = false;
        pressToInteract.gameObject.SetActive(false);
    }

    private void loadScene()
    {
        if(signType == "POND")
        {
            //insert the scene for fishing
        }

        else if(signType == "GAMES")
        {
            //insert the scene for gaming
        }
        Debug.Log("loadScene() triggered");
    }
    // Update is called once per frame
    void Update()
    {
        if(pressToInteract.gameObject != null)
        {
            pressToInteract.gameObject.transform.rotation = Quaternion.Lerp(pressToInteract.gameObject.transform.rotation, Quaternion.identity, 20f * Time.deltaTime);
        }

        if(nearSign && Input.GetKeyDown(KeyCode.E))//need to figure out how pressing a button after reading the text leads to the action
        {
            pressToInteract.text = signMessage;
        }

        if(nearSign && pressToInteract.text == signMessage && Input.GetKeyDown(KeyCode.F))
        {
            loadScene();
        }

        if(controller.isGrounded && Input.GetKeyDown(KeyCode.Space) && mode != "FPV")
        {
            float power = Mathf.Sqrt(jumpHeight * 1.7f * gravityMagnitude);
            yVelocity = power;
        }

        if(yVelocity < 0f && controller.isGrounded == true)
        {
            yVelocity = -2f;
        }

        else
        {
            yVelocity -= gravityMagnitude * Time.deltaTime;
        }

        float moveX = Input.GetAxis("Horizontal") * moveSpeed; //make local for fpv mode
        float moveZ = Input.GetAxis("Vertical") * moveSpeed;

        if(mode == "TOWN")
        {
            move = new Vector3(moveX, 0f, moveZ);
        }

        else if(mode == "FPV")
        {
            move = moveX * transform.right + moveZ * transform.forward;
        }

        if(move.magnitude > 1f && mode == "TOWN")
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);        
        }
    
        move.y = yVelocity;
        controller.Move(move * Time.deltaTime);
    
    }
}
