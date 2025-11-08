using UnityEngine;
using System.Collections;

public class MoveBehavior : MonoBehaviour
{

    Animator animator;
    
    // Use this for initialization
    void Start()
    {
        anim = GameObject.Find("player").transform.Find("New Sprite").gameObject;
        animator = anim.GetComponent<Animator>();
        //Cursor.lockState = CursorLockMode.Locked;
    }

    public void OnGUI()
    {
        GUI.Label(new Rect(0, 0, 150, 150), "Life: " + this.GetComponent<LifeSystem>().Life);
        if (EndMenu)
        {
            canvas.SetActive(true);
        }
    }

    private bool EndMenu = false;

    GameObject anim;
    public float speed = 6.0F;
    public float jumpSpeed = 8.0F;
    public float gravity = 20.0F;
    private Vector3 moveDirection = Vector3.zero;
    private bool isWalking = false;
    public GameObject canvas;
    // Update is called once per frame
    void Update()
    {
        if (this.GetComponent<LifeSystem>().Life < 0)
        {
            Time.timeScale = 0; // pause
            EndMenu = true;
        }
        
        CharacterController controller = GetComponent<CharacterController>();
        if (controller.isGrounded)
        {
            moveDirection = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
            moveDirection = transform.TransformDirection(moveDirection); // uncomment this line to allow relative move
            moveDirection *= speed;
            if (Input.GetButton("Jump"))
                moveDirection.y = jumpSpeed;
            var forward = new Vector3(Input.mousePosition.x - ((float)Screen.width / 2.0f), 0, Input.mousePosition.y - ((float)Screen.height / 2.0f));
            transform.rotation = Quaternion.LookRotation(forward);
        }
        if ((Mathf.Abs(moveDirection.x) > 0.1 || Mathf.Abs(moveDirection.z) > 0.1))
            animator.SetBool("IsWalking", true);
        else
            animator.SetBool("IsWalking", false);

        moveDirection.y -= gravity * Time.deltaTime;
        controller.Move(moveDirection * Time.deltaTime);
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Time.timeScale = 0; // pause
            EndMenu = true;
        }
    }
}
