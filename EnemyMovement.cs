using System.Xml.Schema;
using System.Xml.Serialization;
using Unity.Collections;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 5.0f; // Set player's movement speed.
    public float runSpeed = 10.0f; // run speed
    public float rotationSpeed = 120.0f; // Set player's rotation speed.
    public float jumpCooldown = 1.0f;
    public float jumpAX = 2.0f;
    public float jumpAY = 5.0f;
    public int radius = 50;
    public Vector3 dest;
    public int Health = 500;

    private float lastJumpTime = -Mathf.Infinity;
    private float xMin;
    private float xMax;
    private float zMin;
    private float zMax;
    private int dir;

    public bool attacking = false;
    public bool reachedDest = true;
    public bool turned = false;
    public bool isMoving;
    public bool canAttack;

    public LayerMask ground;
    public bool grounded;
    public float height;

    private Rigidbody rb; // Reference to player's Rigidbody.
    Animator animator;
    PlayerMovement player;

    Animator playerAnim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>(); // Access player's Rigidbody.
        player = GameObject.FindFirstObjectByType<PlayerMovement>();
        playerAnim = player.GetComponent<Animator>();
        xMin = transform.position.x - radius;
        xMax = transform.position.x + radius;
        zMax = transform.position.z + radius;
        zMin = transform.position.z - radius;
        dest = transform.position;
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


        if(playerFound())
        {
            attacking = true;
        }
        else
        {
            attacking = false;
        }

        if(!attacking)
        {
            float x = transform.position.x;
            float z = transform.position.z;
            if(dest.x - 1 < x && x < dest.x +1 && dest.z - 1 < z && z < dest.z +1)
            {
                float randomx;
                float randomz;
                while(true)
                {
                    randomx = Random.Range(xMin, xMax);
                    randomz = Random.Range(zMin, zMax);
                    if(inLimits(randomx,randomz))
                    {
                        break;
                    }
                }
                dest = new Vector3(randomx,0,randomz);
                turned = false;
                reachedDest = true;
            }

            if(isMoving)
            {
                animator.SetFloat("Speed",1.5f);
            }
            else
            {
                animator.SetFloat("Speed", 0.5f);
            }
            animator.SetInteger("Dir",dir);
        }
        else
        {
            float dis = (player.transform.position - transform.position).magnitude;
            if(!isMoving && dis < 2)
            {
                animator.SetTrigger("Attack");
                animator.SetFloat("Speed", 0.5f);
            }
            else if(isMoving)
            {
                animator.SetFloat("Speed", 1.5f);
            }
        }
    }

    private void FixedUpdate()
    {
        Vector3 pos = transform.position + Vector3.up;
        grounded = Physics.Raycast(pos, Vector3.down, height + 0.2f, ground);
        Debug.DrawRay(pos, Vector3.down *( height + 0.2f), Color.red);

        if(!attacking)
        {
            if(!turned && reachedDest)
            {
                isMoving = false;
                Vector3 direction = dest - transform.position;
                direction.y = 0f;
                float signedAngle = Vector3.SignedAngle(transform.forward, direction, Vector3.up);
                if(signedAngle <= 0)
                {
                    dir = 2;
                }
                else
                {
                    dir = 1;
                }

                if (direction != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction);

                    rb.MoveRotation(Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));

                    if (Quaternion.Angle(transform.rotation, targetRotation) < 1f)
                    {
                        turned = true;
                    }
                }
                else
                {
                    turned = true;
                }
                
            }
            else if(turned)
            {
                isMoving = true;
                dir = 0;
                reachedDest = false;
                Vector3 movement = transform.forward * speed * Time.fixedDeltaTime;;
                rb.MovePosition(rb.position + movement);
            }

        }
        else
        {
            AnimatorStateInfo si = animator.GetCurrentAnimatorStateInfo(0);

            Vector3 direction = player.transform.position - transform.position;
            direction.y = 0f;
            if (direction != Vector3.zero)
            {
                
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                rb.MoveRotation(Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
            }
            

            direction = player.transform.position - transform.position;
            
            if(direction.magnitude>2 && direction.magnitude < 25 && !si.IsName("Mutant Swiping"))
            {
                isMoving = true;
                Vector3 movement = transform.forward * speed * Time.fixedDeltaTime;;
                rb.MovePosition(rb.position + movement);
            }
            else
            {
                isMoving = false;
            }
            
            
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        AnimatorStateInfo si = playerAnim.GetCurrentAnimatorStateInfo(0);
        if(other.CompareTag("Player") && si.IsName("Standing Melee Attack Horizontal"))
        {
            Health = Health - 10;
        }
    }

    bool inLimits()
    {
        if (transform.position.x > 0 && transform.position.x<1000 && transform.position.z > 0 && transform.position.z < 1000)
        {
            return true;
        }
        return false;
    }

    bool inLimits(float x, float z)
    {
        if (x > 0 && x < 1000 && z > 0 && z < 1000)
        {
            return true;
        }
        return false;
    }

    bool playerFound()
    {
        if(Vector3.Distance(player.transform.position, transform.position) < 25)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
