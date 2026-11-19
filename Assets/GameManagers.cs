using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagers : MonoBehaviour
{
    public Transform player;
    public Rigidbody rb;
    private Vector3 checkpoint;
    private Vector3 check;
    public GameObject lava;

    public static GameManagers Instance;


    void Start()
    {
        checkpoint = player.position;
        Instance = this;
    }
    public void PlayerDied()
    {
        player.position = checkpoint;
        lava.transform.position = check;
        rb.linearVelocity = Vector3.zero;
    }

    public void Checkpoint()
    {
        checkpoint = player.position;
        check = lava.transform.position;
    }
}