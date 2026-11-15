using Unity.Mathematics;
using UnityEngine;


public class PlayerController : MonoBehaviour
{
    public Rigidbody rb;
    public Transform cameraTransform;
    public GameObject shadow;
    private GameObject tp;
    private RaycastHit hit;
    
    public float speed = 6f;
    public float jumpForce = 7f;
    public float blinkDistance = 5f;
    public float time;

    public bool isGrounded = true;

    void Start()
    {
    }

    void FixedUpdate()
    {
        Move();

    }
    void Update()
    {
        Jump();
        Blink();
    }

    

    void Move()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward = forward.normalized;
        right = right.normalized;
       
        Vector3 movement = forward * z + right * x;

        movement.Normalize();

        if (Physics.Raycast(transform.position, transform.forward, out hit, .5f))
                movement = new Vector3(0, rb.linearVelocity.y, 0);
            else
                movement = new Vector3(movement.x * speed, rb.linearVelocity.y, movement.z * speed);

            rb.linearVelocity = movement;
    }

    void Jump()
    {
        if (Input.GetKey(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Force);
            isGrounded = false;
        }
    }

    void Blink()
    {
        Vector3 forwards = cameraTransform.forward;
        Vector3 destination = rb.position + forwards * blinkDistance + forwards * time * speed;
        
        Vector3 rayStart = destination + Vector3.up * 10f;


        if(Input.GetKeyDown(KeyCode.E))
        {
            if (Physics.Raycast(rayStart, Vector3.forward, out hit, 5f))
                return;
            else
                tp = Instantiate(shadow, destination, quaternion.Euler(0,0,0));
        }

        if (Physics.Raycast(rayStart, Vector3.down, out hit, 50f))
        {
            destination = hit.point;  
            destination.y += .5f;
            
            if(destination.y < 0)
                if (Physics.Raycast(rayStart, Vector3.up, out hit, 100f))
                    destination = hit.point + Vector3.up;

            if(Input.GetKey(KeyCode.E))
            {
                time += Time.deltaTime;
                time = Mathf.Clamp(time,0f,1f);
                tp.transform.position = destination;
            }
        }
    
        
        if(Input.GetKeyUp(KeyCode.E))
        {
            rb.transform.position = tp.transform.position;
            Destroy(tp);
            time = 0;
        }
    }


    void OnCollisionEnter(Collision collision)
    {
        isGrounded = true;
    }
}