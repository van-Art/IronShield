using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] Animator anim;
    CharacterController characterController;

    Vector3 moveInput;
    Vector3 moveDir;
    Vector3 jumpVelocity;

    HealthSystem healthSystem;

    public GameObject playerAnim;

    [Header("Camera")]
    public GameObject mainCam;
    public Transform cameraFollowTarget;
    public float mouseMinClamp;
    public float mouseMaxClamp;

    [Header("Camera Sensitivity")]
    public float cameraSensitivity = 2.0f;

    [Space]

    [Header("Movement")]
    public float moveSpeed;
    public float runSpeed;
    public float rotationSpeed;
    public bool rotateOnMove = true;

    [Header("Jump Variables")]
    [SerializeField] LayerMask groundLayer;
    public Transform groundCheck;
    public bool isGrounded;
    public float gravityValue;
    public float jumpForceValue;
    public float groundCheckRadius;

    private float speed;
    private float horizInput;
    private float vertInput;

    private float xRotation;
    private float yRotation;
    private float moveRotation;

    void Start()
    {
        Time.timeScale = 1;
        healthSystem = GetComponent<HealthSystem>();
        characterController = GetComponent<CharacterController>();
    }
    void Update()
    {
        playerAnim = GameObject.FindObjectOfType<GameObject>();
        if (playerAnim.layer == LayerMask.NameToLayer("PlayerAnimator"))
        {
            anim = FindObjectOfType<Animator>();
            Debug.Log(anim);
        }
        horizInput = Input.GetAxis("Horizontal");
        vertInput = Input.GetAxis("Vertical");

        if (moveInput != Vector3.zero)
        {
            anim.SetBool("isWalking", true);
        }
        else
        {
            anim.SetBool("isWalking", false);
        }

        Moving();
        HandleRotation();
        JumpAndGravityCheck();
        Death();
    }

    void Death()
    {
        if(healthSystem.health == 0)
        {
            anim.SetTrigger("Death");
            this.gameObject.GetComponent<PlayerController>().enabled = false;
            healthSystem.GameOver();
            Cursor.lockState = CursorLockMode.None;
        }
    }

    void Moving()
    {
        speed = 0;
        moveInput.x = horizInput;
        moveInput.z = vertInput;
        if (moveInput != Vector3.zero)
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                speed = runSpeed;
                anim.SetBool("isRunning", true);
                anim.SetBool("isWalking", false);
            }
            else
            {
                speed = moveSpeed;
                anim.SetBool("isRunning", false);
                anim.SetBool("isWalking", true);
            }
        }
        else
        {
            anim.SetBool("isRunning", false);
            anim.SetBool("isWalking", false);

        }
        moveDir = new Vector3(moveInput.x, 0, moveInput.z);
        Vector3 targetDirection = Quaternion.Euler(0, moveRotation, 0) * Vector3.forward;
        characterController.Move(targetDirection * speed * Time.deltaTime);
    }

    void HandleRotation()
    {
        moveRotation = 0;
        if (moveInput != Vector3.zero)
        {
            moveRotation = Quaternion.LookRotation(moveDir).eulerAngles.y + mainCam.transform.rotation.eulerAngles.y;
            if (rotateOnMove)
            {
                Quaternion rotation = Quaternion.Euler(0, moveRotation, 0);
                transform.rotation = Quaternion.Slerp(transform.rotation, rotation, rotationSpeed * Time.deltaTime);
            }
        }
    }

    public void SetRotateOnMove(bool newRotateOnMove)
    {
        rotateOnMove = newRotateOnMove;
    }

    void LateUpdate()
    {
        CameraRotation();
    }

    void CameraRotation()
    {
        xRotation -= Input.GetAxis("Mouse Y") * cameraSensitivity;
        yRotation += Input.GetAxis("Mouse X") * cameraSensitivity;
        xRotation = Mathf.Clamp(xRotation, mouseMinClamp, mouseMaxClamp);

        Quaternion rotation = Quaternion.Euler(xRotation, yRotation, 0);
        cameraFollowTarget.rotation = rotation;
    }

    public void SetSensitivity(float newSensitivity)
    {
        cameraSensitivity = newSensitivity;
    }

    void JumpAndGravityCheck()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded && jumpVelocity.y < 0)
        {
            jumpVelocity.y = -2f;
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            jumpVelocity.y = Mathf.Sqrt(jumpForceValue * -2f * gravityValue);
            isGrounded = false;
        }

        if (isGrounded)
        {
            anim.SetBool("isJumping", false);
        }
        else
        {
            anim.SetBool("isJumping", true);
        }

        jumpVelocity.y += gravityValue * Time.deltaTime;
        characterController.Move(jumpVelocity * Time.deltaTime);
    }
}