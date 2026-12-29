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
    public townMenuManager manager;

    // Start is called before the first frame update
    void Start()
    {
        manager = FindFirstObjectByType<townMenuManager>();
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
            signMessage = "Pond. Pretty cool, huh";
        }

        else if(signType == "TOWN")
        {
            signMessage = "North: Snow plains, East: Games, South: Pond, West: Houses";
        }

        else if(signType == "PENGUIN1")
        {
            signMessage = "Penguin: Hit the rooad dude... This is priiiivate property!";
        }

        else if(signType == "PENGUIN2")
        {
            signMessage = "I think Ima head outa town soon. I need more cheese bols...";
        }

        else if(signType == "PENGUIN3")
        {
            signMessage = "Legend says the king Ton got beaten in ring toss, and cursed the red stick to only work 1/3 of the time...";
        }

        else if(signType == "PENGUIN4")
        {
            signMessage = "I used to be an olympic swimmer... Those were the days...";
        }

        else if(signType == "PENGUIN5")
        {
            signMessage = "I'll put you onto Duos if you can beat my high score of 152 in ring toss!";
        }

        else if(signType == "GAMES")
        {
            signMessage = "Games house: Press F to enter the games menu"; //maybe a coroutine would work or send the sign smth?
        }

        else if(signType == "MOUNTAIN")
        {
            signMessage = "Ha! Silly player. The mountains booked out today. Try hitting the games...";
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
            SceneManager.LoadSceneAsync(2);
        }
        Debug.Log("loadScene() triggered");
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            manager.pause();
        }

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
