using UnityEngine;
using System.Collections;

public class Blocks : MonoBehaviour
{
    public GameObject block;
    public bool trigger; 
    public bool breaks = false;
    
    public float speed;
    public float left;
    public float right;
    public float down;
    public float up;
   
    public float breaktime;
    public float respawn;
    public bool isbreaking = false;
  

    void Start()
    {
        block.GetComponent<BoxCollider>().isTrigger = trigger;

    }

    // Update is called once per frame
    void Update()
    {
        move();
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

    IEnumerator breakblock()
    {
        Debug.Log("breaking");
        yield return new WaitForSeconds(breaktime);
        block.SetActive(false);
        
        Debug.Log("respawning");
        yield return new WaitForSeconds(respawn);
        block.SetActive(true);

        isbreaking = false;
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") == true & breaks == true & isbreaking != true)
        {
           StartCoroutine(breakblock());
           isbreaking = true;
        }
    }
}
