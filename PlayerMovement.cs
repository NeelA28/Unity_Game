using JetBrains.Annotations;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5.0f; // Set player's movement speed.
    public float runSpeed = 10.0f; // run speed
    public float strafe = 1.0f;
    public float rotationSpeed = 120.0f; // Set player's rotation speed.
    public float jumpForce = 5.0f; //jump force
    public float jumpCooldown = 1.0f;
    public float jumpAX = 2.0f;
    public float jumpAY = 5.0f;
    public int Health = 250;
    private float lastJumpTime = -Mathf.Infinity;
    bool isMoving;
    bool jumping;
    bool jumpRequested;
    public int dir;
    Animator animator;
    Animator enemyAnim;
    EnemyMovement enemy;
    
    public LayerMask ground;
    public bool grounded;
    public float height;

    private Rigidbody rb; // Reference to player's Rigidbody.

    // Start is called before the first frame update
    private void Start()
    {
        rb = GetComponent<Rigidbody>(); // Access player's Rigidbody.
        animator = GetComponent<Animator>();
        enemy = GameObject.FindFirstObjectByType<EnemyMovement>();
        enemyAnim = enemy.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Health <= 0)
        {
            UnityEditor.EditorApplication.isPlaying = false;
        }

        AnimatorStateInfo si = animator.GetCurrentAnimatorStateInfo(0);
        AnimatorStateInfo sn = animator.GetNextAnimatorStateInfo(0);

        if(Input.GetButtonDown("Jump") && Time.time >= lastJumpTime + jumpCooldown)
        {
            jumpRequested = true;
        }

        //Animations
        //Action Animation
        if(Input.GetKey(KeyCode.Mouse1))
        {
            animator.SetBool("Action", true);
            if(Input.GetKeyDown(KeyCode.Mouse0) && !si.IsName("Standing Melee Attack Horizontal") && !si.IsName("Standing Dodge Forward") && !si.IsName("Standing Dodge Backward") && !si.IsName("Standing Dodge Right") && !si.IsName("Standing Dodge Left"))
            {
                if(animator.IsInTransition(0))
                {
                    if(!sn.IsName("Standing Melee Attack Horizontal") && !sn.IsName("Standing Dodge Forward") && !sn.IsName("Standing Dodge Backward") && !sn.IsName("Standing Dodge Right") && !sn.IsName("Standing Dodge Left"))
                    {
                        animator.SetTrigger("Attack");
                    }
                }
                else
                {
                    animator.SetTrigger("Attack");
                }
            }
            if(!isMoving)
            {
                animator.SetInteger("Direction", 0);
            }
            else
            {
                animator.SetInteger("Direction",dir);
            }

            if(jumping && grounded)
            {
                animator.SetTrigger("Jump3");
                jumping = false;
            }
        }
        else
        {
            animator.SetBool("Action", false);
            animator.SetInteger("Direction",0);
            if(isMoving && !Input.GetKey(KeyCode.LeftShift))
            {
                animator.SetFloat("Speed",1.5f);
            }
            else if(isMoving && Input.GetKey(KeyCode.LeftShift))
            {
                animator.SetFloat("Speed",2.5f);
            }
            else
            {
                animator.SetFloat("Speed",0.5f);
            }

            if(jumping && isMoving && grounded)
            {
                animator.SetTrigger("Jump2");
                jumping = false;
            }
            else if(jumping && grounded)
            {
                animator.SetTrigger("Jump");
                jumping = false;
            }
        }
    }

    // Handle physics-based movement and rotation.
    private void FixedUpdate()
    {
        //Move player based on vertical input.
        float moveVertical = Input.GetAxis("Vertical");
        
        //Move player
        Vector3 movement;
        if(Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.Mouse1))
        {
            movement = transform.forward * moveVertical * runSpeed * Time.fixedDeltaTime;
        }
        else if(Input.GetKey(KeyCode.Mouse1))
        {
            movement = transform.forward * moveVertical * strafe * Time.fixedDeltaTime;
        }
        else
        {
            movement = transform.forward * moveVertical * speed * Time.fixedDeltaTime;
        }
        rb.MovePosition(rb.position + movement);

        // Rotate player based on horizontal input.
        float turn = Input.GetAxis("Horizontal");
        if(!Input.GetKey(KeyCode.Mouse1))
        {
            turn = turn * rotationSpeed * Time.fixedDeltaTime;
            Quaternion turnRotation = Quaternion.Euler(0f, turn, 0f);
            rb.MoveRotation(rb.rotation * turnRotation);
        }
        //Check if in action mode
        else
        {
            movement = transform.right * turn * strafe * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + movement);
        }


        //Set direction
        if(moveVertical>0)
        {
            dir=1;
        }
        else if(moveVertical<0)
        {
            dir=4;
        }
        else if(turn>0)
        {
            dir=3;
        }
        else if(turn<0)
        {
            dir=2;
        }
        else
        {
            dir=0;
        }

        //See if moving or if grounded
        isMoving = Mathf.Abs(moveVertical) > 0 || Mathf.Abs(turn) > 0;
        Vector3 pos = transform.position + Vector3.up;
        grounded = Physics.Raycast(pos, Vector3.down, height + 0.2f, ground);
        
        //Jump
        if(jumpRequested && grounded && !animator.GetBool("Action"))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
            lastJumpTime = Time.time;
            jumpRequested = false;
            jumping = true;
        }
        else if(jumpRequested && grounded)
        {
            rb.AddForce(Vector3.up * jumpAY, ForceMode.VelocityChange);
            lastJumpTime = Time.time;
            jumpRequested = false;
            jumping = true;
            if(dir == 1)
            {
                rb.AddForce(transform.forward * jumpAX, ForceMode.VelocityChange);
            }
            else if(dir == 2)
            {
                rb.AddForce(transform.right * jumpAX * -1, ForceMode.VelocityChange);
            }
            else if(dir == 3)
            {
                rb.AddForce(transform.right * jumpAX, ForceMode.VelocityChange);
            }
            else if(dir == 4)
            {
                rb.AddForce(transform.forward * jumpAX * -1, ForceMode.VelocityChange);
            }
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        AnimatorStateInfo si = enemyAnim.GetCurrentAnimatorStateInfo(0);
        if(other.CompareTag("Enemy") && si.IsName("Mutant Swiping"))
        {
            Health = Health - 10;
        }
    }

    
}
