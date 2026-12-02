using UnityEngine;

public class Blocks : MonoBehaviour
{
    public GameObject block;
    public bool trigger; 
    public bool moved = false;
    public bool breaks = false;
    
    public float speed;
    public float left;
    public float right;
    public float down;
    public float up;
   
    public float times = 5;
    public float countdown;


    void Start()
    {
        block.GetComponent<BoxCollider>().isTrigger = trigger;

    }

    // Update is called once per frame
    void Update()
    {
        move();
        moveback();
        timer();
    }

    void move()
    {
        if (left != 0)
            transform.position = Vector3.MoveTowards(transform.position,transform.position + Vector3.left * left * Mathf.Sin(Time.time), speed * Time.deltaTime);
        if (right != 0)
            transform.position = Vector3.MoveTowards(transform.position,transform.position + Vector3.right * right  * Mathf.Sin(Time.time), speed * Time.deltaTime);
        if (up != 0)
            transform.position = Vector3.MoveTowards(transform.position,transform.position + Vector3.up * up, speed * Mathf.Sin(Time.time)* Time.deltaTime);
        if (down != 0)
            transform.position = Vector3.MoveTowards(transform.position,transform.position + Vector3.down * down, speed * Mathf.Sin(Time.time) * Time.deltaTime);
    }

    void moveback()
    {
        
    }

    void timer()
    {
        countdown -= Time.fixedDeltaTime;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") == true & breaks == true)
        {
            countdown = times;
            block.SetActive(false);

            if (countdown <= 0)
                block.SetActive(true);
        }
    }
}
