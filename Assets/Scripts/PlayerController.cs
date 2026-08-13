using UnityEngine;
using System.Collections; 

public class PlayerController : MonoBehaviour
{
    [SerializeField] private WeatherSystem weatherSystem;

    [Header("Movement")]
    public float moveSpeed;
    public float groundDrag;
    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    bool readyToJump;

    [HideInInspector] public float walkSpeed;
    [HideInInspector] public float sprintSpeed;

    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;

    [Header("Ground Check")]
    public float playerHeight;
    public LayerMask whatIsGround;
    bool grounded;

    public Transform orientation;

    float horizontalInput;
    float verticalInput;

    Vector3 moveDirection;

    Rigidbody rb;

    public CharacterState currentState;

   
    private Coroutine attackCoroutine;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Z))
        {
            weatherSystem.SetWeather(WeatherSystem.Weather.Sunny);
        }
        if (Input.GetKeyDown(KeyCode.X))
        {
            weatherSystem.SetWeather(WeatherSystem.Weather.Cloudy);
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            weatherSystem.SetWeather(WeatherSystem.Weather.Rainny);
        }

        MyInput();
        SpeedControl();

        
        switch (currentState)
        {
            case CharacterState.Idle:
                {
                    
                    if (Input.GetMouseButtonDown(0))
                    {
                        ChangeCharacterState(CharacterState.Attacking);
                    }

                    
                    if (horizontalInput != 0 || verticalInput != 0)
                    {
                        ChangeCharacterState(CharacterState.Walking);
                    }
                    break;
                }

            case CharacterState.Walking:
                {
                    rb.linearDamping = groundDrag;

                    
                    if (horizontalInput == 0 && verticalInput == 0)
                    {
                        ChangeCharacterState(CharacterState.Idle);
                    }
                    
                    else if (Input.GetKeyDown(KeyCode.LeftShift))
                    {
                        ChangeCharacterState(CharacterState.Running);
                    }
                    break;
                }

            case CharacterState.Running:
                {
                    rb.linearDamping = groundDrag;

                    
                    if (horizontalInput == 0 && verticalInput == 0)
                    {
                        ChangeCharacterState(CharacterState.Idle);
                    }
                    
                    else if (Input.GetKeyUp(KeyCode.LeftShift))
                    {
                        ChangeCharacterState(CharacterState.Walking);
                    }
                    break;
                }

            case CharacterState.Attacking:
                {
                    
                    
                    break;
                }
        }
    }

    
    public void ChangeCharacterState(CharacterState newState)
    {
        
        if (currentState == CharacterState.Attacking && attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        currentState = newState;

        
        if (currentState == CharacterState.Attacking)
        {
            attackCoroutine = StartCoroutine(AttackStateRoutine());
        }
    }

    
    private IEnumerator AttackStateRoutine()
    {
        Debug.Log("Iniciando ataque...");

        
        yield return new WaitForSeconds(0.6f);

        Debug.Log("Ataque terminado.");

        
        if (horizontalInput != 0 || verticalInput != 0)
        {
            ChangeCharacterState(CharacterState.Walking);
        }
        else
        {
            ChangeCharacterState(CharacterState.Idle);
        }
    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        if (Input.GetKey(jumpKey) && readyToJump && grounded)
        {
            readyToJump = false;
        }
    }

    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if (flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }

    private void MovePlayer()
    {
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        if (grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        else if (!grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);
    }
}

[System.Serializable]
public enum CharacterState
{
    Idle,
    Walking,
    Running,
    Attacking,
}