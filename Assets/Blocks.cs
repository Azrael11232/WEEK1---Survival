using UnityEngine;
using System.Collections;

public class Blocks : MonoBehaviour
{
    public GameObject block;
    public bool trigger; 
    public bool breaks = false;
    
    public float speed;
    public float left;
    public float forward;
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
            transform.position = Vector3.MoveTowards(transform.position, transform.position + Vector3.left * left * Mathf.Sin(Time.time) * Time.deltaTime, speed * Time.deltaTime);
        if (forward != 0)
            transform.position = Vector3.MoveTowards(transform.position, transform.position + Vector3.forward * forward  * Mathf.Sin(Time.time) * Time.deltaTime, speed * Time.deltaTime);
        if (up != 0)
            transform.position = Vector3.MoveTowards(transform.position, transform.position + Vector3.up * up  * Mathf.Sin(Time.time) * Time.deltaTime, speed * Time.deltaTime);
    }

    IEnumerator breakblock()
    {
        Renderer rend = block.GetComponent<Renderer>();
        Color originalColor = rend.material.color;

        float timer = 0f;

        Debug.Log("breaking");
        while (timer < breaktime) // flases the block red for the duration of breaktime
        {
            rend.material.color = Color.red;
            yield return new WaitForSeconds(0.2f);
            rend.material.color = originalColor;
            yield return new WaitForSeconds(0.2f);

            timer += 0.4f;
        }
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
