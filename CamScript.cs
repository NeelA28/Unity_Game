using System;
using UnityEngine;

public class CamScript : MonoBehaviour
{
    public float sensX;
    public float sensY;
    private PlayerMovement playerMovement;
    Rigidbody rb;
    private float rotationSpeed;
    private float xrotation;
    private float yrotation;
    private bool isAiming;

    Transform player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = transform.parent;
        rb = player.GetComponent<Rigidbody>();
        playerMovement = GetComponentInParent<PlayerMovement>();
        rotationSpeed = playerMovement.rotationSpeed;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * sensX * Time.deltaTime;
        float mouseY = Input.GetAxisRaw("Mouse Y") * sensY * Time.deltaTime;

        xrotation -= mouseY;
        yrotation += mouseX;

        Vector3 rot = player.transform.rotation.eulerAngles;

        if(Input.GetKeyDown(KeyCode.Mouse1))
        {
            xrotation = rot.x;
            yrotation = rot.y;
            transform.rotation = Quaternion.Euler(xrotation,yrotation,0);
            isAiming = true;
        }
        if(Input.GetKeyUp(KeyCode.Mouse1))
        {
            xrotation=0f;
            yrotation=0f;
            isAiming = false;
        }

        if(!isAiming)
        {
            xrotation = Math.Clamp(xrotation, -60f, 60f);
            yrotation = Math.Clamp(yrotation, -75f, 75f);

            transform.rotation = Quaternion.Euler(rot.x+xrotation,rot.y+yrotation,0);
        }
        else
        {
            Quaternion turnRotation = Quaternion.Euler(0f, yrotation, 0f);
            rb.MoveRotation(turnRotation);
        }

    }

}

