using System.Collections;
using Unity.Mathematics;
using UnityEngine;


public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    public Transform cameraTransform;
    public GameObject shadow;
    private GameObject tp;
    private RaycastHit hit;
    public LayerMask player;
    public Vector3 movement;
    public float speed = 12f;
    public float jumpForce = 1.2f;
    public float blinkDistance = 10f;

    public float time;
    public float max;
    public float stop;

    public bool isGrounded = true;

    public Vector3 destination;
    

    void Start()
    {
        rb = GetComponent<Rigidbody>();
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

        movement = forward * z + right * x;

        movement.Normalize();

        if (Physics.SphereCast(transform.position, .5f, forward, out hit, stop))
            movement.y = -0.5f;

        else
            movement = new Vector3(movement.x * speed, rb.linearVelocity.y, movement.z * speed);

        rb.linearVelocity = movement;
    }


    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void Blink()
    {
        float distance = blinkDistance + time * speed;
        distance = Mathf.Clamp(distance, blinkDistance, max);
        Vector3 forwards = cameraTransform.forward;
        destination = rb.position + forwards * distance;

        //draws a raycast from the player to the destination to check if there is an obstacle in the way
        if (Physics.Raycast(rb.position + Vector3.up, forwards, out hit, distance, player))
        {
            Debug.DrawLine(rb.position, hit.point, Color.red);
            destination = hit.point + forwards * 1.5f;
        }
        //draws a raycast from the destination to the ground to check if there is a surface to land on
        if ( Physics.Raycast(destination + Vector3.up * 10f, Vector3.down, out hit, distance * 5f, player))
        {
            Debug.DrawLine(destination, hit.point, Color.red);
            destination = hit.point;
            destination.y += 0.5f;

            if (Input.GetKeyDown(KeyCode.E))
                tp = Instantiate(shadow, destination, Quaternion.identity);

            if (Input.GetKey(KeyCode.E) && tp != null)
            {
                time += Time.deltaTime;
                time = Mathf.Clamp(time, 0f, 1f);
                tp.transform.position = destination;
            }
        }

        if (Input.GetKeyUp(KeyCode.E))
        {
            if (tp != null)
            {
                rb.position = tp.transform.position;
                rb.linearVelocity = Vector3.zero;

                Destroy(tp);
                tp = null;
                isGrounded = true;
            }

            time = 0;
        }
    }


    void OnCollisionEnter(Collision collision)
    {
        isGrounded = true;
    }
    void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }
}