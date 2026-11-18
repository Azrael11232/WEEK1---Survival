using Unity.VisualScripting;
using UnityEngine;

public class Blocks : MonoBehaviour
{
    public GameObject block;
    public bool trigger;
    public float speed;
    public float left;
    public float right;
    public float down;
    public float up;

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
        {
            transform.position = Vector3.MoveTowards(transform.position,Vector3.left * left, speed * Time.deltaTime);
            
        }
        else if (right != 0)
            transform.position = Vector3.MoveTowards(transform.position,Vector3.right * right, speed * Time.deltaTime);
        if (up != 0)
            transform.position = Vector3.MoveTowards(transform.position,Vector3.up * up, speed * Time.deltaTime);
        else if (down != 0)
            transform.position = Vector3.MoveTowards(transform.position,Vector3.down * down, speed * Time.deltaTime);
    }
}
