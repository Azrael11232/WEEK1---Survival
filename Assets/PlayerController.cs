using System.Collections;
using Unity.Mathematics;
using UnityEngine;


public class PlayerController : MonoBehaviour
{
    public Rigidbody rb;
    public Transform cameraTransform;
    public GameObject shadow;
    private GameObject tp;
    private RaycastHit hit;
    public LayerMask player;
    public Vector3 movement;

    public float speed = 6f;
    public float jumpForce = 7f;
    public float blinkDistance = 5f;
    public float time;
    public float max;
    public float stop;

    public bool isGrounded = true;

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
        //declares and clamps the teleport distance
        float distance = blinkDistance + time * speed;
        distance = Mathf.Clamp(distance, blinkDistance, max);

        Vector3 forwards = cameraTransform.forward;
        Vector3 destination = rb.position + forwards * distance;

        //ignoring player itself return what raycast hits
        if (Physics.Raycast(rb.position + Vector3.up, forwards, out hit, distance, player))
            destination = hit.point - forwards * 0.5f;

        Vector3 rayStart = destination + Vector3.up * 5f;

        //sets where the player will teleport to and checks if its valid
        if (Physics.Raycast(rayStart, Vector3.down, out hit, 15f,player))
        {
            destination = hit.point;
            destination.y += 0.5f;

            //On E make shadow a preview of where you will teleport to
            if (Input.GetKeyDown(KeyCode.E))
                tp = Instantiate(shadow, destination, Quaternion.identity);
               
            //hold e to increase distance
            if (Input.GetKey(KeyCode.E) && tp != null)
            {
                time += Time.deltaTime;
                time = Mathf.Clamp(time, 0f, 1f);

                tp.transform.position = destination;
            }
        }
        
        if (hit == null && Input.GetKeyDown(KeyCode.E))
        {
            Instantiate(shadow, rb.position + forwards * 5f,  Quaternion.identity);
            shadow.GetComponent<Renderer>().material.color =Color.red;
        }
            
        if (hit == null && Input.GetKeyUp(KeyCode.E))
        {
            Destroy(tp);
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

    IEnumerator wait(float time)
    {
        yield return new WaitForSeconds(time);
        isGrounded = true;
        
    }
}